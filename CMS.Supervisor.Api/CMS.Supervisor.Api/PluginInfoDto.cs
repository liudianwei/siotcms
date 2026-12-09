namespace CMS.Supervisor.Api;

public class PluginInfoDto
{
	public string Name { get; set; } = string.Empty;

	public string Id { get; set; } = string.Empty;

	public string? Description { get; set; }

	public string? Version { get; set; }

	public string? Category { get; set; }

	public bool Enable { get; set; }
}
