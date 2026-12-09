using System.Text.Json.Serialization;
using SYC.SIOT.Client.Model;

namespace CMS.Unit.RuntimeValue;

public class SiotTagValue
{
	[JsonPropertyName("data")]
	public string Data { get; set; }

	[JsonPropertyName("quality")]
	public SiotTagDataQuality Quality { get; set; }
}
