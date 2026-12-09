using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.RuntimeValue.Abstractions;

public abstract class VariableAdapterBase : IVariableAdapter, IDisposable
{
	public IVariableDataCachePool DataCachePool { get; }

	public abstract string Name { get; }

	public abstract IReadOnlySet<string> SupportVariables { get; }

	public abstract IVariableLookup VariableLookup { get; }

	protected VariableAdapterBase(IVariableDataCachePool dataCache)
	{
		DataCachePool = dataCache;
	}

	public abstract VariableInfo? GetTag(string name);

	public async Task<ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>?> ReadVariableAsync(IReadOnlyList<string> names, Guid? traceId = null, CancellationToken token = default(CancellationToken))
	{
		if (names.Count == 0)
		{
			return new ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>>
			{
				Code = ReadWriteCodeResult.Success,
				Content = new Dictionary<string, IVariableValue>(0)
			};
		}
		ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await OnReadVariableAsync(names, traceId, token);
		IReadOnlyList<string> readOnlyList = NeedCacheRead(names, readWriteResult);
		if (readWriteResult?.Content != null && readOnlyList.Count > 0)
		{
			Dictionary<string, IVariableValue> dictionary = new Dictionary<string, IVariableValue>();
			DateTime now = DateTime.Now;
			foreach (string item in readOnlyList)
			{
				if (readWriteResult.Content.TryGetValue(item, out var value) && value != null && value.Value != null && value.DataQuality == DataQuality.Good)
				{
					dictionary[item] = value;
				}
			}
			OnReadAndCaching(dictionary, ref now);
			WriteValueToAutoDataCache(dictionary, now);
		}
		return readWriteResult;
	}

	protected abstract Task<ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>?> OnReadVariableAsync(IReadOnlyList<string> names, Guid? traceId = null, CancellationToken token = default(CancellationToken));

	protected abstract Task<ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>?> OnWriteVariableAsync(IReadOnlyDictionary<string, object?> variables, Guid? traceId = null, bool force = false, CancellationToken token = default(CancellationToken));

	protected virtual bool NeedCacheWriteAndNotify(IReadOnlyDictionary<string, object?> variables, ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>? result)
	{
		return true;
	}

	protected virtual IReadOnlyList<string> NeedCacheRead(IReadOnlyList<string> names, ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>? result)
	{
		return names;
	}

	protected virtual IVariableDataCache? GetDataCache(VariableScopeType scopeType)
	{
		return scopeType switch
		{
			VariableScopeType.Server => DataCachePool.Default, 
			VariableScopeType.Client => DataCachePool.TryGetDataCacheForClientId(), 
			_ => DataCachePool.Default, 
		};
	}

	protected virtual void WriteValueToDataCache(string key, Dictionary<string, IVariableValue> map, DateTime now)
	{
		if (map.Count != 0)
		{
			IVariableDataCache dataCache = DataCachePool.GetDataCache(key);
			WriteValueToDataCache(dataCache, map, now);
		}
	}

	protected virtual void WriteValueToDataCache(IVariableDataCache dataCache, Dictionary<string, IVariableValue> map, DateTime now)
	{
		if (map.Count != 0 && dataCache != null)
		{
			dataCache.WriteAndNotify(map, this, now);
		}
	}

	protected virtual void WriteValueToAutoDataCache(Dictionary<string, IVariableValue> map, DateTime now)
	{
		if (map.Count == 0)
		{
			return;
		}
		foreach (IGrouping<VariableScopeType, KeyValuePair<string, IVariableValue>> item in from x in map
			group x by x.Value.Tag?.ScopeType ?? VariableScopeType.Server)
		{
			IVariableDataCache? dataCache = GetDataCache(item.Key);
			if (dataCache != null)
			{
				dataCache.WriteAndNotify(item.ToDictionary((KeyValuePair<string, IVariableValue> x) => x.Key, (KeyValuePair<string, IVariableValue> x) => x.Value), this, now);
			}
		}
	}

	public Task<ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>?> WriteVariableAsync(IReadOnlyDictionary<string, object?> variables, CancellationToken token = default(CancellationToken), IEnumerable<string>? notifyVariables = null, Guid? traceId = null)
	{
		return WriteVariableAsync(variables, traceId, notifyVariables, force: false, token);
	}

	public async Task<ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>?> WriteVariableAsync(IReadOnlyDictionary<string, object?> variables, Guid? traceId = null, IEnumerable<string>? notifyVariables = null, bool force = false, CancellationToken token = default(CancellationToken))
	{
		if (variables.Count == 0)
		{
			return new ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>
			{
				Code = ReadWriteCodeResult.Success,
				Content = new Dictionary<string, DataQuality?>(0)
			};
		}
		ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>> readWriteResult = await OnWriteVariableAsync(variables, traceId, force, token);
		if (NeedCacheWriteAndNotify(variables, readWriteResult) && readWriteResult?.Content != null)
		{
			Dictionary<string, IVariableValue> dictionary = new Dictionary<string, IVariableValue>();
			DateTime now = DateTime.Now;
			foreach (KeyValuePair<string, object> variable in variables)
			{
				VariableInfo tag = GetTag(variable.Key);
				if (tag == null || !readWriteResult.Content.TryGetValue(variable.Key, out var value) || (notifyVariables != null && !notifyVariables.Contains(variable.Key)))
				{
					continue;
				}
				_ = variable.Value;
				if (value == DataQuality.Good)
				{
					try
					{
						bool truncate = tag.Type == VariableType.Inner;
						object value2 = VarValueConverter.ToValue(variable.Value?.ToString(), tag.DataType, truncate);
						dictionary[variable.Key] = new VariableValue
						{
							DataQuality = value,
							Tag = tag,
							UpdateTime = now,
							Value = value2,
							Mode = GetReadWriteMode(variable.Key).GetValueOrDefault()
						};
					}
					catch (Exception)
					{
					}
				}
			}
			OnWriteAndNotifying(dictionary, ref now);
			WriteValueToAutoDataCache(dictionary, now);
			Activity.Current?.AddEvent(new ActivityEvent("Notified"));
		}
		if (readWriteResult?.Content != null)
		{
			Activity? current2 = Activity.Current;
			if (current2 != null)
			{
				ActivityTagsCollection tags = new ActivityTagsCollection(readWriteResult.Content.Select((KeyValuePair<string, DataQuality?> x) => new KeyValuePair<string, object>(x.Key, x.Value)));
				current2.AddEvent(new ActivityEvent("End", default, tags));
			}
		}
		else
		{
			Activity.Current?.AddEvent(new ActivityEvent("End"));
		}
		return readWriteResult;
	}

	protected virtual void OnWriteAndNotifying(Dictionary<string, IVariableValue> map, ref DateTime now)
	{
	}

	protected virtual void OnReadAndCaching(Dictionary<string, IVariableValue> map, ref DateTime now)
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public Task ReceivedTagChangedAsync(object? sender, TagChangedEventArgs args)
	{
		return OnReceivedTagChangedAsync(sender, args);
	}

	protected virtual Task OnReceivedTagChangedAsync(object? sender, TagChangedEventArgs args)
	{
		return Task.CompletedTask;
	}

	public abstract ReadWriteMode? GetReadWriteMode(string name);
}
