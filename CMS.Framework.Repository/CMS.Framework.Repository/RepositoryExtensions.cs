using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace CMS.Framework.Repository;

/// <summary>
/// 对<see cref="T:CMS.Framework.Repository.IRepository`1" />的扩展
/// </summary>
public static class RepositoryExtensions
{
	public static void Delete<TEntity>(this IRepository<TEntity> repository, object primaryKey) where TEntity : class
	{
		TEntity val = repository.Find(primaryKey);
		if (val != null)
		{
			repository.Delete(val);
		}
	}

	public static async Task DeleteAsync<TEntity>(this IRepository<TEntity> repository, object primaryKey) where TEntity : class
	{
		TEntity val = await repository.FindAsync(primaryKey);
		if (val != null)
		{
			await repository.DeleteAsync(val);
		}
	}

	public static void DeleteRange<TEntity>(this IRepository<TEntity> repository, IEnumerable<object> primaryKeyList) where TEntity : class
	{
		List<TEntity> list = new List<TEntity>();
		foreach (object primaryKey in primaryKeyList)
		{
			TEntity val = repository.Find(primaryKey);
			if (val != null)
			{
				list.Add(val);
			}
		}
		repository.DeleteRange(list);
	}

	public static async Task DeleteRangeAsync<TEntity>(this IRepository<TEntity> repository, IEnumerable<object> primaryKeyList) where TEntity : class
	{
		List<TEntity> deleteEntities = new List<TEntity>();
		foreach (object primaryKey in primaryKeyList)
		{
			TEntity val = await repository.FindAsync(primaryKey);
			if (val != null)
			{
				deleteEntities.Add(val);
			}
		}
		await repository.DeleteRangeAsync(deleteEntities);
	}

	public static IEnumerable<TEntity> Search<TEntity>(this IRepository<TEntity> repository, Expression<Func<TEntity, bool>> predicate) where TEntity : class
	{
		return repository.AsQueryable().Where(predicate).ToList();
	}

	public static async Task<IEnumerable<TEntity>> SearchAsync<TEntity>(this IRepository<TEntity> repository, Expression<Func<TEntity, bool>> predicate) where TEntity : class
	{
		return await repository.AsQueryable().Where(predicate).ToListAsync();
	}

	public static TEntity? Single<TEntity>(this IRepository<TEntity> repository, Expression<Func<TEntity, bool>> predicate) where TEntity : class
	{
		return repository.AsQueryable().SingleOrDefault(predicate);
	}

	public static Task<TEntity?> SingleAsync<TEntity>(this IRepository<TEntity> repository, Expression<Func<TEntity, bool>> predicate) where TEntity : class
	{
		return Task.FromResult(repository.AsQueryable().SingleOrDefault(predicate));
	}
}
