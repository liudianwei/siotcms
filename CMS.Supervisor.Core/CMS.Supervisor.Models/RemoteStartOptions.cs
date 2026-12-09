namespace CMS.Supervisor.Models;

public class RemoteStartOptions
{
	public bool IsInit { get; set; }

	public string? Sn { get; set; }

	public string? Adapter { get; set; }

	public string Server { get; set; } = "124.71.66.169";

	public string? VerifCode { get; set; }

	public bool UseEncry { get; set; }

	public bool UseCompress { get; set; }
}
