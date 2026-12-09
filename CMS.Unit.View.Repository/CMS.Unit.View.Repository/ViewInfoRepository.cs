using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.View.Models.Entities;
using CMS.Unit.View.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.View.Repository;

public class ViewInfoRepository<TDbContext> : TimeRepositoryBase<ViewInfo>, IViewInfoRepository, ITimeRepository<ViewInfo>, IRepository<ViewInfo> where TDbContext : DbContext
{
	public ViewInfoRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
