using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.MultipleLanguage.Repository;

public class TranslationRepository<TDbContext> : RepositoryBase<Translation>, ITranslationRepository, IRepository<Translation> where TDbContext : DbContext
{
	public TranslationRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public Task<List<Translation>> GetTranslationsAsync(long[]? ids = null)
	{
		if (ids != null && ids.Any())
		{
			return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<Translation>()
				where Enumerable.Contains(ids, o.Id)
				select o);
		}
		return EntityFrameworkQueryableExtensions.ToListAsync(DbContext.Set<Translation>());
	}

	public Task<List<Translation>> GetTranslationsAsync(long[]? originalIds, long? languageListId = null)
	{
		if ((originalIds == null || !originalIds.Any()) && !languageListId.HasValue)
		{
			return GetTranslationsAsync();
		}
		if (originalIds != null && originalIds.Any() && languageListId.HasValue)
		{
			return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<Translation>()
				where Enumerable.Contains(originalIds, o.OriginalId) && (long?)o.LanguageListId == languageListId
				select o);
		}
		if (originalIds != null && originalIds.Any())
		{
			return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<Translation>()
				where Enumerable.Contains(originalIds, o.OriginalId)
				select o);
		}
		if (languageListId.HasValue)
		{
			return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<Translation>()
				where (long?)o.LanguageListId == languageListId
				select o);
		}
		return Task.FromResult(new List<Translation>());
	}
}
