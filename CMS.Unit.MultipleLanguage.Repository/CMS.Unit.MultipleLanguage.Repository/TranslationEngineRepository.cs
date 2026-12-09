using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Models.Enums;
using CMS.Unit.MultipleLanguage.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.MultipleLanguage.Repository;

public class TranslationEngineRepository<TDbContext> : RepositoryBase<TranslationEngine>, ITranslationEngineRepository, IRepository<TranslationEngine> where TDbContext : DbContext
{
	public TranslationEngineRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public async Task<TranslationEngine?> GetByTypeAsync(TranslationEngineType type)
	{
		return await DbContext.Set<TranslationEngine>().FirstOrDefaultAsync((TranslationEngine o) => (int)o.Type == (int)type);
	}
}
