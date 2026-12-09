namespace CMS.Supervisor.Services;

public class LogExportOptions
{
	public bool SoftwareLog { get; set; }

	public bool CommunicationLog { get; set; }

	public bool OsLog { get; set; }

	public bool DatabaseLog { get; set; }
}
