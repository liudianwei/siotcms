using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CMS.Unit.Alarm.DTO;
using CMS.Unit.Alarm.Models;
using Microsoft.AspNetCore.Http;

namespace CMS.Unit.Alarm.Abstractions;

public interface IAlarmPointService
{
	AlarmPoint? Find(string alarmPointId);

	Task<IEnumerable<AlarmPoint>> GetListAsync(List<Guid> alarmPointIds = null);

	Task<IEnumerable<AlarmPointDTO>> GetListAsync(Guid? alarmGroupID, Guid? alarmLevelID, Guid? alarmTypeID, string? keyword);

	Task<IEnumerable<AlarmPoint>> GetListAsync();

	Task<List<AlarmPointDTO>> AddAsync(List<AlarmPointDTO> dto);

	Task<List<AlarmPointDTO>> UpdateAsync(List<AlarmPointDTO> dto);

	Task<bool> DeleteAsync(List<Guid> id);

	Task<Stream> ExportAsync(Guid alarmGroupID, Guid? alarmLevelID, Guid? alarmTypeID, string? keyword);

	Task<Tuple<IEnumerable<Guid>, string>> ImportAsync(List<IFormFile> files, Guid alarmGroupID);

	Task<List<AlarmPointDTO>> CheckLinkRealtimeRecordAsync(List<Guid> ids);
}
