using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace SYC.Threading;

public class LimitQueue<T>
{
    private readonly ConcurrentQueue<T> _queue = new();
    private readonly ILogger _logger = ApplicationLogging.CreateLogger<LimitQueue<T>>();

    public int MaxLength { get; }
    public int CurrentQueueLength => _queue.Count;
    public string? Tag { get; set; }

    public LimitQueue(int maxLength)
    {
        MaxLength = maxLength;
    }

    public bool Enqueue(T item)
    {
        if (_queue.Count >= MaxLength)
        {
            _logger.LogWarning("LimitQueue {Tag} reached max length {MaxLength}", Tag, MaxLength);
            return false;
        }
        _queue.Enqueue(item);
        return true;
    }

    public bool TryDequeue(out T? item) => _queue.TryDequeue(out item);

    public void RemoveAll()
    {
        while (_queue.TryDequeue(out _)) { }
    }
}

public class ThreadWorker
{
    private Thread? _backgroundThread;
    private Func<object?[], object?>? _taskFunc;
    private object?[]? _taskParams;
    private readonly object _locker = new();
    private readonly ILogger _logger = ApplicationLogging.CreateLogger<ThreadWorker>();
    private readonly AutoResetEvent _signal = new(false);
    private volatile bool _stopped;

    public DateTime CreateTime { get; } = DateTime.UtcNow;
    public string ID { get; } = Guid.NewGuid().ToString("N");
    public DateTime LastInvokeTime { get; set; } = DateTime.UtcNow;
    public bool IsWorking { get; set; }

    public event Action<string, object?>? OnComplete;
    public event Action? OnIDLE;

    public ThreadWorker()
    {
        _backgroundThread = new Thread(ThreadFunc) { IsBackground = true };
        _backgroundThread.Start();
    }

    public void BeginTask(Func<object?[], object?> func, object?[] parameters)
    {
        lock (_locker)
        {
            _taskFunc = func;
            _taskParams = parameters;
            IsWorking = true;
            LastInvokeTime = DateTime.UtcNow;
            _signal.Set();
        }
    }

    public void Stop()
    {
        _stopped = true;
        _signal.Set();
    }

    private void ThreadFunc()
    {
        while (!_stopped)
        {
            _signal.WaitOne(TimeSpan.FromSeconds(1));
            if (_stopped) break;

            Func<object?[], object?>? func;
            object?[]? args;
            lock (_locker)
            {
                func = _taskFunc;
                args = _taskParams;
                _taskFunc = null;
                _taskParams = null;
            }

            if (func is not null)
            {
                object? res = null;
                try
                {
                    res = func(args ?? Array.Empty<object?>());
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "ThreadWorker {Id} failed", ID);
                }
                finally
                {
                    IsWorking = false;
                    LastInvokeTime = DateTime.UtcNow;
                    OnComplete?.Invoke(ID, res);
                }
            }
            else if (!IsWorking)
            {
                OnIDLE?.Invoke();
            }
        }
    }
}

public class ResilientThreadPool : IDisposable
{
    private readonly TimeSpan _killIDLETimeOut;
    private readonly ConcurrentDictionary<string, ThreadWorker> _dicThreadWorker = new();
    private readonly ConcurrentDictionary<string, string> _dicTaskIDMap = new();

    public int MaxThreadCount { get; set; }
    public int MinThreadCount { get; set; }

    public event Action<string, object?>? OnComplete;
    public event Action? OnIDLE;

    public ResilientThreadPool(int minThreadCount = 2, int maxThreadCount = 32, int killIdleTimeoutSeconds = 60)
    {
        MinThreadCount = minThreadCount;
        MaxThreadCount = maxThreadCount;
        _killIDLETimeOut = TimeSpan.FromSeconds(killIdleTimeoutSeconds);
    }

    public string QueueUserWorkItem(Func<object?[], object?> func, params object?[] args)
    {
        var worker = _dicThreadWorker.Values.FirstOrDefault(w => !w.IsWorking);
        if (worker is null && _dicThreadWorker.Count < MaxThreadCount)
        {
            worker = new ThreadWorker();
            worker.OnComplete += (id, res) => OnComplete?.Invoke(id, res);
            worker.OnIDLE += () => OnIDLE?.Invoke();
            _dicThreadWorker[worker.ID] = worker;
        }
        worker ??= _dicThreadWorker.Values.First();
        worker.BeginTask(func, args);
        return worker.ID;
    }

    public void Dispose()
    {
        foreach (var w in _dicThreadWorker.Values)
        {
            w.Stop();
        }
        _dicThreadWorker.Clear();
        GC.SuppressFinalize(this);
    }
}

