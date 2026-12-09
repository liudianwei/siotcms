using System.Collections.Generic;

namespace CMS.Framework.Variable.TunnelConfig;

public class IOSubComTunnelConfig
{
	public string Address { get; set; } = string.Empty;

	public Dictionary<string, string> Parameters { get; set; } = new Dictionary<string, string>();
}
