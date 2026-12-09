using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Connection.Models;
using CMS.Unit.Connection.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Connection.Repository;

public class CloudVariableItemRepository<TDbContext> : RepositoryBase<CloudVariableItem>, ICloudVariableItemRepository, IRepository<CloudVariableItem> where TDbContext : DbContext
{
	public CloudVariableItemRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public override async Task<CloudVariableItem?> FindAsync(object primaryKey)
	{
		return await DbContext.Set<CloudVariableItem>().FindAsync(primaryKey);
	}

	public override IEnumerable<CloudVariableItem> GetAll()
	{
		return DbContext.Set<CloudVariableItem>().ToArray();
	}

	public override async Task<IEnumerable<CloudVariableItem>> GetAllAsync()
	{
		return await EntityFrameworkQueryableExtensions.ToArrayAsync(DbContext.Set<CloudVariableItem>());
	}

	public Task<bool> AnyAsync(Expression<Func<CloudVariableItem, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
	{
		return DbContext.Set<CloudVariableItem>().AnyAsync(predicate, cancellationToken);
	}

	public Task<List<CloudVariableItem>> GetItemsByNamesAsync(string[] names)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<CloudVariableItem>()
			where Enumerable.Contains(names, o.CouldName)
			select o);
	}

	public Task<List<CloudVariableItem>> GetItemsAsync(Guid?[] itemIds)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<CloudVariableItem>()
			where Enumerable.Contains(itemIds, o.Id)
			select o);
	}

	public Task<List<CloudVariableItem>> GetItemsByConnectionItemIdsAsync(long[] connectionItemIds)
	{
		_ = EntityFrameworkQueryableExtensions.ToArrayAsync(DbContext.Set<CloudVariableItem>()).Result;
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<CloudVariableItem>()
			where Enumerable.Contains(connectionItemIds, o.ConnectionItemId)
			select o);
	}
}
