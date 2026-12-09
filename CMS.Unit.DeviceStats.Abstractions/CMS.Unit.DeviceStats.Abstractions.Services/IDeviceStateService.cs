using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.DeviceStats.Models.Dtos;

namespace CMS.Unit.DeviceStats.Abstractions.Services;

public interface IDeviceStateService
{
	Task<IEnumerable<DeviceStateDto>> GetAllAsync();

	Task<IEnumerable<DeviceStateDto>> SaveAllAsync(IEnumerable<DeviceStateDto> dtos);

	Task DeleteAsync(Guid id);
}
