using System.Collections.Generic;

namespace CMS.Plugin.Interaction.Models;

public record FunctionCall
{
	public string? CallId { get; init; }

	public string? Name { get; init; }

	public Dictionary<string, object>? Arguments { get; init; }
}
