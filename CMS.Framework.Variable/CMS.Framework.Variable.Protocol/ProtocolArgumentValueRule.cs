using System.Text.Json;
using System.Text.Json.Serialization;

namespace CMS.Framework.Variable.Protocol;

public class ProtocolArgumentValueRule
{
	[JsonPropertyName("defaultValue")]
	public string Default { get; set; } = string.Empty;

	[JsonPropertyName("rule")]
	public string RegexRule { get; set; } = string.Empty;

	[JsonPropertyName("format")]
	public JsonDocument? Format { get; set; }

	[JsonPropertyName("minValue")]
	public int? MinValue { get; set; }

	[JsonPropertyName("maxValue")]
	public int? MaxValue { get; set; }
}
