using System;
using System.Timers;

namespace CMS.Unit.Alarm;

public class AlarmPointInfo
{
	public Guid Id { get; set; }

	public string Expression { get; set; }

	public string[] Variables { get; set; }

	public int Delay { get; set; }

	public Timer? DelayTimer { get; set; }

	public object SyncRoot { get; } = new object();
}
