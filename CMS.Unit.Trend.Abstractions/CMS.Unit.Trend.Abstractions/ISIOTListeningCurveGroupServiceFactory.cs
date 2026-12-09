using System.Threading.Tasks;
using CMS.Unit.Trend.Models;

namespace CMS.Unit.Trend.Abstractions;

public interface ISIOTListeningCurveGroupServiceFactory
{
	Task StartAsync(CurveGroup curveGroup);

	Task StopAsync(int? curveGroupId);
}
