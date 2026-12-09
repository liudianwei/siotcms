using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.HistoricArchive.Models;
using CMS.Unit.HistoricArchive.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.HistoricArchive.Repository;

public class VarArchiveMappingRepository<TDbContext> : RepositoryBase<VarArchiveMapping>, IVarArchiveMappingRepository, IRepository<VarArchiveMapping> where TDbContext : DbContext
{
	public VarArchiveMappingRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public override async Task<VarArchiveMapping?> FindAsync(object primaryKey)
	{
		return await DbContext.Set<VarArchiveMapping>().FindAsync(primaryKey);
	}

	public async Task<IEnumerable<VarArchiveMapping>> GetVarArchiveMappingsAsync(long[] varIds)
	{
		if (!varIds.Any())
		{
			return Enumerable.Empty<VarArchiveMapping>();
		}
		return await EntityFrameworkQueryableExtensions.ToArrayAsync(from o in DbContext.Set<VarArchiveMapping>()
			where Enumerable.Contains(varIds, o.VarId)
			select o);
	}
}
