using System.Text.Json.Serialization;

namespace CMS.Framework.Variable.Protocol;

public class ProtocolSuppilerModel
{
	[JsonPropertyName("key")]
	public string Key { get; set; } = string.Empty;

	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;
}
