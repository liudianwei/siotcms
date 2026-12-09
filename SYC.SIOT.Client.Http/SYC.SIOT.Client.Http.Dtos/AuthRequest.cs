using Newtonsoft.Json;

namespace SYC.SIOT.Client.Http.Dtos;

public class AuthRequest : CmdRequest
{
	[JsonProperty("license")]
	public string License { get; set; }

	public AuthRequest(string license)
		: base("auth")
	{
		License = license;
	}
}
