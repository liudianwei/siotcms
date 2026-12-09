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

public class TableItemRepository<TDbContext> : RepositoryBase<TableItem>, ITableItemRepository, IRepository<TableItem> where TDbContext : DbContext
{
	public TableItemRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public override async Task<TableItem?> FindAsync(object primaryKey)
	{
		return await DbContext.Set<TableItem>().FindAsync(primaryKey);
	}

	public override IEnumerable<TableItem> GetAll()
	{
		return DbContext.Set<TableItem>().ToArray();
	}

	public override async Task<IEnumerable<TableItem>> GetAllAsync()
	{
		return await EntityFrameworkQueryableExtensions.ToArrayAsync(DbContext.Set<TableItem>());
	}

	public Task<bool> AnyAsync(Expression<Func<TableItem, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
	{
		return DbContext.Set<TableItem>().AnyAsync(predicate, cancellationToken);
	}

	public Task<List<TableItem>> GetTableItemsAsync(long[] tableItemIds)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<TableItem>()
			where Enumerable.Contains(tableItemIds, o.Id)
			select o);
	}

	public Task<List<TableItem>> GetTableItemsByConnectionItemIdsAsync(long[] connectionItemIds)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<TableItem>()
			where Enumerable.Contains(connectionItemIds, o.ConnectionItemId)
			select o);
	}

	public Task<List<TableItemTrigger>> GetTableItemTriggersAsync(long tableItemId)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<TableItemTrigger>()
			where o.TableItemId == tableItemId
			select o);
	}

	public Task<List<TableItemTrigger>> GetTableItemTriggersAsync(long[] tableItemIds)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<TableItemTrigger>()
			where Enumerable.Contains(tableItemIds, o.TableItemId)
			select o);
	}

	public async Task AddTableItemTriggersAsync(List<TableItemTrigger> triggers)
	{
		await DbContext.Set<TableItemTrigger>().AddRangeAsync(triggers);
		await DbContext.SaveChangesAsync();
	}

	public async Task DeleteTableItemTriggersAsync(long tableItemId)
	{
		List<TableItemTrigger> entities = await GetTableItemTriggersAsync(tableItemId);
		DbContext.Set<TableItemTrigger>().RemoveRange(entities);
		await DbContext.SaveChangesAsync();
	}

	public async Task DeleteTableItemTriggersAsync(long[] tableItemIds)
	{
		List<TableItemTrigger> entities = await EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<TableItemTrigger>()
			where Enumerable.Contains(tableItemIds, o.TableItemId)
			select o);
		DbContext.Set<TableItemTrigger>().RemoveRange(entities);
		await DbContext.SaveChangesAsync();
	}
}
