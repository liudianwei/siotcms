using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Trend.Models;

namespace CMS.Unit.Trend.Abstractions;

public interface ICurveBusinessLabelTableService
{
	Task<bool> StopDataPipelinesAsync(int? curveGroupId = null);

	Task StartDataPipelinesAsync();

	Task SyncDataPipelinesAsync(int curveGroupId, bool keepStatus = false, IEnumerable<CurveBusinessLabel>? oldConfig = null);
}
