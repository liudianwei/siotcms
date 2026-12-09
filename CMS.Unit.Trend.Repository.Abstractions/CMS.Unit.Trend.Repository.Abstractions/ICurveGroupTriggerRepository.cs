using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.Trend.Models;

namespace CMS.Unit.Trend.Repository.Abstractions;

public interface ICurveGroupTriggerRepository : IRepository<CurveGroupTrigger>
{
	Task<CurveGroupTrigger?> GetByCurveGroupIdAsyc(int curveGroupId);
}
