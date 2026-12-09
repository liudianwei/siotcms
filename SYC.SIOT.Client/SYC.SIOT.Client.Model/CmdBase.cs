using Newtonsoft.Json;

namespace SYC.SIOT.Client.Model;

public class CmdBase
{
	[JsonProperty("cmd")]
	public string Cmd { get; set; }
}
