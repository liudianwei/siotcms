using System.Collections.Generic;
using Newtonsoft.Json;

namespace SYC.SIOT.Client.Model;

public class SiotTagDeviceVarInfoResult : CodeResultBase
{
	[JsonProperty("nodes")]
	public Dictionary<string, int> TagNodes { get; set; }

	[JsonProperty("variables")]
	public List<SiotTagDeviceVarInfo> TagInfos { get; set; }
}
