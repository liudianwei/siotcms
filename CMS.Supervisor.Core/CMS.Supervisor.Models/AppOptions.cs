namespace CMS.Supervisor.Models;

public class AppOptions
{
	public RunMode Mode { get; set; }

	public string? ProductName { get; set; }

	public StartupOptions Startup { get; set; } = StartupOptions.Default;

	public BatteryOptions Battery { get; set; } = BatteryOptions.Default;
}
