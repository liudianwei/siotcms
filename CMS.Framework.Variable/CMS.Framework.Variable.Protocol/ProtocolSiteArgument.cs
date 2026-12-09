using System.Text.Json.Serialization;

namespace CMS.Framework.Variable.Protocol;

public class ProtocolSiteArgument
{
	[JsonPropertyName("maxCount")]
	public int MaxCount { get; set; }

	[JsonPropertyName("rule")]
	public string Rule { get; set; } = string.Empty;

	[JsonPropertyName("ruleErrorMessage")]
	public string RuleErrorMsg { get; set; } = string.Empty;
}
