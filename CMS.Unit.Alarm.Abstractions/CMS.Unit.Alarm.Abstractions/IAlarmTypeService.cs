using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Alarm.DTO;

namespace CMS.Unit.Alarm.Abstractions;

public interface IAlarmTypeService
{
	Task<List<AlarmTypeDTO>> AddAsync(List<AlarmTypeDTO> dtos);

	Task<List<AlarmTypeDTO>> UpdateAsync(List<AlarmTypeDTO> dtos);

	Task DeleteAsync(List<Guid> ids);

	Task<IEnumerable<AlarmTypeDTO>> GetListAsync(Guid? gropuID, string? keyword);
}
