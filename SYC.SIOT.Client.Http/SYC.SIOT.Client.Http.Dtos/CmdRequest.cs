using Newtonsoft.Json;

namespace SYC.SIOT.Client.Http.Dtos;

public class CmdRequest
{
	[JsonProperty("cmd")]
	public string Cmd { get; set; }

	public CmdRequest(string cmd)
	{
		Cmd = cmd;
	}
}
