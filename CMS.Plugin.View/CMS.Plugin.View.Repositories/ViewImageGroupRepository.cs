using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Plugin.View.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Plugin.View.Repositories;

public class ViewImageGroupRepository<TDbContext> : TimeRepositoryBase<ViewImageGroup>, IViewImageGroupRepository, ITimeRepository<ViewImageGroup>, IRepository<ViewImageGroup> where TDbContext : DbContext
{
	public ViewImageGroupRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
