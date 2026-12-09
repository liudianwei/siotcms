using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.MultipleLanguage.Repository;

public class LanguageListRepository<TDbContext> : RepositoryBase<LanguageList>, ILanguageListRepository, IRepository<LanguageList> where TDbContext : DbContext
{
	public LanguageListRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public override async Task<LanguageList?> FindAsync(object primaryKey)
	{
		return await DbContext.Set<LanguageList>().FindAsync(primaryKey);
	}

	public Task<LanguageList?> GetLanguageListAsync(string LanguageType)
	{
		return (from x in DbContext.Set<LanguageList>()
			where x.LanguageType == LanguageType
			select x).FirstOrDefaultAsync();
	}

	public Task<LanguageList?> GetLanguageListAsync(string LanguageType, bool Enable)
	{
		return (from x in DbContext.Set<LanguageList>()
			where x.LanguageType == LanguageType && x.Enable == Enable
			select x).FirstOrDefaultAsync();
	}
}
