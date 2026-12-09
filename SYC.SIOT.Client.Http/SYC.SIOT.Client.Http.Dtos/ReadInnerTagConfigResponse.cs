using System.Collections.Generic;
using Newtonsoft.Json;
using SYC.SIOT.Client.Model;

namespace SYC.SIOT.Client.Http.Dtos;

public class ReadInnerTagConfigResponse : CodeResponse<SiotCodeResult>
{
	[JsonProperty("innerVariables")]
	public IReadOnlyList<SiotInnerTagConfig> InnerParams { get; set; }
}
