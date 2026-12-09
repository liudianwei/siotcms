using Newtonsoft.Json;

namespace SYC.SIOT.Client.Model;

public class SiotTagDiagnosisInfo
{
	[JsonProperty("errorType")]
	public int ErrorType { get; set; }

	[JsonProperty("level")]
	public int Level { get; set; }

	[JsonProperty("desc")]
	public string Desc { get; set; }

	[JsonProperty("attribute")]
	public string Attribute { get; set; }
}
