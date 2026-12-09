using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SYC.SIOT.Client.Model;

public class SiotTagDeviceConnectConfig
{
	[JsonProperty("proName")]
	public string ProtocolName { get; set; }

	[JsonProperty("protocalType")]
	public string ProtocolType { get; set; }

	[JsonProperty("pModel")]
	public string Model { get; set; }

	[JsonProperty("pSupplier")]
	public string Supplier { get; set; }

	[JsonProperty("params")]
	public JObject Params { get; set; }
}
