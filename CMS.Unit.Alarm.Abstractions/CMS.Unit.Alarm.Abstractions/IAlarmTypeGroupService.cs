using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Alarm.DTO;

namespace CMS.Unit.Alarm.Abstractions;

public interface IAlarmTypeGroupService
{
	Task<List<AlarmTypeGroupDTO>> AddAsync(List<AlarmTypeGroupDTO> dtos);

	Task<List<AlarmTypeGroupDTO>> UpdateAsync(List<AlarmTypeGroupDTO> dtos);

	Task DeleteAsync(List<Guid> ids);

	Task<IEnumerable<AlarmTypeGroupDTO>> GetListAsync(string? keyword);

	Task<List<AlarmTypeGroupDTO>> DragAndMoveAsync(Guid alarmTypeGroup, int destinationHigherSort);
}
