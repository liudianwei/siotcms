using Newtonsoft.Json;

namespace SYC.SIOT.Client.Model;

public class SiotTagDeviceConnectResult : CodeResultBase
{
	[JsonProperty("deviceId")]
	public string DeviceId { get; set; }
}
