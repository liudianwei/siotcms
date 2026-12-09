using Newtonsoft.Json;
using SYC.SIOT.Client.Model;

namespace SYC.SIOT.Client.Http.Dtos;

public class RestartStatusResponse : CmdResponse
{
	[JsonProperty("code")]
	public SiotRestartStatusCodeResult Code { get; set; }
}
