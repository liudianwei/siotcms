using CMS.Framework.Repository;
using CMS.Unit.Trend.Models;
using CMS.Unit.Trend.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Trend.Repository;

public class CurveAnalysisRepository<TDbContext> : BaseRepository<CurveAnalysis, TDbContext>, ICurveAnalysisRepository, IRepository<CurveAnalysis> where TDbContext : DbContext
{
	public CurveAnalysisRepository(TDbContext dbContext)
		: base(dbContext)
	{
	}
}
