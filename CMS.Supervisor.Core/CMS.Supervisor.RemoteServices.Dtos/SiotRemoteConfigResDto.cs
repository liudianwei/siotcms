using System.Text.Json.Serialization;

namespace CMS.Supervisor.RemoteServices.Dtos;

public class SiotRemoteConfigResDto
{
	[JsonPropertyName("code")]
	public int Code { get; set; }

	[JsonPropertyName("msg")]
	public string? Message { get; set; }
}
