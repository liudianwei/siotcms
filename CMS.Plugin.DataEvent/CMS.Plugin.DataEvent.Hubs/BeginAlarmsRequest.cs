using CMS.Unit.Alarm.Models;

namespace CMS.Plugin.DataEvent.Hubs;

public class BeginAlarmsRequest
{
	public AlarmTriggerState State { get; set; }

	public bool All { get; set; }

	public string[] AlarmPointIDs { get; set; }

	public bool Immediate { get; set; }
}
