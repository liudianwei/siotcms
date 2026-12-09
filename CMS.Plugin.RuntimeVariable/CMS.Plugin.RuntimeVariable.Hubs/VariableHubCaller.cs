using System.Collections.Generic;

namespace CMS.Plugin.RuntimeVariable.Hubs;

public class VariableHubCaller
{
	public string? Type { get; set; }

	public int? Caller { get; set; }

	public Dictionary<string, string>? Args { get; set; }
}
