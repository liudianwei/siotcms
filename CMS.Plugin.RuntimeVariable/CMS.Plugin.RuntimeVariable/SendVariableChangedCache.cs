using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Plugin.RuntimeVariable;

public class SendVariableChangedCache : IDisposable
{
	public Dictionary<string, List<TagChangedEventArgs>> Sends;

	public SemaphoreSlim LockSlim { get; }

	public IVariableDataCache Cache { get; }

	public IVariableDataCachePool CachePool { get; }

	public ConcurrentDictionary<string, IVariableDataCache> ClientDataCaches { get; }

	public ConcurrentDictionary<string, HashSet<string>> ClientConnections { get; }

	public SendVariableChangedCache(IVariableDataCache cache, IVariableDataCachePool cachePool)
	{
		Cache = cache;
		CachePool = cachePool;
		Sends = new Dictionary<string, List<TagChangedEventArgs>>();
		ClientDataCaches = new ConcurrentDictionary<string, IVariableDataCache>();
		ClientConnections = new ConcurrentDictionary<string, HashSet<string>>();
		Cache.TagChanged += OnCacheTagChanged;
		LockSlim = new SemaphoreSlim(1, 1);
	}

	public void Dispose()
	{
		Cache.TagChanged -= OnCacheTagChanged;
		foreach (IVariableDataCache value in ClientDataCaches.Values)
		{
			value.TagChanged -= OnCacheTagChanged;
		}
		ClientDataCaches.Clear();
		ClientConnections.Clear();
	}

	public void AddClientConnection(string clientId, string connectionId)
	{
		ClientDataCaches.AddOrUpdate(clientId, (string key) =>
		{
			IVariableDataCache dataCache = CachePool.GetDataCache(key);
			dataCache.TagChanged += OnCacheTagChanged;
			return dataCache;
		}, (string text, IVariableDataCache dataCache) => dataCache);
		ClientConnections.AddOrUpdate(clientId, new HashSet<string> { connectionId }, (string key, HashSet<string> values) =>
		{
			values.Add(connectionId);
			return values;
		});
	}

	public void RemoveClientConnection(string clientId, string connectionId)
	{
		if (!ClientConnections.TryGetValue(clientId, out HashSet<string> value) || !value.Contains(connectionId))
		{
			return;
		}
		value.Remove(connectionId);
		if (value.Count == 0)
		{
			ClientConnections.TryRemove(clientId, out HashSet<string> _);
			if (ClientDataCaches.TryGetValue(clientId, out IVariableDataCache value3))
			{
				value3.TagChanged -= OnCacheTagChanged;
				ClientDataCaches.TryRemove(clientId, out IVariableDataCache _);
			}
		}
	}

	private void OnCacheTagChanged(object? sender, TagChangedEventArgs e)
	{
		if (!(sender is IVariableDataCache variableDataCache))
		{
			return;
		}
		List<TagValueChanged> list = null;
		foreach (TagValueChanged changed in e.Changeds)
		{
			IVariableValue? variableValue = changed.New;
			if (variableValue == null || variableValue.Mode != ReadWriteMode.Write)
			{
				if (list == null)
				{
					list = new List<TagValueChanged>(e.Changeds.Count);
				}
				list.Add(changed);
			}
		}
		if (list == null || list.Count <= 0)
		{
			return;
		}
		TagChangedEventArgs item = ((list.Count == e.Changeds.Count) ? e : new TagChangedEventArgs(e.TraceId, list, e.VariableAdapter, e.Time));
		LockSlim.Wait();
		try
		{
			if (!Sends.TryGetValue(variableDataCache.Key, out List<TagChangedEventArgs> value))
			{
				value = new List<TagChangedEventArgs>(8);
				Sends.Add(variableDataCache.Key, value);
			}
			value.Add(item);
		}
		finally
		{
			LockSlim.Release();
		}
	}
}
