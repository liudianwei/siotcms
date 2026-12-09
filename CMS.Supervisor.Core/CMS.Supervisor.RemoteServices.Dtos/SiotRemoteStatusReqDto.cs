using System.Text.Json.Serialization;

namespace CMS.Supervisor.RemoteServices.Dtos;

public class SiotRemoteStatusReqDto
{
	[JsonPropertyName("softauthstatus")]
	public bool Status { get; set; }
}
