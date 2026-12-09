using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CMS.Unit.RuntimeValue;

public class SiotReceivedBody
{
	[JsonPropertyName("tagDatas")]
	public Dictionary<string, SiotTagValue> TagDatas { get; set; }

	[JsonPropertyName("timestamp")]
	public string TimestampUTC { get; set; }
}
