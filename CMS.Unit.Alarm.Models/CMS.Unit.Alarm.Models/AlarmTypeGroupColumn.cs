using System.Collections.Generic;

namespace CMS.Unit.Alarm.Models;

public class AlarmTypeGroupColumn
{
	public string AlarmTypeGroupName { get; set; }

	public List<string> AlarmTypeNames { get; set; } = new List<string>();
}
