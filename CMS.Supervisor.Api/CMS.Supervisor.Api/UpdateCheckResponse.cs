namespace CMS.Supervisor.Api;

public class UpdateCheckResponse
{
	public bool Updateable { get; set; }

	public string Content { get; set; } = string.Empty;
}
