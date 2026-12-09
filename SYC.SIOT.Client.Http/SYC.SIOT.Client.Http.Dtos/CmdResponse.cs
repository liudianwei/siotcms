using Newtonsoft.Json;

namespace SYC.SIOT.Client.Http.Dtos;

public class CmdResponse
{
	[JsonProperty("cmd")]
	public string Cmd { get; set; }
}
