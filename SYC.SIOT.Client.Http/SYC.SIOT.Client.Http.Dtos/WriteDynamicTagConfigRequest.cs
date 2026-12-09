using System.Collections.Generic;
using Newtonsoft.Json;
using SYC.SIOT.Client.Model;

namespace SYC.SIOT.Client.Http.Dtos;

public class WriteDynamicTagConfigRequest
{
	[JsonProperty("variables")]
	public IReadOnlyList<SiotTagConfig> Variables { get; set; }

	public WriteDynamicTagConfigRequest(IReadOnlyList<SiotTagConfig> variables)
	{
		Variables = variables;
	}
}
