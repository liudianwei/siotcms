using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.View.Models.Entities;
using CMS.Unit.View.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.View.Repository;

public class ViewResourceRepository<TDbContext> : TimeRepositoryBase<ViewResource>, IViewResourceRepository, ITimeRepository<ViewResource>, IRepository<ViewResource> where TDbContext : DbContext
{
	public ViewResourceRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public int SaveChanged()
	{
		return DbContext.SaveChanges();
	}
}
