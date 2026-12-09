using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.Connection.Models;

namespace CMS.Unit.Connection.Repository.Abstractions;

public interface ITableItemRepository : IRepository<TableItem>
{
	Task<bool> AnyAsync(Expression<Func<TableItem, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken));

	Task<List<TableItem>> GetTableItemsAsync(long[] tableItemIds);

	Task<List<TableItem>> GetTableItemsByConnectionItemIdsAsync(long[] connectionItemIds);

	Task<List<TableItemTrigger>> GetTableItemTriggersAsync(long tableItemId);

	Task<List<TableItemTrigger>> GetTableItemTriggersAsync(long[] tableItemIds);

	Task AddTableItemTriggersAsync(List<TableItemTrigger> triggers);

	Task DeleteTableItemTriggersAsync(long tableItemId);

	Task DeleteTableItemTriggersAsync(long[] tableItemIds);
}
