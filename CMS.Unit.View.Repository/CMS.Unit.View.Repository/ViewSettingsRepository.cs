using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.View.Models.Entities;
using CMS.Unit.View.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.View.Repository;

public class ViewSettingsRepository<TDbContext> : TimeRepositoryBase<ViewSettings>, IViewSettingsRepository, ITimeRepository<ViewSettings>, IRepository<ViewSettings> where TDbContext : DbContext
{
	public ViewSettingsRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
