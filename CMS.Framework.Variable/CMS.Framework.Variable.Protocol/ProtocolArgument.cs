using System;
using System.Text.Json.Serialization;

namespace CMS.Framework.Variable.Protocol;

public class ProtocolArgument
{
	[JsonPropertyName("key")]
	public string Key { get; set; } = string.Empty;

	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;

	[JsonPropertyName("type")]
	public string Type { get; set; } = string.Empty;

	[JsonPropertyName("unit")]
	public string Unit { get; set; } = string.Empty;

	[JsonPropertyName("toolTip")]
	public string? ToolTip { get; set; }

	[JsonPropertyName("valueRule")]
	public ProtocolArgumentValueRule? ValueRule { get; set; }

	[JsonPropertyName("selectValues")]
	public string[] SelectValues { get; set; } = Array.Empty<string>();

	[JsonPropertyName("selectValue")]
	public string? SelectValue { get; set; }
}
