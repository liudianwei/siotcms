using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository.EF;
using CMS.Framework.Repository.Entities;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Trend.Repository;

public class BaseRepository<TEntity, TDbContext> : TimeRepositoryBase<TEntity> where TEntity : TimeEntityBase where TDbContext : DbContext
{
	public BaseRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public override async Task<IEnumerable<TEntity>> UpdateRangeAsync(IEnumerable<TEntity> entities)
	{
		DbContext.Set<TEntity>().UpdateRange(entities);
		foreach (TEntity entity in entities)
		{
			entity.UpdateTime = DateTime.Now;
			DbContext.Entry(entity).Property((TEntity e) => e.CreateTime).IsModified = false;
		}
		await DbContext.SaveChangesAsync();
		return entities;
	}
}
