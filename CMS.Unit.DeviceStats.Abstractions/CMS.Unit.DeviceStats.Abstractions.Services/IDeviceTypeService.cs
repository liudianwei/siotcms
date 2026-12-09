using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.DeviceStats.Models.Dtos;

namespace CMS.Unit.DeviceStats.Abstractions.Services;

public interface IDeviceTypeService
{
	Task<IEnumerable<DeviceTypeDto>> GetAllAsync();

	Task<IEnumerable<DeviceTypeDto>> SaveAllAsync(IEnumerable<DeviceTypeDto> dtos);

	Task<DeviceTypeDto> CreateAsync(string name);

	Task<DeviceTypeDto> UpdateAsync(DeviceTypeDto dto);

	Task DeleteAsync(Guid id);
}
