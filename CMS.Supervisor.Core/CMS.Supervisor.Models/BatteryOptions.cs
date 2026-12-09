namespace CMS.Supervisor.Models;

public class BatteryOptions
{
	public bool Enable { get; set; }

	public int Limit { get; set; }

	public bool Shutdown { get; set; }

	public static BatteryOptions Default { get; } = new BatteryOptions
	{
		Enable = false,
		Limit = 50,
		Shutdown = false
	};
}