public class LimitQueueThreadPool<T> : IDisposable
{
    private readonly Action<T> _processFunc;
    private readonly LimitQueue<T> _queue;
    private readonly ResilientThreadPool _threadPool;
    private readonly object _locker = new();

    public int CurrentWorkerCount { get; private set; }
    public int CurrentQueueLength => _queue.CurrentQueueLength;
    public string? Tag
    {
        get => _queue.Tag;
        set => _queue.Tag = value;
    }

    public LimitQueueThreadPool(int maxQueueLength, Action<T> processFunc, int minThreads = 1, int maxThreads = 8, int idleTimeout = 60)
    {
        _processFunc = processFunc;
        _queue = new LimitQueue<T>(maxQueueLength);
        _threadPool = new ResilientThreadPool(minThreads, maxThreads, idleTimeout);
        _threadPool.OnComplete += ResilientThreadPool_OnComplete;
        _threadPool.OnIDLE += ResilientThreadPool_OnIDLE;
    }

    public bool QueueUserWorkItem(T item)
    {
        if (!_queue.Enqueue(item)) return false;
        ProcessWorkItem();
        return true;
    }

    private void ProcessWorkItem()
    {
        lock (_locker)
        {
            if (_queue.TryDequeue(out var item) && item is not null)
            {
                CurrentWorkerCount++;
                _threadPool.QueueUserWorkItem(args =>
                {
                    _processFunc((T)args[0]!);
                    return null;
                }, item);
            }
        }
    }

    private void ResilientThreadPool_OnIDLE() => ProcessWorkItem();

    private void ResilientThreadPool_OnComplete(string id, object? res)
    {
        lock (_locker)
        {
            if (CurrentWorkerCount > 0) CurrentWorkerCount--;
        }
        ProcessWorkItem();
    }

    public void Dispose()
    {
        _queue.RemoveAll();
        _threadPool.Dispose();
        GC.SuppressFinalize(this);
    }
}

public class LimitQueueThreadPool<T, TResult> : IDisposable
{
    private readonly LimitQueue<(T Item, TaskCompletionSource<TResult> Tcs)> _queue;
    private readonly ResilientThreadPool _threadPool;
    private readonly Func<T, TResult> _processFunc;
    private readonly ConcurrentDictionary<string, TaskCompletionSource<TResult>> _dicSyncTask = new();
    private readonly object _locker = new();

    public int CurrentWorkerCount { get; private set; }
    public int CurrentQueueLength => _queue.CurrentQueueLength;
    public string? Tag
    {
        get => _queue.Tag;
        set => _queue.Tag = value;
    }

    public LimitQueueThreadPool(int maxQueueLength, Func<T, TResult> processFunc, int minThreads = 1, int maxThreads = 8, int idleTimeout = 60)
    {
        _processFunc = processFunc;
        _queue = new LimitQueue<(T, TaskCompletionSource<TResult>)>(maxQueueLength);
        _threadPool = new ResilientThreadPool(minThreads, maxThreads, idleTimeout);
        _threadPool.OnComplete += ResilientThreadPool_OnComplete;
        _threadPool.OnIDLE += ResilientThreadPool_OnIDLE;
    }

    public bool QueueUserWorkItem(T item, out TResult? result)
    {
        var tcs = new TaskCompletionSource<TResult>();
        if (!_queue.Enqueue((item, tcs)))
        {
            result = default;
            return false;
        }
        ProcessWorkItem();
        result = tcs.Task.GetAwaiter().GetResult();
        return true;
    }

    private void ProcessWorkItem()
    {
        lock (_locker)
        {
            if (_queue.TryDequeue(out var entry))
            {
                CurrentWorkerCount++;
                _threadPool.QueueUserWorkItem(_ =>
                {
                    try
                    {
                        var r = _processFunc(entry.Item);
                        entry.Tcs.TrySetResult(r);
                    }
                    catch (Exception ex)
                    {
                        entry.Tcs.TrySetException(ex);
                    }
                    return null;
                });
            }
        }
    }

    private void ResilientThreadPool_OnIDLE() => ProcessWorkItem();

    private void ResilientThreadPool_OnComplete(string id, object? res)
    {
        lock (_locker)
        {
            if (CurrentWorkerCount > 0) CurrentWorkerCount--;
        }
        ProcessWorkItem();
    }

    public void Dispose()
    {
        _queue.RemoveAll();
        _threadPool.Dispose();
        GC.SuppressFinalize(this);
    }
}
