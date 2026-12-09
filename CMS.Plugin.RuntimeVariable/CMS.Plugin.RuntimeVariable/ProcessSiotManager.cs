using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.SIOT;
using CMS.Unit.RuntimeValue;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Adapters;
using CMS.Unit.RuntimeValue.Models;
using Microsoft.Extensions.Logging;
using SYC.SIOT.Client.Model;

namespace CMS.Plugin.RuntimeVariable;

internal class ProcessSiotManager : IDisposable
{
	private sealed class TagIndex
	{
		public SiotVariableAdapter SiotAdapter { get; }

		public InnerVariableAdapter SystemAdapter { get; }

		public Dictionary<string, VariableInfo> TagMap { get; }

		private TagIndex(SiotVariableAdapter siotAdapter, InnerVariableAdapter systemAdapter, Dictionary<string, VariableInfo> tagMap)
		{
			SiotAdapter = siotAdapter;
			SystemAdapter = systemAdapter;
			TagMap = tagMap;
		}

		public static TagIndex Build(SiotVariableAdapter siotAdapter, InnerVariableAdapter systemAdapter)
		{
			Dictionary<string, VariableInfo> dictionary = new Dictionary<string, VariableInfo>(siotAdapter.SupportVariables.Count + systemAdapter.SupportVariables.Count, StringComparer.Ordinal);
			foreach (KeyValuePair<string, VariableInfo> dicVariable in siotAdapter.DicVariables)
			{
				dictionary[dicVariable.Key] = dicVariable.Value;
			}
			foreach (KeyValuePair<string, VariableInfo> dicVariable2 in systemAdapter.DicVariables)
			{
				dictionary[dicVariable2.Key] = dicVariable2.Value;
			}
			return new TagIndex(siotAdapter, systemAdapter, dictionary);
		}
	}

	private readonly Channel<ProcessSiotWorkItem> dataChannel;

	private readonly Task task;

	private readonly CancellationTokenSource cancellationTokenSource;

	private readonly ILogger<ProcessSiotManager> logger;

	private readonly SIOTChannelService channelService;

	private readonly Dictionary<string, IVariableValue> writesCache = new Dictionary<string, IVariableValue>(128);

	private TagIndex? tagIndex;

	public Task Task => task;

	public ChannelWriter<ProcessSiotWorkItem> ChannelWriter => dataChannel.Writer;

	public int Count => dataChannel.Reader.Count;

	public bool IsAdapterReady => Volatile.Read(ref tagIndex) != null;

	public ProcessSiotManager(SIOTChannelService channelService, ILogger<ProcessSiotManager> logger)
	{
		this.channelService = channelService;
		this.logger = logger;
		dataChannel = Channel.CreateBounded<ProcessSiotWorkItem>(new BoundedChannelOptions(2048)
		{
			SingleReader = true,
			SingleWriter = true,
			FullMode = BoundedChannelFullMode.DropOldest
		});
		cancellationTokenSource = new CancellationTokenSource();
		channelService.determiner.OnLoaded += OnDeterminerLoaded;
		channelService.determiner.OnUnloaded += OnDeterminerUnloaded;
		OnDeterminerLoaded(null, channelService.determiner);
		task = System.Threading.Tasks.Task.Run((Func<Task?>)ProcessAsync);
	}

