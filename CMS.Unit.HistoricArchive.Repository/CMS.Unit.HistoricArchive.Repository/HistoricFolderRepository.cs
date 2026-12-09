using System;
using System.Linq.Expressions;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.HistoricArchive.Models;
using CMS.Unit.HistoricArchive.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.HistoricArchive.Repository;

public class HistoricFolderRepository<TDbContext> : RepositoryBase<HistoricFolder>, IHistoricFolderRepository, IRepository<HistoricFolder> where TDbContext : DbContext
{
	public HistoricFolderRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public override async Task<HistoricFolder?> FindAsync(object primaryKey)
	{
		return await DbContext.Set<HistoricFolder>().FindAsync(primaryKey);
	}

	public Task<bool> AnyAsync(Expression<Func<HistoricFolder, bool>> predicate)
	{
		return DbContext.Set<HistoricFolder>().AnyAsync(predicate);
	}
}
