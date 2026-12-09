using System;
using System.Collections.Generic;

namespace CMS.Plugin.Interaction.Models;

public record ConversationSessionDto
{
	public string? SessionId { get; init; }

	public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

	public DateTime LastAccessedAt { get; init; } = DateTime.UtcNow;

	public List<ChatMessageDto> Messages { get; init; } = new List<ChatMessageDto>();

	public Dictionary<string, object>? SessionMetadata { get; init; }

	public bool IsActive { get; init; } = true;
}
