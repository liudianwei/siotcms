using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace CMS.Unit.Data.Core.Services.Cache;

public class InMemoryDataStorage<T> : ICacheStorage<T>
{
	private Dictionary<string, CacheBase<T>> _cache;

	private readonly object _locker = new object();

	public List<CacheBase<T>> CacheBases
	{
		get
		{
			lock (_locker)
			{
				return _cache.Values.ToList();
			}
		}
	}

	public IEnumerable<T> Query(Expression<Func<T, bool>> whereLamdba)
	{
		lock (_locker)
		{
			if (_cache == null)
			{
				return new List<T>();
			}
			if (whereLamdba == null)
			{
				return _cache.Values.Select((CacheBase<T> p) => p.CacheItem).ToList();
			}
			return _cache.Values.Select((CacheBase<T> p) => p.CacheItem).ToList().Where(whereLamdba.Compile());
		}
	}

	public int Insert(IEnumerable<CacheBase<T>> lstModel)
	{
		lock (_locker)
		{
			if (_cache == null)
			{
				return -1;
			}
			int num = 0;
			List<CacheBase<T>> list = lstModel.ToList();
			list.RemoveAll((CacheBase<T> p) => p == null || string.IsNullOrEmpty(p.ID));
			foreach (CacheBase<T> item in list)
			{
				if (!_cache.ContainsKey(item.ID))
				{
					_cache.Add(item.ID, item);
					num++;
				}
			}
			return num;
		}
	}

	public int Delete(IEnumerable<CacheBase<T>> lstModel)
	{
		lock (_locker)
		{
			if (_cache == null)
			{
				return -1;
			}
			int num = 0;
			List<CacheBase<T>> list = lstModel.ToList();
			list.RemoveAll((CacheBase<T> p) => p == null || string.IsNullOrEmpty(p.ID));
			foreach (CacheBase<T> item in list)
			{
				if (_cache.ContainsKey(item.ID))
				{
					_cache.Remove(item.ID);
					num++;
				}
			}
			return num;
		}
	}

	public int Update(IEnumerable<CacheBase<T>> lstModel)
	{
		lock (_locker)
		{
			if (_cache == null)
			{
				return -1;
			}
			int num = 0;
			List<CacheBase<T>> list = lstModel.ToList();
			list.RemoveAll((CacheBase<T> p) => p == null || string.IsNullOrEmpty(p.ID));
			foreach (CacheBase<T> item in list)
			{
				if (_cache.ContainsKey(item.ID))
				{
					_cache[item.ID] = item;
					num++;
				}
			}
			return num;
		}
	}

	public bool Clear()
	{
		lock (_locker)
		{
			if (_cache == null)
			{
				return false;
			}
			_cache.Clear();
			return true;
		}
	}

	public void Init()
	{
		_cache = new Dictionary<string, CacheBase<T>>();
	}

	public void UnInit()
	{
		Clear();
		_cache = null;
	}
}
