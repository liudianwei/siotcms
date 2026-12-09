using System.Collections.Generic;
using Newtonsoft.Json;
using SYC.SIOT.Client.Model;

namespace SYC.SIOT.Client.Http.Dtos;

public class WriteInnerTagConfigRequest
{
	[JsonProperty("innerVariables")]
	public IReadOnlyList<SiotInnerTagConfig> InnerParams { get; set; }

	public WriteInnerTagConfigRequest(IReadOnlyList<SiotInnerTagConfig> @params)
	{
		InnerParams = @params;
	}
}
