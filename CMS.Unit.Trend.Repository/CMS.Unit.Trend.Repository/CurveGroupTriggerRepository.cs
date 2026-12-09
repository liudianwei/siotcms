using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.Trend.Models;
using CMS.Unit.Trend.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Trend.Repository;

public class CurveGroupTriggerRepository<TDbContext> : BaseRepository<CurveGroupTrigger, TDbContext>, ICurveGroupTriggerRepository, IRepository<CurveGroupTrigger> where TDbContext : DbContext
{
	public CurveGroupTriggerRepository(TDbContext dbContext)
		: base(dbContext)
	{
	}

	public async Task<CurveGroupTrigger?> GetByCurveGroupIdAsyc(int curveGroupId)
	{
		return await AsQueryable().FirstOrDefaultAsync((CurveGroupTrigger e) => e.CurveGroupId == curveGroupId);
	}
}
