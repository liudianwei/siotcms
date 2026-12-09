using System.Collections.Generic;

namespace CMS.Supervisor.Models;

public class ScreenCustomScreenItem
{
	public string? Id { get; set; }

	public List<int>? Screens { get; set; }

	public int? PageId { get; set; }

	public string? Mode { get; set; } = "default";
}
