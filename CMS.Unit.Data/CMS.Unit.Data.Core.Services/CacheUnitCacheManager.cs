using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Unit.Data.Core.DataProcessingUnitImpl;
using CMS.Unit.Data.Core.Services.Cache;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.Logging;
using SYC.Threading;

namespace CMS.Unit.Data.Core.Services;

public class CacheUnitCacheManager
{
	private readonly IVariableDataCache _dataCache;

	private readonly IVariableTypeDeterminer _varTypeDeterminer;

	private readonly ILogger _logger;

	private readonly Dictionary<string, CacheUnitConfig> _cacheUnitConfigMap = new Dictionary<string, CacheUnitConfig>();

	private readonly Dictionary<string, ShareCache<KeyValuePair<string, object>[]>> _shareCacheMap = new Dictionary<string, ShareCache<KeyValuePair<string, object>[]>>();

	private readonly object _locker = new object();

	private readonly BackgroundThreadHelper _failureDataCleanupThread;

	public event CacheUnitCacheManagerDataChangeEventHandler<KeyValuePair<string, object>[]>? OnDataChange;

	public CacheUnitCacheManager(IVariableDataCache dataCache, IVariableTypeDeterminer varTypeDeterminer, ILogger<CacheUnitCacheManager> logger)
	{
		_dataCache = dataCache;
		_varTypeDeterminer = varTypeDeterminer;
		_logger = logger;
		_failureDataCleanupThread = new BackgroundThreadHelper(TimeSpan.FromSeconds(1.0), FailureDataCleanupThreadFunc);
		_failureDataCleanupThread.Start();
		_dataCache.TagChanged += OnTagValueChanged;
	}

	~CacheUnitCacheManager()
	{
		_dataCache.TagChanged -= OnTagValueChanged;
	}

	public void AddCacheInstance(CacheUnitConfig config)
	{
		lock (_locker)
		{
			if (!_cacheUnitConfigMap.ContainsKey(config.ID))
			{
				_cacheUnitConfigMap[config.ID] = config;
				InMemoryDataStorage<KeyValuePair<string, object>[]> inMemoryDataStorage = new InMemoryDataStorage<KeyValuePair<string, object>[]>();
				_shareCacheMap[config.ID] = new ShareCache<KeyValuePair<string, object>[]>(config.ID, inMemoryDataStorage);
				inMemoryDataStorage.Init();
				_shareCacheMap[config.ID].OnDataChange += DataChangeHandler;
			}
		}
	}

	public void RemoveCacheInstance(CacheUnitConfig config)
	{
		lock (_locker)
		{
			_cacheUnitConfigMap.Remove(config.ID);
			if (_shareCacheMap.Remove(config.ID, out ShareCache<KeyValuePair<string, object>[]> value))
			{
				value.UnInit();
				value.OnDataChange -= DataChangeHandler;
			}
		}
	}

	public bool TryGetCacheInstance(string id, out ShareCache<KeyValuePair<string, object>[]> cacheInstance)
	{
		return _shareCacheMap.TryGetValue(id, out cacheInstance);
	}

	private void DataChangeHandler(object sender, ShareCacheDataChangeEventArgs<KeyValuePair<string, object>[]> args)
	{
		if (sender is ShareCache<KeyValuePair<string, object>[]> shareCache)
		{
			CacheUnitCacheManagerDataChangeEventArgs<KeyValuePair<string, object>[]> args2 = new CacheUnitCacheManagerDataChangeEventArgs<KeyValuePair<string, object>[]>(shareCache.ID, args.Data, args.NotifyType);
			OnDataChange?.Invoke(this, args2);
		}
	}

	private void FailureDataCleanupThreadFunc()
	{
		_cacheUnitConfigMap.ToList().ForEach((KeyValuePair<string, CacheUnitConfig> kv) =>
		{
			ShareCache<KeyValuePair<string, object>[]> shareCache = _shareCacheMap[kv.Key];
			CacheUnitConfig config = kv.Value;
			List<CacheBase<KeyValuePair<string, object>[]>> cacheBases = shareCache.GetCacheBases();
			if (config.ExpirationTime.HasValue && config.ExpirationTime != 0)
			{
				List<KeyValuePair<string, object>[]> list = (from p in cacheBases
					where (DateTime.Now - p.Time).TotalSeconds > (double?)config.ExpirationTime
					select p.CacheItem).ToList();
				if (list.Any())
				{
					shareCache.Delete(list);
				}
			}
			cacheBases = shareCache.GetCacheBases();
			if (Enumerable.Count(cacheBases) > config.MaxCount)
			{
				List<KeyValuePair<string, object>[]> list2 = (from p in cacheBases.OrderByDescending((CacheBase<KeyValuePair<string, object>[]> p) => p.Time).Skip(config.MaxCount)
					select p.CacheItem).ToList();
				if (list2.Any())
				{
					shareCache.Delete(list2);
				}
			}
		});
	}

	private void OnTagValueChanged(object? sender, TagChangedEventArgs e)
	{
		if (e.Changeds.Count == 0)
		{
			return;
		}
		foreach (TagValueChanged item in e.Changeds)
		{
			string text = item.New?.Value?.ToString();
			if (!(text == "1") && !(text?.ToUpper() == "TRUE"))
			{
				continue;
			}
			_cacheUnitConfigMap.Values.Where((CacheUnitConfig p) => p.CleanUpVariableName == item.Name).ToList().ForEach((CacheUnitConfig cacheUnitConfig) =>
			{
				if (TryGetCacheInstance(cacheUnitConfig.ID, out ShareCache<KeyValuePair<string, object>[]> cacheInstance))
				{
					cacheInstance.Clear();
				}
			});
		}
	}
}
