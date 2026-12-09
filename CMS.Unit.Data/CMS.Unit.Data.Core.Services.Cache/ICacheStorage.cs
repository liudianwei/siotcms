using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace CMS.Unit.Data.Core.Services.Cache;

public interface ICacheStorage<T>
{
	List<CacheBase<T>> CacheBases { get; }

	IEnumerable<T> Query(Expression<Func<T, bool>> whereLamdba = null);

	int Insert(IEnumerable<CacheBase<T>> lstModel);

	int Delete(IEnumerable<CacheBase<T>> lstModel);

	int Update(IEnumerable<CacheBase<T>> lstModel);

	bool Clear();

	void Init();

	void UnInit();
}
