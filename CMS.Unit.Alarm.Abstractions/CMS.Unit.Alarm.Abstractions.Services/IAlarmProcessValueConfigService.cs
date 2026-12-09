using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Alarm.DTO;

namespace CMS.Unit.Alarm.Abstractions.Services;

public interface IAlarmProcessValueConfigService
{
	Task<IEnumerable<AlarmProcessValueConfigDTO>> GetAllAsync();

	Task<IEnumerable<AlarmProcessValueConfigDTO>> SaveAllAsync(IEnumerable<AlarmProcessValueConfigDTO> dtos);

	Task DeleteManyAsync(IEnumerable<Guid> ids);
}
