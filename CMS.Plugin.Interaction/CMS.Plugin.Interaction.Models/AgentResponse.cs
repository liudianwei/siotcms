using System;
using System.Collections.Generic;

namespace CMS.Plugin.Interaction.Models;

public record AgentResponse
{
	public string? SessionId { get; init; }

	public AgentActionType ActionType { get; init; }

	public AgentActionButton[]? ActionBtns { get; init; }

	public string? Message { get; init; }

	public string? FunctionName { get; init; }

	public Dictionary<string, object>? FunctionArguments { get; init; }

	public object? FunctionResult { get; init; }

	public string? Error { get; init; }

	public bool IsCompleted { get; init; }

	public List<FunctionCall>? CompletedFunctionCalls { get; init; }

	public DateTime Timestamp { get; init; } = DateTime.UtcNow;
}
