using CMS.Framework.Repository;
using CMS.Unit.Trend.Models;
using CMS.Unit.Trend.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Trend.Repository;

public class CurveRepository<TDbContext> : BaseRepository<Curve, TDbContext>, ICurveRepository, IRepository<Curve> where TDbContext : DbContext
{
	public CurveRepository(TDbContext dbContext)
		: base(dbContext)
	{
	}
}
