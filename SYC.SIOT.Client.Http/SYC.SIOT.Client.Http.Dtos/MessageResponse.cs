using Newtonsoft.Json;

namespace SYC.SIOT.Client.Http.Dtos;

public class MessageResponse<TCode> : CodeResponse<TCode>
{
	[JsonProperty("msg")]
	public string Message { get; set; }
}
