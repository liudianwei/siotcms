using System.Collections.Generic;
using Newtonsoft.Json;

namespace SYC.SIOT.Client.Model;

public class ResponseDebugMessages : CmdBase
{
	[JsonProperty("code")]
	public SiotCodeResult Code { get; set; }

	public Dictionary<string, List<DebugMessage>> devices { get; set; }
}
