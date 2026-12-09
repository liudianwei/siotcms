using System.ComponentModel.DataAnnotations;

namespace CMS.Framework.Dtos;

public class PagedResultRequestDto
{
	[Required]
	public int SkipCount { get; set; }

	[Required]
	public int MaxResultCount { get; set; }

	public string? Filter { get; set; } = string.Empty;

	public string? Sorting { get; set; } = string.Empty;
}
