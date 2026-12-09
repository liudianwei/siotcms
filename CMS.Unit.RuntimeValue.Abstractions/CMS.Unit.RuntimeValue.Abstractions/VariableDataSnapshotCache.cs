using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using CMS.Framework.Variable;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.RuntimeValue.Abstractions;

public class VariableDataSnapshotCache : IVariableDataSnapshotCache
{
	private readonly ConcurrentDictionary<string, VariableDataSnapshotCacheUnit> _cache = new ConcurrentDictionary<string, VariableDataSnapshotCacheUnit>();

	private readonly int _countLimit;

	private readonly TimeSpan _timeLimit;

	public int CountLimit => _countLimit;

	public TimeSpan TimeSpanLimit => _timeLimit;

	public VariableDataSnapshotCache(TimeSpan timeLimit, int countLimit)
	{
		if (countLimit <= 0)
		{
			throw new ArgumentOutOfRangeException("countLimit");
		}
		_timeLimit = timeLimit;
		_countLimit = countLimit;
	}

	public VariableInfo? GetInfo(string name)
	{
		if (_cache.TryGetValue(name, out VariableDataSnapshotCacheUnit value))
		{
			return value.Info;
		}
		return null;
	}

	public void AddValue(string name, IVariableValue value)
	{
		if (value == null || value.Tag == null)
		{
			return;
		}
		VariableDataSnapshotCacheUnit orAdd = _cache.GetOrAdd(name, (string key, (VariableInfo Tag, int Capacity) args) => new VariableDataSnapshotCacheUnit(key, args.Tag, args.Capacity), (value.Tag, _countLimit));
		lock (orAdd)
		{
			DateTime dateTime = DateTime.UtcNow;
			if (dateTime <= orAdd.LastUpdateTime)
			{
				dateTime = orAdd.LastUpdateTime.AddTicks(1L);
			}
			orAdd.Add(dateTime, value.Value);
			orAdd.LastUpdateTime = dateTime;
			orAdd.Trim(dateTime - _timeLimit);
		}
	}

	public object? GetValue(string name, DateTime timePoint)
	{
		if (_cache.TryGetValue(name, out VariableDataSnapshotCacheUnit value))
		{
			lock (value)
			{
				return value.GetValueAtTimePoint(timePoint);
			}
		}
		return null;
	}

	public object? GetValue(string name, int offsetPoint)
	{
		if (offsetPoint >= 0 && _cache.TryGetValue(name, out VariableDataSnapshotCacheUnit value))
		{
			lock (value)
			{
				return value.GetValueAtOffset(offsetPoint);
			}
		}
		return null;
	}

	public object? GetLastValue(string name)
	{
		return GetValue(name, 0);
	}

	public List<KeyValuePair<DateTime, object?>> GetValues(string name, TimeSpan relativeTimeSpan)
	{
		DateTime timePoint = DateTime.UtcNow - relativeTimeSpan;
		if (_cache.TryGetValue(name, out VariableDataSnapshotCacheUnit value))
		{
			lock (value)
			{
				return value.GetValuesSince(timePoint);
			}
		}
		return new List<KeyValuePair<DateTime, object>>();
	}

	public List<KeyValuePair<DateTime, object?>> GetValues(string name, int count)
	{
		if (count > 0 && _cache.TryGetValue(name, out VariableDataSnapshotCacheUnit value))
		{
			lock (value)
			{
				return value.GetValuesLatest(count);
			}
		}
		return new List<KeyValuePair<DateTime, object>>();
	}

	public Dictionary<string, object?> GetSnapshot(DateTime timePoint)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<string, VariableDataSnapshotCacheUnit> item in _cache)
		{
			VariableDataSnapshotCacheUnit value = item.Value;
			lock (value)
			{
				dictionary[item.Key] = value.GetValueAtTimePoint(timePoint);
			}
		}
		return dictionary;
	}

	public Dictionary<string, object?> GetLatestSnapshot()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<string, VariableDataSnapshotCacheUnit> item in _cache)
		{
			VariableDataSnapshotCacheUnit value = item.Value;
			lock (value)
			{
				dictionary[item.Key] = value.GetValueAtOffset(0);
			}
		}
		return dictionary;
	}

	public void Clear()
	{
		_cache.Clear();
	}
}
