using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CMS.Unit.MultipleLanguage.Engine;

public class BaiduResponse
{
	[JsonPropertyName("from")]
	public string From { get; set; }

	[JsonPropertyName("to")]
	public string To { get; set; }

	[JsonPropertyName("trans_result")]
	public List<TranslatePair> TransResult { get; set; }
}
