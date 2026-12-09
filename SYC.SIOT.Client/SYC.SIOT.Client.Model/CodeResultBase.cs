using Newtonsoft.Json;

namespace SYC.SIOT.Client.Model;

public class CodeResultBase
{
	[JsonProperty("code")]
	public SiotCodeResult Code { get; set; }

	[JsonProperty("traceId")]
	public string TraceId { get; set; }
}
