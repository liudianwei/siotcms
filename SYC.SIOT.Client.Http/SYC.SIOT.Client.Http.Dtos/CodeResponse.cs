using Newtonsoft.Json;

namespace SYC.SIOT.Client.Http.Dtos;

public class CodeResponse<TCode>
{
	[JsonProperty("code")]
	public TCode Code { get; set; }
}
