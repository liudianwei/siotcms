using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.RuntimeValue.Abstractions;

public class VariableChannel : IDisposable
{
	private static ulong _index;

	private readonly Channel<TagChangedEventArgs> _cacheChannel;

	private readonly Task _pushTask;

	private readonly CancellationTokenSource _tokenSource;

	private readonly ILogger _logger;

	public ulong Index { get; }

	public string Name { get; }

	public int Length => _cacheChannel.Reader.Count;

	public bool HasFilter { get; }

	public IReadOnlySet<string>? VariableFilter { get; }

	public TimeSpan? Timeout { get; }

	public bool WaitListener { get; }

	public bool ContinueCaptureContext { get; }

	public IVariableChannelListener ChannelListener { get; }

	public event Action<ulong>? Disposed;

	public VariableChannel(string name, IVariableChannelListener channelListener, ILogger<VariableChannel> logger, bool waitListener, TimeSpan? timeout, bool continueCaptureContext, IReadOnlySet<string>? variableFilter)
	{
		Index = Interlocked.Increment(ref _index);
		Name = name;
		WaitListener = waitListener;
		Timeout = timeout;
		ContinueCaptureContext = continueCaptureContext;
		ChannelListener = channelListener;
		HasFilter = variableFilter?.Any() ?? false;
		VariableFilter = ((variableFilter != null) ? new HashSet<string>(variableFilter) : null);
		_cacheChannel = Channel.CreateBounded<TagChangedEventArgs>(new BoundedChannelOptions(10000)
		{
			SingleReader = true,
			SingleWriter = true,
			FullMode = BoundedChannelFullMode.DropOldest
		});
		_tokenSource = new CancellationTokenSource();
		_logger = logger;
		if (ExecutionContext.IsFlowSuppressed())
		{
			_pushTask = Task.Factory.StartNew((Func<object?, Task>)HandleEventAsync, (object?)this, TaskCreationOptions.LongRunning).Unwrap();
			return;
		}
		using (ExecutionContext.SuppressFlow())
		{
			_pushTask = Task.Factory.StartNew((Func<object?, Task>)HandleEventAsync, (object?)this, TaskCreationOptions.LongRunning).Unwrap();
		}
	}

	internal void AddEvent(TagChangedEventArgs args)
	{
		if (HasFilter)
		{
			int count = args.Changeds.Count;
			List<TagValueChanged> list = null;
			for (int i = 0; i < count; i++)
			{
				TagValueChanged tagValueChanged = args.Changeds[i];
				if (VariableFilter.Contains(tagValueChanged.Name))
				{
					if (list == null)
					{
						list = new List<TagValueChanged>(VariableFilter.Count);
					}
					list.Add(tagValueChanged);
				}
			}
			if (list == null)
			{
				return;
			}
			args = new TagChangedEventArgs(args.TraceId, list, args.VariableAdapter, args.Time);
		}
		if (!_cacheChannel.Writer.TryWrite(args))
		{
			_logger.LogWarning("Add event to {name} failed, trace id: {traceId}, remaining quantity {count}", Name, args.TraceId, _cacheChannel.Reader.Count);
		}
	}

	private static async Task HandleEventAsync(object? state)
	{
		Activity previousActivity = Activity.Current;
		Activity.Current = null;
		VariableChannel variableChannel = (VariableChannel)state;
		string name = variableChannel.Name;
		bool waitListener = variableChannel.WaitListener;
		TimeSpan? timeout = variableChannel.Timeout;
		bool continueCaptureContext = variableChannel.ContinueCaptureContext;
		IVariableChannelListener channelListener = variableChannel.ChannelListener;
		ChannelReader<TagChangedEventArgs> reader = variableChannel._cacheChannel.Reader;
		ILogger logger = variableChannel._logger;
		CancellationTokenSource tokenSource = variableChannel._tokenSource;
		CancellationToken cancellationToken = tokenSource.Token;
		bool hasTimeout = timeout.HasValue;
		TimeSpan timeoutValue = timeout ?? TimeSpan.Zero;
		CancellationTokenSource timeoutSource = (hasTimeout ? new CancellationTokenSource() : null);
		bool isTraceEnabled = logger.IsEnabled(LogLevel.Trace);
		try
		{
			logger.LogInformation("{name} join the variable channel", name);
			while (!cancellationToken.IsCancellationRequested)
			{
				try
				{
					while (!cancellationToken.IsCancellationRequested)
					{
						TagChangedEventArgs args = await reader.ReadAsync(cancellationToken).ConfigureAwait(continueCaptureContext);
						long startTimestamp = Stopwatch.GetTimestamp();
						if (isTraceEnabled)
						{
							logger.LogTrace("{name} start {traceId} with {count} changes", name, args.TraceId, args.Changeds.Count);
						}
						CancellationToken token = CancellationToken.None;
						if (hasTimeout & waitListener)
						{
							timeoutSource.CancelAfter(timeoutValue);
							token = timeoutSource.Token;
						}
						try
						{
							Task task = channelListener.RunAsync(args, token);
							if (waitListener)
							{
								await task.ConfigureAwait(continueCaptureContext);
							}
						}
						catch (Exception ex) when (!(ex is TaskCanceledException))
						{
							logger.LogError(ex, "{name} exception {traceId}", name, args.TraceId);
						}
						finally
						{
							if (hasTimeout & waitListener)
							{
								timeoutSource.CancelAfter(System.Threading.Timeout.InfiniteTimeSpan);
							}
							long num = (Stopwatch.GetTimestamp() - startTimestamp) * 1000 / Stopwatch.Frequency;
							if (num > 100)
							{
								logger.LogWarning("{name} end {traceId} with {elapsed}ms, > 100ms", name, args.TraceId, num);
							}
							else if (isTraceEnabled)
							{
								logger.LogTrace("{name} end {traceId} with {elapsed}ms", name, args.TraceId, num);
							}
						}
					}
				}
				catch (Exception ex2) when (!(ex2 is OperationCanceledException))
				{
					logger.LogError(ex2, "{name} throw exception", name);
				}
			}
		}
		finally
		{
			Activity.Current = previousActivity;
			timeoutSource?.Dispose();
			tokenSource.Dispose();
			logger.LogInformation("{name} exit the variable channel", name);
		}
	}

	public void Complete()
	{
		try
		{
			_tokenSource.Cancel();
			_cacheChannel.Writer.TryComplete();
		}
		catch (Exception)
		{
		}
	}

	public void Dispose()
	{
		try
		{
			Disposed?.Invoke(Index);
		}
		catch (Exception)
		{
		}
	}
}
