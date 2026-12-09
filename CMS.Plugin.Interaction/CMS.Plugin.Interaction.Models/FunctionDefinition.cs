using System.Collections.Generic;

namespace CMS.Plugin.Interaction.Models;

public record FunctionDefinition
{
	public string? Name { get; init; }

	public string? Description { get; init; }

	public Dictionary<string, object>? Parameters { get; init; }
}
