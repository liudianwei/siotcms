using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Plugin.View.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Plugin.View.Repositories;

public class ViewImageRepository<TDbContext> : TimeRepositoryBase<ViewImage>, IViewImageRepository, ITimeRepository<ViewImage>, IRepository<ViewImage> where TDbContext : DbContext
{
	public ViewImageRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
