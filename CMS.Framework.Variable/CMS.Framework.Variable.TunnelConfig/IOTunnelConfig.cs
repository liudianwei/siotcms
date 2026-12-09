using System.Collections.Generic;

namespace CMS.Framework.Variable.TunnelConfig;

public class IOTunnelConfig
{
	public string Protocol { get; set; } = string.Empty;

	public string Suppiler { get; set; } = string.Empty;

	public string Model { get; set; } = string.Empty;

	public Dictionary<string, string> Parameters { get; set; } = new Dictionary<string, string>();
}
