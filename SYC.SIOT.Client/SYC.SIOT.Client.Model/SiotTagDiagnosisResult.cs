using System.Collections.Generic;
using Newtonsoft.Json;

namespace SYC.SIOT.Client.Model;

public class SiotTagDiagnosisResult : CodeResultBase
{
	[JsonProperty("devices")]
	public Dictionary<string, Dictionary<string, SiotTagDiagnosisInfo[]>> Devices { get; set; }
}
