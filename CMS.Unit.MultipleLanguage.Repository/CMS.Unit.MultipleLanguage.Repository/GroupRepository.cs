using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.MultipleLanguage.Repository;

public class GroupRepository<TDbContext> : RepositoryBase<Group>, IGroupRepository, IRepository<Group> where TDbContext : DbContext
{
	public GroupRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public override async Task<Group?> FindAsync(object primaryKey)
	{
		return await DbContext.Set<Group>().FindAsync(primaryKey);
	}

	public Task<List<Group>> FindChildrenAsync(long parentId)
	{
		return EntityFrameworkQueryableExtensions.ToListAsync(from o in DbContext.Set<Group>()
			where o.ParentId == parentId
			select o);
	}
}
