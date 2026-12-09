using CMS.Unit.Alarm.Models;

namespace CMS.Plugin.DataEvent.Hubs;

public class BeginAlarmRequest
{
	public AlarmTriggerState State { get; set; } = AlarmTriggerState.Active;

	public string AlarmPointID { get; set; }

	public bool Immediate { get; set; }
}
