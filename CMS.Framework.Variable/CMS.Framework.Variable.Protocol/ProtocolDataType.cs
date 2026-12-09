using System;
using System.Text.Json.Serialization;

namespace CMS.Framework.Variable.Protocol;

public class ProtocolDataType
{
	[JsonPropertyName("dependon")]
	public string DependOn { get; set; } = string.Empty;

	[JsonPropertyName("type")]
	public string[] Type { get; set; } = Array.Empty<string>();
}
