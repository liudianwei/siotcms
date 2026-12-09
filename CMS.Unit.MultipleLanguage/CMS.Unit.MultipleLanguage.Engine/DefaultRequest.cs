using System.Text.Json.Serialization;

namespace CMS.Unit.MultipleLanguage.Engine;

public class DefaultRequest
{
	[JsonPropertyName("originalText")]
	public string OriginalText { get; set; }

	[JsonPropertyName("toLanguage")]
	public string ToLanguage { get; set; }

	[JsonPropertyName("sn")]
	public string Sn { get; set; }
}
