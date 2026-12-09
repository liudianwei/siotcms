using System.Collections.Generic;
using Newtonsoft.Json;

namespace SYC.SIOT.Client.Model;

public class ResponseDebugVariables : CmdBase
{
	[JsonProperty("code")]
	public SiotCodeResult Code { get; set; }

	public Dictionary<string, List<DebugVariables>> variables { get; set; }
}
