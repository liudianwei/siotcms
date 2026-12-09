using CMS.EventBus.Events;
using CMS.Unit.Alarm.Models;

namespace CMS.Unit.Alarm.Abstractions.Event;

public record VariableAlarmEvent : IntegrationEvent
{
	public string AlarmPointID { get; set; }

	public AlarmTriggerState TriggerState { get; set; }

	public AlarmStateCacheItem AlarmStateCache { get; set; }
}
