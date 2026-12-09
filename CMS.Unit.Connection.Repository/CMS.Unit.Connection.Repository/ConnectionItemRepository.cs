using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Connection.Models;
using CMS.Unit.Connection.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Connection.Repository;

public class ConnectionItemRepository<TDbContext> : RepositoryBase<ConnectionItem>, IConnectionItemRepository, IRepository<ConnectionItem> where TDbContext : DbContext
{
	public ConnectionItemRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public override async Task<ConnectionItem?> FindAsync(object primaryKey)
	{
		return await DbContext.Set<ConnectionItem>().FindAsync(primaryKey);
	}

	public Task<bool> AnyAsync(Expression<Func<ConnectionItem, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
	{
		return DbContext.Set<ConnectionItem>().AnyAsync(predicate, cancellationToken);
	}
}
