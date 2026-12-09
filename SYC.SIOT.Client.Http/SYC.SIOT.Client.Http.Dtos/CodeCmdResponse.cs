using Newtonsoft.Json;

namespace SYC.SIOT.Client.Http.Dtos;

public class CodeCmdResponse<TCode>
{
	[JsonProperty("code")]
	public TCode Code { get; set; }

	[JsonProperty("cmd")]
	public string Cmd { get; set; }
}
