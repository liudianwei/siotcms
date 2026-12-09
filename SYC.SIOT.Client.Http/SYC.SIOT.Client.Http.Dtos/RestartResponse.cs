using Newtonsoft.Json;
using SYC.SIOT.Client.Model;

namespace SYC.SIOT.Client.Http.Dtos;

public class RestartResponse : CmdResponse
{
	[JsonProperty("code")]
	public SiotRestartCodeResult Code { get; set; }
}
