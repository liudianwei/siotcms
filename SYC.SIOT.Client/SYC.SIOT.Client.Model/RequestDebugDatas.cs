using System.Collections.Generic;

namespace SYC.SIOT.Client.Model;

public class RequestDebugDatas : CmdBase
{
	public List<string> devices { get; set; }
}
