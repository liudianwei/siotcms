using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Unit.Alarm.Models;

namespace CMS.Unit.Alarm.Abstractions.Services;

public interface IAlarmDataOperator : IQueueCacheable
{
	Task InitAsync();

	Task ReloadAlarmRecordConfigCacheAsync();

	bool SetAlarmTriggerState(string alarmPointID, AlarmTriggerState after, out AlarmStateCacheItem stateCacheItem, bool isForceIgnoreToHistoryTable = false, IDataPipelineParts alarmUnit = null, Dictionary<string, object> linkVariableValueMap = null, DateTime? triggerTime = null);

	AlarmTriggerState GetAlarmTriggerState(string alarmPointID);
}
