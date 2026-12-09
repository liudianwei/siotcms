using System.Text.Json.Serialization;

namespace CMS.Supervisor.Utils;

public class NeutralConfig
{
	[JsonPropertyName("startupImage")]
	public string? StartupImageFileName { get; set; }

	[JsonPropertyName("updateImage")]
	public string? UpdateImageFileName { get; set; }

	[JsonPropertyName("hideHandbook")]
	public bool HideHandbook { get; set; } = true;
}
