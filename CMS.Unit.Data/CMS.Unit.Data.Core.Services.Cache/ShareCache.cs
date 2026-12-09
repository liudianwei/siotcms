using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using CMS.Framework.DataPipline;

namespace CMS.Unit.Data.Core.Services.Cache;

public class ShareCache<T> where T : class
{
	private readonly ICacheStorage<T> _dataStorage;

	public string ID { get; }

	public event ShareCacheDataChangeEventHandler<T>? OnDataChange;

	public ShareCache(string id, ICacheStorage<T> dataStorage)
	{
		ID = id;
		_dataStorage = dataStorage;
		_dataStorage.Init();
	}

	public List<CacheBase<T>> GetCacheBases()
	{
		return _dataStorage.CacheBases;
	}

	public void Clear()
	{
		ClearStorage();
		ShareCacheDataChangeEventArgs<T> args = new ShareCacheDataChangeEventArgs<T>(new List<T>(), NotifyType.Clear);
		OnDataChange?.Invoke(this, args);
	}

	public int Insert(IEnumerable<T> lstModel)
	{
		List<T> list = lstModel.ToList();
		List<CacheBase<T>> lstModel2 = MapToCacheBase(list);
		int result = _dataStorage.Insert(lstModel2);
		ShareCacheDataChangeEventArgs<T> args = new ShareCacheDataChangeEventArgs<T>(list, NotifyType.Add);
		ShareCacheDataChangeEventHandler<T>? shareCacheDataChangeEventHandler = OnDataChange;
		if (shareCacheDataChangeEventHandler != null)
		{
			shareCacheDataChangeEventHandler(this, args);
			return result;
		}
		return result;
	}

	public int Insert(T modle)
	{
		return Insert(new List<T> { modle });
	}

	public int Delete(IEnumerable<T> lstModel)
	{
		List<T> list = lstModel.ToList();
		List<CacheBase<T>> lstModel2 = MapToCacheBase(list);
		int result = _dataStorage.Delete(lstModel2);
		ShareCacheDataChangeEventArgs<T> args = new ShareCacheDataChangeEventArgs<T>(list, NotifyType.Delete);
		ShareCacheDataChangeEventHandler<T>? shareCacheDataChangeEventHandler = OnDataChange;
		if (shareCacheDataChangeEventHandler != null)
		{
			shareCacheDataChangeEventHandler(this, args);
			return result;
		}
		return result;
	}

	public int Delete(T model)
	{
		return Delete(new List<T> { model });
	}

	public int Update(IEnumerable<T> lstModel)
	{
		List<T> list = lstModel.ToList();
		List<CacheBase<T>> lstModel2 = MapToCacheBase(list);
		int result = _dataStorage.Update(lstModel2);
		ShareCacheDataChangeEventArgs<T> args = new ShareCacheDataChangeEventArgs<T>(list, NotifyType.Update);
		ShareCacheDataChangeEventHandler<T>? shareCacheDataChangeEventHandler = OnDataChange;
		if (shareCacheDataChangeEventHandler != null)
		{
			shareCacheDataChangeEventHandler(this, args);
			return result;
		}
		return result;
	}

	public int Update(T model)
	{
		return Update(new List<T> { model });
	}

	public int AddOrUpdate(IEnumerable<T> lstModel)
	{
		List<T> list = lstModel.ToList();
		int num = Insert(list);
		if (num != Enumerable.Count(list))
		{
			num += Update(list);
		}
		return num;
	}

	public int AddOrUpdate(T model)
	{
		return AddOrUpdate(new List<T> { model });
	}

	public IEnumerable<T> Query(Expression<Func<T, bool>> whereLamdba = null)
	{
		return _dataStorage.Query(whereLamdba);
	}

	public void UnInit()
	{
		Clear();
		_dataStorage.UnInit();
	}

	private List<T> ClearStorage()
	{
		List<T> result = _dataStorage.Query().ToList();
		_dataStorage.Clear();
		return result;
	}

	private List<CacheBase<T>> MapToCacheBase(List<T> batchData)
	{
		if (batchData is List<Dictionary<string, object>>)
		{
			return MapToCacheBaseFromDictionary(batchData);
		}
		if (batchData is List<KeyValuePair<string, object>[]>)
		{
			return MapToCacheBaseFromUnionValueKeyValuePair(batchData);
		}
		return MapToCacheBaseFromClassInstance(batchData);
	}

	private List<CacheBase<T>> MapToCacheBaseFromUnionValueKeyValuePair(List<T> batchData)
	{
		List<CacheBase<T>> result = new List<CacheBase<T>>();
		batchData.ForEach((T p) =>
		{
			if (p is KeyValuePair<string, object>[] source)
			{
				KeyValuePair<string, object>[] array = source.OrderBy((KeyValuePair<string, object> keyValuePair2) => keyValuePair2.Key.Length).ToArray();
				int num = 0;
				bool flag = false;
				KeyValuePair<string, object>[] array2 = array;
				foreach (KeyValuePair<string, object> keyValuePair in array2)
				{
					if (keyValuePair.Key.ToLower().Contains("_id"))
					{
						flag = true;
						break;
					}
					num++;
				}
				if (!flag)
				{
					throw new KeyNotFoundException("未找到合适的CacheBase主键 Item " + array.ToJsonString());
				}
				result.Add(new CacheBase<T>
				{
					ID = array[num].ToString(),
					CacheItem = p
				});
			}
		});
		return result;
	}

	private static List<CacheBase<T>> MapToCacheBaseFromClassInstance(List<T> batchData)
	{
		PropertyInfo keyProperty = typeof(T).GetProperties().FirstOrDefault((PropertyInfo p) => p.PropertyType == typeof(string) && p.GetCustomAttribute<KeyAttribute>() != null);
		if (keyProperty == null)
		{
			keyProperty = typeof(T).GetProperties().FirstOrDefault((PropertyInfo p) => p.PropertyType == typeof(string) && p.Name.ToUpper() == "ID");
		}
		if (keyProperty == null)
		{
			throw new KeyNotFoundException("未找到合适的CacheBase主键 ItemType " + typeof(T).FullName);
		}
		return batchData.ConvertAll((T p) => new CacheBase<T>
		{
			ID = (string)keyProperty.GetValue(p),
			CacheItem = p
		});
	}

	private static List<CacheBase<T>> MapToCacheBaseFromDictionary(List<T> batchData)
	{
		List<CacheBase<T>> result = new List<CacheBase<T>>();
		batchData.ForEach((T p) =>
		{
			if (p is Dictionary<string, object> { Keys: var keys } dictionary)
			{
				string text = keys.OrderBy((string k) => k.Length).FirstOrDefault((string k) => k.ToLower().Contains("_id"));
				if (text == null)
				{
					throw new KeyNotFoundException("未找到合适的CacheBase主键 Item " + dictionary.ToJsonString());
				}
				result.Add(new CacheBase<T>
				{
					ID = dictionary[text].ToString(),
					CacheItem = p
				});
			}
		});
		return result;
	}
}
