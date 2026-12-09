using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.MultipleLanguage.Repository;

public class OriginalRepository<TDbContext> : RepositoryBase<Original>, IOriginalRepository, IRepository<Original> where TDbContext : DbContext
{
	public OriginalRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public Task<List<Original>> GetOriginalsAsync(long[]? ids = null)
	{
		if (ids != null)
		{
			return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<Original>()
				where Enumerable.Contains(ids, o.Id)
				select o);
		}
		return EntityFrameworkQueryableExtensions.ToListAsync(DbContext.Set<Original>());
	}

	public Task<List<Original>> GetOriginalsAsync(string[] texts)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<Original>()
			where Enumerable.Contains(texts, o.Text)
			select o);
	}
}
