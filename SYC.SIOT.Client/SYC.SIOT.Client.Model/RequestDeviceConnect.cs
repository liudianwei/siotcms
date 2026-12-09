using System.Collections.Generic;

namespace SYC.SIOT.Client.Model;

public class RequestDeviceConnect : CmdBase
{
	public Dictionary<string, int> devices { get; set; }
}
