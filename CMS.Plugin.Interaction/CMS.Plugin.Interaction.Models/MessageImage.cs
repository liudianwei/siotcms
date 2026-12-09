namespace CMS.Plugin.Interaction.Models;

public record MessageImage
{
	public string? Base64Data { get; init; }

	public string? MimeType { get; init; }

	public string? FileName { get; init; }
}
