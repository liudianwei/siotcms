using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Unit.Alarm.Models;

namespace CMS.Unit.Alarm.Abstractions.Repository;

public interface IAlarmRecordRepository : IQueueCacheable
{
	void Init();

	void AddHistoryRecord(List<AlarmStateCacheItem> data);

	void AddRealtimeRecord(List<AlarmStateCacheItem> data);

	void DeleteRealtimeRecord(List<AlarmStateCacheItem> alarmPointIDs);

	Task<List<IDictionary<string, object>>> GetRealtimeRecordsAsync(List<string> alarmPointIDs = null);
}
