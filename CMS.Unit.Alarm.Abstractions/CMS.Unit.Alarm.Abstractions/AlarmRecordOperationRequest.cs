using System;
using CMS.Unit.Alarm.Models;

namespace CMS.Unit.Alarm.Abstractions;

public class AlarmRecordOperationRequest
{
	public DateTime Time { get; } = DateTime.Now;

	public AlarmRecordOperationType Type { get; set; }

	public AlarmStateCacheItem Data { get; set; }
}
