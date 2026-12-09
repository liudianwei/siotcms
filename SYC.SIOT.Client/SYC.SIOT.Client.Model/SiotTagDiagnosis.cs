using Newtonsoft.Json;

namespace SYC.SIOT.Client.Model;

public class SiotTagDiagnosis
{
	[JsonProperty("devices")]
	public string[] Devices { get; set; }
}
