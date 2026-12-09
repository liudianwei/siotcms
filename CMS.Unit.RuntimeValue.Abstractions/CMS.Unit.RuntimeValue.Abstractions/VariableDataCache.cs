using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.RuntimeValue.Abstractions;

public class VariableDataCache : IVariableDataCache
{
	private readonly Task _pushTask;

	private readonly Channel<TagChangedEventArgs> _cacheChannel;

	private readonly ConcurrentDictionary<ulong, VariableChannel> _variableChannels;

	private readonly ConcurrentDictionary<EventHandler<TagChangedEventArgs>, ulong> _tagChangedVariableChannels;

	private readonly Dictionary<string, IVariableValue> _raws;

	private readonly ReaderWriterLockSlim _rawsLocker;

	private readonly ILogger _logger;

	public string Key { get; }

	public ILoggerFactory LoggerFactory { get; }

	public IEnumerable<VariableChannel> VariableChannels => _variableChannels.Values;

	public IReadOnlyDictionary<string, IVariableValue> Raws => _raws;

	public event EventHandler<TagChangedEventArgs>? TagChanged
	{
		add
		{
			if (value != null)
			{
				MethodBase methodBase = new StackTrace(1).GetFrame(0)?.GetMethod();
				string name = (methodBase?.DeclaringType?.FullName ?? "UnknownClass") + "." + (methodBase?.Name ?? "UnknownMethod");
				DelegateVariableChannelListener channelListener = new DelegateVariableChannelListener((TagChangedEventArgs args, CancellationToken _) =>
				{
					value(this, args);
					return Task.CompletedTask;
				});
				ILogger<VariableChannel> logger = LoggerFactory.CreateLogger<VariableChannel>();
				VariableChannel channel = new VariableChannel(name, channelListener, logger, waitListener: true, null, continueCaptureContext: false, null);
				_tagChangedVariableChannels.AddOrUpdate(value, (EventHandler<TagChangedEventArgs> _) => channel.Index, (EventHandler<TagChangedEventArgs> _, ulong old) =>
				{
					UnRegistVariableChannel(old);
					return channel.Index;
				});
				RegistVariableChannel(channel);
				_logger.LogInformation("VariableDataCache: {key} add variable channel {index} from TagChanged, name: {name}", Key, channel.Index, channel.Name);
			}
		}
		remove
		{
			if (value != null && _tagChangedVariableChannels.TryRemove(value, out var value2))
			{
				UnRegistVariableChannel(value2);
				_logger.LogInformation("VariableDataCache: {key} remove variable channel {index} from TagChanged", Key, value2);
			}
		}
	}

	public VariableDataCache(string key, ILoggerFactory loggerFactory)
	{
		Key = key;
		LoggerFactory = loggerFactory;
		_raws = new Dictionary<string, IVariableValue>();
		_rawsLocker = new ReaderWriterLockSlim();
		_variableChannels = new ConcurrentDictionary<ulong, VariableChannel>();
		_tagChangedVariableChannels = new ConcurrentDictionary<EventHandler<TagChangedEventArgs>, ulong>();
		_logger = loggerFactory.CreateLogger<VariableDataCache>();
		_cacheChannel = Channel.CreateUnbounded<TagChangedEventArgs>(new UnboundedChannelOptions
		{
			SingleReader = true
		});
		if (ExecutionContext.IsFlowSuppressed())
		{
			_pushTask = Task.Run(() => HandleEventAsync(this));
			return;
		}
		using (ExecutionContext.SuppressFlow())
		{
			_pushTask = Task.Run(() => HandleEventAsync(this));
		}
	}

	public void RegistVariableChannel(VariableChannel channel)
	{
		channel.Disposed += ChannelOnDisposed;
		_variableChannels.AddOrUpdate(channel.Index, (ulong _) => channel, (ulong _, VariableChannel old) =>
		{
			_logger.LogWarning("VariableDataCache: {key} was replaced variable channel {index}, name: {name}", Key, old.Index, old.Name);
			old.Disposed -= ChannelOnDisposed;
			old.Complete();
			return channel;
		});
		_logger.LogInformation("VariableDataCache: {key} add variable channel {index}, name: {name}", Key, channel.Index, channel.Name);
	}

	public void UnRegistVariableChannel(VariableChannel channel)
	{
		UnRegistVariableChannel(channel.Index);
	}

	private void UnRegistVariableChannel(ulong index)
	{
		if (_variableChannels.TryRemove(index, out VariableChannel value))
		{
			_logger.LogInformation("VariableDataCache: {key} remove variable channel {index}, name: {name}", Key, value.Index, value.Name);
			value.Disposed -= ChannelOnDisposed;
			value.Complete();
		}
		else
		{
			_logger.LogWarning("VariableDataCache: {key} remove variable channel {index} failed", Key, index);
		}
	}

