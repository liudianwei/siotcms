using System.Text.Json.Serialization;

namespace CMS.Unit.RuntimeValue;

public class SiotReceivedEntity
{
	[JsonPropertyName("body")]
	public SiotReceivedBody Body { get; set; }
}
