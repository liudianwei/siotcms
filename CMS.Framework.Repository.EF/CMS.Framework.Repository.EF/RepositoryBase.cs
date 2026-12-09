using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CMS.Framework.Repository.EF;

public abstract class RepositoryBase<TEntity> : IRepository<TEntity> where TEntity : class
{
	protected DbContext DbContext { get; set; }

	public RepositoryBase(DbContext dbContext)
	{
		DbContext = dbContext;
		SetCommandTimeout(2);
	}

	public void SetCommandTimeout(int seconds)
	{
		DbContext.Database.SetCommandTimeout(seconds);
	}

	public virtual TEntity Add(TEntity entity)
	{
		DbContext.Set<TEntity>().Add(entity);
		DbContext.SaveChanges();
		return entity;
	}

	public virtual async Task<TEntity> AddAsync(TEntity entity)
	{
		await DbContext.Set<TEntity>().AddAsync(entity);
		await DbContext.SaveChangesAsync();
		return entity;
	}

	public virtual IEnumerable<TEntity> AddRange(IEnumerable<TEntity> entities)
	{
		DbContext.Set<TEntity>().AddRange(entities);
		DbContext.SaveChanges();
		return entities;
	}

	public virtual async Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities)
	{
		await DbContext.Set<TEntity>().AddRangeAsync(entities);
		await DbContext.SaveChangesAsync();
		return entities;
	}

	public virtual TEntity Update(TEntity entity)
	{
		TEntity entity2 = DbContext.Set<TEntity>().Update(entity).Entity;
		DbContext.SaveChanges();
		return entity2;
	}

	public virtual async Task<TEntity> UpdateAsync(TEntity entity)
	{
		TEntity update = DbContext.Set<TEntity>().Update(entity).Entity;
		await DbContext.SaveChangesAsync();
		return update;
	}

	public virtual IEnumerable<TEntity> UpdateRange(IEnumerable<TEntity> entities)
	{
		DbContext.Set<TEntity>().UpdateRange(entities);
		DbContext.SaveChanges();
		return entities;
	}

	public virtual async Task<IEnumerable<TEntity>> UpdateRangeAsync(IEnumerable<TEntity> entities)
	{
		DbContext.Set<TEntity>().UpdateRange(entities);
		await DbContext.SaveChangesAsync();
		return entities;
	}

	public void Delete(TEntity entity)
	{
		DbContext.Set<TEntity>().Remove(entity);
		DbContext.SaveChanges();
	}

	public async Task DeleteAsync(TEntity entity)
	{
		DbContext.Set<TEntity>().Remove(entity);
		await DbContext.SaveChangesAsync();
	}

	public void DeleteRange(IEnumerable<TEntity> entities)
	{
		DbContext.Set<TEntity>().RemoveRange(entities);
		DbContext.SaveChanges();
	}

	public async Task DeleteRangeAsync(IEnumerable<TEntity> entities)
	{
		DbContext.Set<TEntity>().RemoveRange(entities);
		await DbContext.SaveChangesAsync();
	}

	public virtual TEntity? Find(object primaryKey)
	{
		TEntity val = DbContext.Set<TEntity>().Find(primaryKey);
		if (val != null)
		{
			DbContext.Entry(val).State = EntityState.Detached;
		}
		return val;
	}

	public virtual async Task<TEntity?> FindAsync(object primaryKey)
	{
		TEntity val = await DbContext.Set<TEntity>().FindAsync(primaryKey);
		if (val != null)
		{
			DbContext.Entry(val).State = EntityState.Detached;
		}
		return val;
	}

	public virtual IEnumerable<TEntity> GetAll()
	{
		return DbContext.Set<TEntity>().AsNoTracking().ToArray();
	}

	public virtual async Task<IEnumerable<TEntity>> GetAllAsync()
	{
		return await DbContext.Set<TEntity>().AsNoTracking().ToArrayAsync();
	}

	public virtual IQueryable<TEntity> AsQueryable()
	{
		return DbContext.Set<TEntity>().AsNoTracking();
	}

	public virtual IAsyncEnumerable<TEntity> AsAsyncEnumerable()
	{
		return AsQueryable().AsAsyncEnumerable();
	}
}
