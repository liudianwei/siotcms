using System.Text.Json;
using CMS.Framework.Variable;

namespace CMS.Plugin.RuntimeVariable.Hubs;

public class VariableHubInitValue : VariableHubValue
{
	public int Id { get; set; }

	public int? Type { get; set; }

	public string? TypeName { get; set; }

	public VariableType TunnelType { get; set; }

	public JsonElement? Config { get; set; }

	public string? Description { get; set; }
}
