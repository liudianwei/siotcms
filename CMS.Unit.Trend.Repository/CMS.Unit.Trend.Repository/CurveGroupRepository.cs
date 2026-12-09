using CMS.Framework.Repository;
using CMS.Unit.Trend.Models;
using CMS.Unit.Trend.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Trend.Repository;

public class CurveGroupRepository<TDbContext> : BaseRepository<CurveGroup, TDbContext>, ICurveGroupRepository, IRepository<CurveGroup> where TDbContext : DbContext
{
	public CurveGroupRepository(TDbContext dbContext)
		: base(dbContext)
	{
	}
}
