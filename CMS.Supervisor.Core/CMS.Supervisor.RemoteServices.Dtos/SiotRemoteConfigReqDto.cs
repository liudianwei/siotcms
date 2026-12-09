using System.Text.Json.Serialization;

namespace CMS.Supervisor.RemoteServices.Dtos;

public class SiotRemoteConfigReqDto
{
	[JsonPropertyName("scmsremote")]
	public SiotRemoteConfig RemoteConfig { get; set; }

	public SiotRemoteConfigReqDto(SiotRemoteConfig config)
	{
		RemoteConfig = config;
	}
}
