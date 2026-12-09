using System.Collections.Generic;
using Newtonsoft.Json;
using SYC.SIOT.Client.Model;

namespace SYC.SIOT.Client.Http.Dtos;

public class WriteTagConfigRequest
{
	[JsonProperty("device_params")]
	public IReadOnlyList<SiotTagDeviceConfig> DeviceParams { get; set; }

	public WriteTagConfigRequest(IReadOnlyList<SiotTagDeviceConfig> @params)
	{
		DeviceParams = @params;
	}
}
