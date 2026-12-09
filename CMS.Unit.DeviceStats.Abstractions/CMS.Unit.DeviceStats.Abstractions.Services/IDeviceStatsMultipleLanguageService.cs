using System.Threading.Tasks;

namespace CMS.Unit.DeviceStats.Abstractions.Services;

public interface IDeviceStatsMultipleLanguageService
{
	Task SyncOriginalsAsync();

	Task InitializeAsync();
}
