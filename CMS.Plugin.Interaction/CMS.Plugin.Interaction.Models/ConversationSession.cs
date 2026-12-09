using System;
using System.Collections.Generic;
using OpenAI.Chat;

namespace CMS.Plugin.Interaction.Models;

public record ConversationSession
{
	public string? SessionId { get; init; }

	public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

	public DateTime LastAccessedAt { get; init; } = DateTime.UtcNow;

	public List<ChatMessage> Messages { get; init; } = new List<ChatMessage>();

	public List<SessionActionRecord> ActionRecords { get; init; } = new List<SessionActionRecord>();

	public Dictionary<string, object>? SessionMetadata { get; init; }

	public bool IsActive { get; init; } = true;
}
