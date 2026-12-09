using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.Trend.Models;
using CMS.Unit.Trend.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Trend.Repository;

public class CurveBusinessLabelRepository<TDbContext> : BaseRepository<CurveBusinessLabel, TDbContext>, ICurveBusinessLabelRepository, IRepository<CurveBusinessLabel> where TDbContext : DbContext
{
	public CurveBusinessLabelRepository(TDbContext dbContext)
		: base(dbContext)
	{
	}

	public async Task<IEnumerable<CurveBusinessLabel>> GetByCurveGroupIdAsyc(int id)
	{
		return await Task.FromResult((from e in AsQueryable()
			where e.CurveGroupId == id
			orderby e.SortOrder
			select e).AsNoTracking().ToList());
	}

	public async Task<IEnumerable<CurveBusinessLabel>> GetByCurveGroupIdsAsync(IEnumerable<int> groupIds)
	{
		return await Task.FromResult((from e in AsQueryable()
			where groupIds.Contains(e.CurveGroupId)
			orderby e.SortOrder
			select e).AsNoTracking().ToList());
	}
}
