using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.MultipleLanguage.Repository;

public class PageRepository<TDbContext> : RepositoryBase<Page>, IPageRepository, IRepository<Page> where TDbContext : DbContext
{
	public PageRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public override async Task<Page?> FindAsync(object primaryKey)
	{
		return await DbContext.Set<Page>().FindAsync(primaryKey);
	}

	public Task<List<Page>> GetPagesByGroupId(long groupId)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<Page>()
			where o.GroupId == groupId
			select o);
	}
}
