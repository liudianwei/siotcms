using System.Threading.Tasks;
using CMS.Unit.DeviceStats.Models.Dtos;

namespace CMS.Unit.DeviceStats.Abstractions.Services;

public interface IDeviceStatsSettingService
{
	Task<DeviceStatsSettingDto> GetSettingAsync();

	Task<DeviceStatsSettingDto> SaveSettingAsync(DeviceStatsSettingDto dto);
}
