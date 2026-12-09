using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Alarm.DTO;

namespace CMS.Unit.Alarm.Abstractions;

public interface IAlarmRecordConfigService
{
	Task<List<AlarmRecordConfigDTO>> AddOrUpdateAsync(List<AlarmRecordConfigDTO> dtos);

	Task<IEnumerable<AlarmRecordConfigDTO>> GetListAsync(Guid? alarmGroupID, Guid? alarmLevelID, Guid? alarmTypeID, string? keyword);
}
