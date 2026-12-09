using Newtonsoft.Json;

namespace SYC.SIOT.Client.Http.Dtos;

public class PingResponse : CmdResponse
{
	[JsonProperty("time")]
	public string Time { get; set; }
}
