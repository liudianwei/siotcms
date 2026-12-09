using System.Threading.Tasks;
using CMS.Unit.Trend.Models;

namespace CMS.Unit.Trend.Abstractions;

public interface ISIOTListeningCurveGroupService
{
	int? CurveGroupId { get; }

	Task<bool> AddListenAsync(CurveGroup curveGroup);

	Task<bool> CancelListenAsync();
}
