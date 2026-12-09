using Newtonsoft.Json;

namespace SYC.SIOT.Client.Model;

public class SiotTagValue
{
	[JsonProperty("data")]
	public string Data { get; set; }

	[JsonProperty("quality")]
	public SiotTagDataQuality Quality { get; set; }
}
