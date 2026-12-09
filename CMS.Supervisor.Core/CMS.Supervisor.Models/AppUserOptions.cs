namespace CMS.Supervisor.Models;

public class AppUserOptions
{
	public string? Language { get; set; }

	public bool RemoteAutoStart { get; set; }

	public bool StartInTray { get; set; }

	public bool AutoExit { get; set; }
}
