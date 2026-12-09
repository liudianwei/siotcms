using Newtonsoft.Json;

namespace SYC.SIOT.Client.Http.Dtos;

public class InfoResponse : CmdResponse
{
	[JsonProperty("gateway-sn")]
	public string GetewaySN { get; set; }

	[JsonProperty("gateway-ip")]
	public string GatewayIP { get; set; }

	[JsonProperty("software-ver")]
	public string SoftwareVersion { get; set; }

	[JsonProperty("auth-permanent")]
	public int AuthPermanent { get; set; }

	[JsonProperty("auth-time")]
	public string AuthTime { get; set; }

	[JsonProperty("auth-value")]
	public ulong AuthValue { get; set; }
}
