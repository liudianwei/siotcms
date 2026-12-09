using System.Text.Json.Serialization;

namespace CMS.Unit.View.Models;

public class ControlPermission
{
	[JsonPropertyName("id")]
	public string Key { get; set; }

	[JsonPropertyName("name")]
	public string Name { get; set; }
}
