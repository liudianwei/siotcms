namespace CMS.Supervisor.Models;

public class StartupOptions
{
	public int ReadyRetryCount { get; set; }

	public int ReadyRestartCount { get; set; }

	public int Timeout { get; set; }

	public static StartupOptions Default { get; } = new StartupOptions
	{
		ReadyRetryCount = 15,
		ReadyRestartCount = 1,
		Timeout = 180
	};
}
