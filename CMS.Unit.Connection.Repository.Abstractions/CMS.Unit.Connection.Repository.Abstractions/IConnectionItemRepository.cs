using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.Connection.Models;

namespace CMS.Unit.Connection.Repository.Abstractions;

public interface IConnectionItemRepository : IRepository<ConnectionItem>
{
	Task<bool> AnyAsync(Expression<Func<ConnectionItem, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken));
}
