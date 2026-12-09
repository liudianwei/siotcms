using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;

namespace CMS.Plugin.RuntimeVariable;

internal class TraceIdAsyncMachine<TKey, TResult> where TKey : notnull
{
	private readonly ConcurrentDictionary<TKey, TraceInfo<TResult>> map = new ConcurrentDictionary<TKey, TraceInfo<TResult>>();

	public int MapCount => map.Count;

	public void SetAllCancel()
	{
		foreach (KeyValuePair<TKey, TraceInfo<TResult>> item in map)
		{
			item.Value.Dispose();
		}
	}

	public void Clear()
	{
		map.Clear();
	}

	public TraceInfo<TResult> Add(TKey key, Activity? activity, TimeSpan timeout)
	{
		if (MapCount > 10000)
		{
			throw new Exception("TraceIdAsyncMachine 异步队列已满超过10000个");
		}
		TraceInfo<TResult> info = new TraceInfo<TResult>(activity, timeout);
		map.AddOrUpdate(key, info, (TKey val, TraceInfo<TResult> old) =>
		{
			old.Dispose();
			return info;
		});
		return info;
	}

	public bool TryComplate(TKey key, TResult result)
	{
		if (map.TryRemove(key, out var value))
		{
			value.Activity?.AddEvent(new ActivityEvent("Complated"));
			value.ResultChannel.Writer.TryWrite(result);
			return true;
		}
		return false;
	}
}
