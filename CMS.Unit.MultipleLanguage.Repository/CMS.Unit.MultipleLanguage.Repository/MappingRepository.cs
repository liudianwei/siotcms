using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Models.Enums;
using CMS.Unit.MultipleLanguage.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.MultipleLanguage.Repository;

public class MappingRepository<TDbContext> : RepositoryBase<Mapping>, IMappingRepository, IRepository<Mapping> where TDbContext : DbContext
{
	public MappingRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public async Task<List<Mapping>> GetMappingsAsync()
	{
		return DbContext.Set<Mapping>().ToList();
	}

	public Task<List<Mapping>> GetMappingsAsync(MappingType mappingType)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<Mapping>()
			where (int)o.MappingType == (int)mappingType
			select o);
	}

	public Task<List<Mapping>> GetMappingsAsync(MappingType mappingType, string attachmentId)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<Mapping>()
			where (int)o.MappingType == (int)mappingType && o.AttachmentId == attachmentId
			select o);
	}

	public Task<List<Mapping>> GetMappingsByOriginalIdsAsync(long[] originalIds, MappingType? mappingType)
	{
		if (mappingType.HasValue)
		{
			return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<Mapping>()
				where (int?)o.MappingType == (int?)mappingType && Enumerable.Contains(originalIds, o.OriginalId)
				select o);
		}
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<Mapping>()
			where Enumerable.Contains(originalIds, o.OriginalId)
			select o);
	}
}
