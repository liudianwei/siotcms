using System.Collections.Generic;

namespace CMS.Plugin.Interaction.Models;

public record ToolDefinition
{
	public string? Name { get; init; }

	public string? Description { get; init; }

	public Dictionary<string, object>? Parameters { get; init; }

	public string? ProviderName { get; init; }
}
