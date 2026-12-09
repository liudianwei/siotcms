namespace CMS.Supervisor.ProcessRunners;

public class ServerReadyResult
{
	public bool Status { get; set; }

	public bool? ServiceResult { get; set; }

	public string? ServiceResultMessage { get; set; }
}
