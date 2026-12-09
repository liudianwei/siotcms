using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.RuntimeValue.Abstractions;

public static class VariableDataCacheExtensions
{
	public static bool KeepGoodValues { get; set; } = true;

	public static ILogger? Logger { get; set; }

	public static IDisposable CreateChannel(this IVariableDataCache cache, string name, Func<TagChangedEventArgs, CancellationToken, Task> func, ILogger<VariableChannel>? logger = null, bool waitListener = true, TimeSpan? timeout = null, bool continueCaptureContext = false, IReadOnlySet<string>? variableFilter = null)
	{
		return cache.CreateChannel(name, new DelegateVariableChannelListener(func), logger, waitListener, timeout, continueCaptureContext, variableFilter);
	}

	public static IDisposable CreateChannel(this IVariableDataCache cache, string name, IVariableChannelListener channelListener, ILogger<VariableChannel>? logger = null, bool waitListener = true, TimeSpan? timeout = null, bool continueCaptureContext = false, IReadOnlySet<string>? variableFilter = null)
	{
		if (logger == null)
		{
			logger = cache.LoggerFactory.CreateLogger<VariableChannel>();
		}
		VariableChannel variableChannel = new VariableChannel(name, channelListener, logger, waitListener, timeout, continueCaptureContext, variableFilter);
		cache.RegistVariableChannel(variableChannel);
		return variableChannel;
	}

	public static void WriteAndNotify(this IVariableDataCache dataCache, IReadOnlyDictionary<string, IVariableValue> datas, IVariableAdapter? adapter, DateTime? now = null, IReadOnlyDictionary<string, object?>? features = null)
	{
		string traceId = ((features != null && features.TryGetValue("traceId", out object value) && value is string text && !string.IsNullOrEmpty(text)) ? text : Guid.NewGuid().ToString());
		dataCache.WriteAndNotify(datas, adapter, now, traceId);
	}

	public static void WriteAndNotify(this IVariableDataCache dataCache, IReadOnlyDictionary<string, IVariableValue> datas, IVariableAdapter? adapter, DateTime? now, object traceId)
	{
		DateTime valueOrDefault = now.GetValueOrDefault();
		if (!now.HasValue)
		{
			valueOrDefault = DateTime.Now;
			now = valueOrDefault;
		}
		List<TagValueChanged> changed = null;
		dataCache.Write((IDictionary<string, IVariableValue> map) =>
		{
			foreach (KeyValuePair<string, IVariableValue> data in datas)
			{
				map.TryGetValue(data.Key, out IVariableValue value);
				if (value != null && data.Value != null && value.UpdateTime > data.Value.UpdateTime)
				{
					Logger?.LogWarning("Tag {tag}: new time {new_time} is less than old time {old_time}, drop value {value}", data.Key, data.Value.UpdateTime, value.UpdateTime, data.Value.Value);
				}
				else
				{
					if (KeepGoodValues && data.Value != null && data.Value.DataQuality != DataQuality.Good)
					{
						data.Value.Value = value?.Value;
					}
					map[data.Key] = data.Value;
					if (value == null || value.Value == null || !value.Value.Equals(data.Value?.Value) || value.DataQuality != data.Value?.DataQuality)
					{
						if (changed == null)
						{
							changed = new List<TagValueChanged>(datas.Count);
						}
						changed.Add(new TagValueChanged(data.Key, value, data.Value));
					}
				}
			}
		});
		if (changed != null && changed.Count > 0)
		{
			dataCache.RaiseTagChanged(new TagChangedEventArgs(traceId, changed, adapter, now.Value));
		}
	}
}
