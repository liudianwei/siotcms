using Newtonsoft.Json;
using SYC.SIOT.Client.Model;

namespace SYC.SIOT.Client.Http.Dtos;

public class WriteSiotRemoteConfigRequest
{
	[JsonProperty("scmsremote")]
	public SiotRemoteConfig ScmsRemote { get; set; }

	public WriteSiotRemoteConfigRequest(SiotRemoteConfig @params)
	{
		ScmsRemote = @params;
	}
}
