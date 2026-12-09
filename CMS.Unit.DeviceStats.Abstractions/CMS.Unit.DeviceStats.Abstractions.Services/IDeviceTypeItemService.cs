using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.DeviceStats.Models.Dtos;

namespace CMS.Unit.DeviceStats.Abstractions.Services;

public interface IDeviceTypeItemService
{
	Task<IEnumerable<DeviceTypeItemDto>> GetAllAsync();

	Task<IEnumerable<DeviceTypeItemDto>> GetListByTypeAsync(Guid typeId);

	Task<IEnumerable<DeviceTypeItemDto>> SaveAllAsync(IEnumerable<DeviceTypeItemDto> dtos);

	Task DeleteAsync(Guid id);
}
