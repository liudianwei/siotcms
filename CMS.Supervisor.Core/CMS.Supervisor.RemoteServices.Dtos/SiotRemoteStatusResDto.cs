using System.Text.Json.Serialization;

namespace CMS.Supervisor.RemoteServices.Dtos;

public class SiotRemoteStatusResDto
{
	[JsonPropertyName("code")]
	public int Code { get; set; }
}
