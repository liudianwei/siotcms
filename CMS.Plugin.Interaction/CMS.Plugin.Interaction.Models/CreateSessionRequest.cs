using System.Collections.Generic;

namespace CMS.Plugin.Interaction.Models;

public record CreateSessionRequest
{
	public string? SessionKey { get; init; }

	public Dictionary<string, object>? Metadata { get; init; }
}
