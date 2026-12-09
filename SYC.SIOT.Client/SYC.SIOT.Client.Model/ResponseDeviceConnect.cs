using System.Collections.Generic;

namespace SYC.SIOT.Client.Model;

public class ResponseDeviceConnect : CmdBase
{
	public Dictionary<string, int> results { get; set; }
}
