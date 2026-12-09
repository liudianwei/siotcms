namespace CMS.Plugin.Interaction.Models;

public record FunctionResult
{
	public string? CallId { get; init; }

	public string? Name { get; init; }

	public object? Result { get; init; }

	public string? Error { get; init; }

	public bool IsSuccess => Error == null;
}
