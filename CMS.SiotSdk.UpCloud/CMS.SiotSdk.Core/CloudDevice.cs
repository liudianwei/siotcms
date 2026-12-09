using System.Collections.Generic;
using Newtonsoft.Json;

namespace CMS.SiotSdk.Core;

public class CloudDevice
{
	[JsonProperty("serverAddr")]
	public string ServerAddr { get; set; }

	[JsonProperty("serverPort")]
	public int ServerPort { get; set; }

	[JsonProperty("deviceId")]
	public string DeviceId { get; set; }

	[JsonProperty("clientId")]
	public string ClientId { get; set; }

	[JsonProperty("oriSecKey")]
	public string OriSecKey { get; set; }

	[JsonProperty("pushType")]
	public int PushType { get; set; }

	[JsonProperty("timerPeriod")]
	public int TimerPeriod { get; set; }

	[JsonProperty("changePeriod")]
	public int ChangePeriod { get; set; }

	[JsonProperty("apiType")]
	public int ApiType { get; set; }

	[JsonIgnore]
	public List<CloudVariables> CloudVariables { get; set; }
}
