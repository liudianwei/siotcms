using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.Trend.Models;

namespace CMS.Unit.Trend.Repository.Abstractions;

public interface ICurveBusinessLabelRepository : IRepository<CurveBusinessLabel>
{
	Task<IEnumerable<CurveBusinessLabel>> GetByCurveGroupIdAsyc(int id);

	Task<IEnumerable<CurveBusinessLabel>> GetByCurveGroupIdsAsync(IEnumerable<int> groupIds);
}
