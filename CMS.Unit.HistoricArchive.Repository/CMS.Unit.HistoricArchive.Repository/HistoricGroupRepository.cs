using System;
using System.Linq.Expressions;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.HistoricArchive.Models;
using CMS.Unit.HistoricArchive.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.HistoricArchive.Repository;

public class HistoricGroupRepository<TDbContext> : RepositoryBase<HistoricGroup>, IHistoricGroupRepository, IRepository<HistoricGroup> where TDbContext : DbContext
{
	public HistoricGroupRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public override async Task<HistoricGroup?> FindAsync(object primaryKey)
	{
		return await DbContext.Set<HistoricGroup>().FindAsync(primaryKey);
	}

	public Task<bool> AnyAsync(Expression<Func<HistoricGroup, bool>> predicate)
	{
		return DbContext.Set<HistoricGroup>().AnyAsync(predicate);
	}
}