	private async Task ProcessAsync()
	{
		_ = 1;
		try
		{
			while (await dataChannel.Reader.WaitToReadAsync(cancellationTokenSource.Token))
			{
				ProcessSiotWorkItem item;
				while (dataChannel.Reader.TryRead(out item))
				{
					try
					{
						await ProcessItemAsync(item);
					}
					catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
					{
						return;
					}
					catch (Exception exception)
					{
						logger.LogError(exception, "Process siot item failed, traceId={traceId}", item.TraceId);
					}
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception ex3)
		{
			logger.LogWarning(ex3, ex3.Message);
		}
	}

	private async Task ProcessItemAsync(ProcessSiotWorkItem item)
	{
		SIOTChangeRequest request = item.Request;
		if (request.TagData.Count == 0)
		{
			return;
		}
		TagIndex index = GetTagIndex();
		if (index == null)
		{
			return;
		}
		if (logger.IsEnabled(LogLevel.Trace))
		{
			logger.LogTrace("Start process {traceId}", item.TraceId);
		}
		Dictionary<string, IVariableValue> writes = writesCache;
		writes.Clear();
		DateTime timestamp = item.ReceivedAt;
		if (!string.IsNullOrWhiteSpace(request.Timestamp) && DateTime.TryParseExact(request.Timestamp, "yyyyMMddTHHmmssfffZ", null, DateTimeStyles.None, out var result))
		{
			timestamp = result;
		}
		else if (channelService.logger.IsEnabled(LogLevel.Warning))
		{
			channelService.logger.LogWarning("Invalid siot timestamp: {timestamp}, traceId={traceId}", request.Timestamp, item.TraceId);
		}
		if (logger.IsEnabled(LogLevel.Information) && channelService.benchmarkLogger.IsStarted)
		{
			try
			{
				await channelService.benchmarkLogger.WriteChannel.WriteAsync(new SIOTBenchmarkItem(timestamp, request.TagData.ToDictionary((SIOTChangeTagDataItem x) => x.Name, (SIOTChangeTagDataItem x) => new CMS.Unit.RuntimeValue.SiotTagValue
				{
					Data = x.Data,
					Quality = ((x.Quality == SIOTChangeTagQuality.NotInited) ? SiotTagDataQuality.NotInited : ((SiotTagDataQuality)x.Quality))
				})));
			}
			catch (Exception ex)
			{
				channelService.logger.LogError(ex.ToString());
			}
		}
		List<string> list = new List<string>();
		foreach (SIOTChangeTagDataItem tagDatum in request.TagData)
		{
			try
			{
				if (string.IsNullOrEmpty(tagDatum.Name))
				{
					continue;
				}
				if (!index.TagMap.TryGetValue(tagDatum.Name, out VariableInfo value))
				{
					if (channelService.logger.IsEnabled(LogLevel.Trace))
					{
						channelService.logger.LogTrace("SIOT Changed unknown tag, name={name}, traceId={traceId}", tagDatum.Name, item.TraceId);
					}
					continue;
				}
				if (!channelService.logger.IsEnabled(LogLevel.Warning))
				{
					goto IL_0360;
				}
				IVariableValue entity = channelService.cache.GetEntity(tagDatum.Name);
				if (entity == null)
				{
					goto IL_0360;
				}
				DateTime value2 = timestamp;
				DateTime? updateTime = entity.UpdateTime;
				if (!(value2 < updateTime))
				{
					goto IL_0360;
				}
				list.Add(tagDatum.Name);
				continue;
				IL_0360:
				VariableValue variableValue = new VariableValue
				{
					Value = tagDatum.Data,
					DataQuality = (DataQuality)tagDatum.Quality,
					UpdateTime = timestamp,
					Tag = value
				};
				try
				{
					variableValue.SetClrValue(value);
				}
				catch (Exception exception)
				{
					variableValue.Value = null;
					variableValue.DataQuality = DataQuality.NotFormat;
					channelService.logger.LogWarning(exception, "Receive tag<{tag}> changed value<{value}> error", tagDatum.Name, tagDatum.Data);
				}
				writes[tagDatum.Name] = variableValue;
			}
			catch (Exception ex2)
			{
				channelService.logger.LogError(ex2, ex2.Message);
			}
		}
		channelService.cache.WriteAndNotify(writes, index.SiotAdapter, item.ReceivedAt, item.TraceId);
		if (list.Count > 0)
		{
			channelService.logger.LogWarning("Receive tags timestamp value<{timestamp:yyyyMMddHHmmssfff}> less than old value, traceId={traceId}, count={count}, tags={tags}", timestamp, item.TraceId, list.Count, string.Join(",", list));
		}
		if (channelService.logger.IsEnabled(LogLevel.Information))
		{
			channelService.logger.LogInformation("SIOT Changed applied, traceId={traceId}, writeCount={writeCount}, timestamp={timestamp:yyyyMMddHHmmssfff}, receivedAt={receivedAt:yyyyMMddHHmmssfff}", item.TraceId, writes.Count, timestamp, item.ReceivedAt);
		}
	}

	private TagIndex? GetTagIndex()
	{
		return Volatile.Read(ref tagIndex);
	}

	private void OnDeterminerLoaded(object? sender, IVariableTypeDeterminer determiner)
	{
		try
		{
			SiotVariableAdapter siotVariableAdapter = determiner.GetAdapterByName("siot") as SiotVariableAdapter;
			InnerVariableAdapter innerVariableAdapter = determiner.GetAdapterByName("system") as InnerVariableAdapter;
			if (siotVariableAdapter != null && innerVariableAdapter != null)
			{
				Volatile.Write(ref tagIndex, TagIndex.Build(siotVariableAdapter, innerVariableAdapter));
			}
			else
			{
				Volatile.Write(ref tagIndex, null);
			}
		}
		catch (InvalidOperationException)
		{
			Volatile.Write(ref tagIndex, null);
		}
	}

	private void OnDeterminerUnloaded(object? sender, IVariableTypeDeterminer determiner)
	{
		Volatile.Write(ref tagIndex, null);
	}

	public void Dispose()
	{
		cancellationTokenSource.Cancel();
		dataChannel.Writer.TryComplete();
		channelService.determiner.OnLoaded -= OnDeterminerLoaded;
		channelService.determiner.OnUnloaded -= OnDeterminerUnloaded;
	}
}
