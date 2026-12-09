using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.Connection.Models;

namespace CMS.Unit.Connection.Repository.Abstractions;

public interface ICloudVariableItemRepository : IRepository<CloudVariableItem>
{
	Task<bool> AnyAsync(Expression<Func<CloudVariableItem, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken));

	Task<List<CloudVariableItem>> GetItemsByNamesAsync(string[] names);

	Task<List<CloudVariableItem>> GetItemsAsync(Guid?[] itemIds);

	Task<List<CloudVariableItem>> GetItemsByConnectionItemIdsAsync(long[] connectionItemIds);
}