	public void ClearVariableChannel()
	{
		foreach (KeyValuePair<ulong, VariableChannel> variableChannel in _variableChannels)
		{
			variableChannel.Value.Disposed -= ChannelOnDisposed;
			variableChannel.Value.Complete();
		}
		_variableChannels.Clear();
		_tagChangedVariableChannels.Clear();
		_logger.LogInformation("VariableDataCache: {key} clear variable channel", Key);
	}

	private void ChannelOnDisposed(ulong index)
	{
		if (_variableChannels.ContainsKey(index))
		{
			UnRegistVariableChannel(index);
			_logger.LogInformation("VariableDataCache: {key} variable channel {index} disposed", Key, index);
		}
	}

	public void RaiseTagChanged(TagChangedEventArgs args)
	{
		if (!_cacheChannel.Writer.TryWrite(args))
		{
			if (_logger.IsEnabled(LogLevel.Warning))
			{
				_logger.LogWarning("VariableDataCache: {key} add event to cache failed, trace id: {traceId}", Key, args.TraceId);
			}
		}
		else if (_logger.IsEnabled(LogLevel.Trace))
		{
			_logger.LogTrace("VariableDataCache: {key} add event to cache, trace id: {traceId}", Key, args.TraceId);
		}
	}

	private async Task HandleEventAsync(object? state)
	{
		TagChangedEventArgs args = null;
		while (true)
		{
			try
			{
				args = await _cacheChannel.Reader.ReadAsync();
				long timestamp = Stopwatch.GetTimestamp();
				foreach (KeyValuePair<ulong, VariableChannel> variableChannel in _variableChannels)
				{
					try
					{
						variableChannel.Value.AddEvent(args);
					}
					catch (Exception ex)
					{
						_logger.LogError(ex, "VariableDataCache: {key} send event to variable channel {index} failed, name: {name}, trace id: {traceId}, message: {message}", Key, variableChannel.Value.Index, variableChannel.Value.Name, args.TraceId, ex.Message);
					}
				}
				long num = (Stopwatch.GetTimestamp() - timestamp) * 1000 / Stopwatch.Frequency;
				if (_logger.IsEnabled(LogLevel.Trace))
				{
					_logger.LogTrace("VariableDataCache: {key} handle event used time {time}ms, trace id: {traceId}, channel count: {Count}", Key, num, args.TraceId, _variableChannels.Count);
				}
			}
			catch (Exception ex2)
			{
				_logger.LogError(ex2, "VariableDataCache: {key} handle event failed, trace id: {traceId}, message: {message}", Key, args?.TraceId, ex2.Message);
			}
		}
	}

	public IVariableValue? GetEntity(string name)
	{
		_raws.TryGetValue(name, out IVariableValue value);
		return value;
	}

	public void Clear()
	{
		_rawsLocker.EnterWriteLock();
		try
		{
			_raws.Clear();
		}
		finally
		{
			_rawsLocker.ExitWriteLock();
		}
	}

	public void Read(Action<IReadOnlyDictionary<string, IVariableValue>> action)
	{
		_rawsLocker.EnterReadLock();
		try
		{
			action(_raws);
		}
		finally
		{
			_rawsLocker.ExitReadLock();
		}
	}

	public async Task ReadAsync(Func<IReadOnlyDictionary<string, IVariableValue>, Task> action)
	{
		_rawsLocker.EnterReadLock();
		try
		{
			await action(_raws);
		}
		finally
		{
			_rawsLocker.ExitReadLock();
		}
	}

	public void Write(Action<IDictionary<string, IVariableValue>> action)
	{
		_rawsLocker.EnterWriteLock();
		try
		{
			action(_raws);
		}
		finally
		{
			_rawsLocker.ExitWriteLock();
		}
	}

	public async Task WriteAsync(Func<IDictionary<string, IVariableValue>, Task> action)
	{
		_rawsLocker.EnterWriteLock();
		try
		{
			await action(_raws);
		}
		finally
		{
			_rawsLocker.ExitWriteLock();
		}
	}

	public IDisposable EntryReadLock()
	{
		_rawsLocker.EnterReadLock();
		return new DisposableObject(() =>
		{
			_rawsLocker.ExitReadLock();
		});
	}

	public IDisposable EntryWriteLock()
	{
		_rawsLocker.EnterWriteLock();
		return new DisposableObject(() =>
		{
			_rawsLocker.ExitWriteLock();
		});
	}

	public void UnsafeActionRaw(Action<IDictionary<string, IVariableValue>> rawAction)
	{
		rawAction?.Invoke(_raws);
	}

	public void UnsafeAddOrReplace(string key, IVariableValue value)
	{
		_raws[key] = value;
	}
}
