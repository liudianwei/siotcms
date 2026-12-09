using System;

namespace CMS.Plugin.Interaction.Models;

public record SessionSummary
{
	public string? SessionId { get; init; }

	public DateTime CreatedAt { get; init; }

	public DateTime LastAccessedAt { get; init; }

	public int MessageCount { get; init; }

	public string? LastMessage { get; init; }

	public bool IsActive { get; init; }
}
