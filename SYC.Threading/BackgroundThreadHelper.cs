using Microsoft.Extensions.Logging;

namespace SYC.Threading;

public class BackgroundThreadHelper
{
    private TimeSpan _invokeInterval;
    private DateTime _beginInvokeTime;
    private readonly Action _invokeAction;
    private readonly object _locker = new();
    private Thread? _thread;
    private volatile bool _threadFlag;
    private readonly AutoResetEvent _threadSleeper = new(false);
    private readonly ILogger? _logger;

    public int ID => _thread?.ManagedThreadId ?? -1;

    public BackgroundThreadHelper(TimeSpan invokeInterval, Action invokeAction)
    {
        _invokeInterval = invokeInterval;
        _invokeAction = invokeAction;
        _logger = ApplicationLogging.CreateLogger<BackgroundThreadHelper>();
    }

    public void Start()
    {
        lock (_locker)
        {
            if (_threadFlag) return;
            _threadFlag = true;
            _thread = new Thread(() =>
            {
                while (_threadFlag)
                {
                    try
                    {
                        _beginInvokeTime = DateTime.UtcNow;
                        _invokeAction();
                    }
                    catch (Exception ex)
                    {
                        _logger?.LogError(ex, "BackgroundThreadHelper invoke error");
                    }

                    var elapsed = DateTime.UtcNow - _beginInvokeTime;
                    var wait = _invokeInterval - elapsed;
                    if (wait > TimeSpan.Zero)
                    {
                        _threadSleeper.WaitOne(wait);
                    }
                }
            })
            {
                IsBackground = true
            };
            _thread.Start();
        }
    }

    public void Stop()
    {
        lock (_locker)
        {
            _threadFlag = false;
            _threadSleeper.Set();
        }
    }

    public void SetSleepEvent() => _threadSleeper.Set();

    public void SetInvokeInterval(TimeSpan interval)
    {
        _invokeInterval = interval;
        _threadSleeper.Set();
    }
}
