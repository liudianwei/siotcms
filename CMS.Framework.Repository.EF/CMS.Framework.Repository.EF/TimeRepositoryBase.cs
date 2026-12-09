using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository.Entities;
using Microsoft.EntityFrameworkCore;

namespace CMS.Framework.Repository.EF;

public abstract class TimeRepositoryBase<T> : RepositoryBase<T>, ITimeRepository<T>, IRepository<T> where T : TimeEntityBase
{
	public TimeRepositoryBase(DbContext dbContext)
		: base(dbContext)
	{
	}

	public override T Add(T entity)
	{
		InitCreateTime(entity);
		entity.UpdateTime = entity.CreateTime;
		return base.Add(entity);
	}

	public override Task<T> AddAsync(T entity)
	{
		InitCreateTime(entity);
		entity.UpdateTime = entity.CreateTime;
		return base.AddAsync(entity);
	}

	public override IEnumerable<T> AddRange(IEnumerable<T> entities)
	{
		foreach (T entity in entities)
		{
			InitCreateTime(entity);
			entity.UpdateTime = entity.CreateTime;
		}
		return base.AddRange(entities);
	}

	public override Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities)
	{
		foreach (T entity in entities)
		{
			InitCreateTime(entity);
			entity.UpdateTime = entity.CreateTime;
		}
		return base.AddRangeAsync(entities);
	}

	public override T Update(T entity)
	{
		entity.UpdateTime = DateTime.Now;
		return base.Update(entity);
	}

	public override Task<T> UpdateAsync(T entity)
	{
		entity.UpdateTime = DateTime.Now;
		return base.UpdateAsync(entity);
	}

	public override IEnumerable<T> UpdateRange(IEnumerable<T> entities)
	{
		foreach (T entity in entities)
		{
			entity.UpdateTime = DateTime.Now;
		}
		return base.UpdateRange(entities);
	}

	public override Task<IEnumerable<T>> UpdateRangeAsync(IEnumerable<T> entities)
	{
		foreach (T entity in entities)
		{
			entity.UpdateTime = DateTime.Now;
		}
		return base.UpdateRangeAsync(entities);
	}

	private void InitCreateTime(T entity)
	{
		_ = entity.CreateTime;
		if (entity.CreateTime == default(DateTime))
		{
			entity.CreateTime = DateTime.Now;
		}
	}
}
