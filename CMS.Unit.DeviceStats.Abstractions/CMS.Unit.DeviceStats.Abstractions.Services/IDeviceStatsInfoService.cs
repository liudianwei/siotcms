using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CMS.Unit.DeviceStats.Models.Dtos;

namespace CMS.Unit.DeviceStats.Abstractions.Services;

public interface IDeviceStatsInfoService
{
	Task<IEnumerable<DeviceStatsInfoDto>> GetAllAsync();

	Task<IEnumerable<DeviceStatsInfoDto>> SaveAllAsync(IEnumerable<DeviceStatsInfoDto> dtos);

	Task DeleteAsync(Guid id);

	Task<Stream> ExportAsync();

	Task<IEnumerable<DeviceStatsInfoDto>> ImportAsync(Stream stream);
}
