using System.Text.Json.Serialization;

namespace CMS.Unit.MultipleLanguage.Engine;

public class TranslatePair
{
	[JsonPropertyName("src")]
	public string Src { get; set; }

	[JsonPropertyName("dst")]
	public string Dst { get; set; }
}
