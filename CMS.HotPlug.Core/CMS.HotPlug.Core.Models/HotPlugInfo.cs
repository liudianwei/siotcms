using System.Collections.Generic;

namespace CMS.HotPlug.Core.Models;

public class HotPlugInfo
{
	public string? HotPlugId { get; set; }

	public string? HotPlugName { get; set; }

	public string? Category { get; set; }

	public string? Version { get; set; }

	public string? Description { get; set; }

	public IEnumerable<DependencyInfo>? Dependencies { get; set; }
}
