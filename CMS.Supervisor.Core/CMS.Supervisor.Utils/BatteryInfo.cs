namespace CMS.Supervisor.Utils;

public class BatteryInfo
{
	public string Name { get; set; } = string.Empty;

	public int Chemistry { get; set; }

	public int BatteryStatus { get; set; }

	public int EstimatedChargeRemaining { get; set; }

	public string EstimatedRunTime { get; set; } = string.Empty;

	public string Status { get; set; } = string.Empty;
}
