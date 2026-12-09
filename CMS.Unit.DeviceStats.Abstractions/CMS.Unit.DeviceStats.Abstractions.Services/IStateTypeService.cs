using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.DeviceStats.Models.Dtos;

namespace CMS.Unit.DeviceStats.Abstractions.Services;

public interface IStateTypeService
{
	Task<IEnumerable<StateTypeDto>> GetAllAsync();

	Task<IEnumerable<StateTypeDto>> SaveAllAsync(IEnumerable<StateTypeDto> dtos);

	Task<StateTypeDto> CreateAsync(string name);

	Task<StateTypeDto> UpdateAsync(StateTypeDto dto);

	Task DeleteAsync(Guid id);
}
