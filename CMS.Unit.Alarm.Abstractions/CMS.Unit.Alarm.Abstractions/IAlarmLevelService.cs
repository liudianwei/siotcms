using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Alarm.DTO;

namespace CMS.Unit.Alarm.Abstractions;

public interface IAlarmLevelService
{
	Task<List<AlarmLevelDTO>> AddAsync(List<AlarmLevelDTO> dtos);

	Task<List<AlarmLevelDTO>> UpdateAsync(List<AlarmLevelDTO> dtos);

	Task DeleteAsync(List<Guid> ids);

	Task<IEnumerable<AlarmLevelDTO>> GetListAsync(string? keyword);
}
