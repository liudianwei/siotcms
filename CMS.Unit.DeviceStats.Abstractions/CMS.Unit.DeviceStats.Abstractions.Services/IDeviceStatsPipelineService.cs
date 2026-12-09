using System.Threading.Tasks;

namespace CMS.Unit.DeviceStats.Abstractions.Services;

public interface IDeviceStatsPipelineService
{
	Task InitializeAsync();

	Task ClearAsync();
}
