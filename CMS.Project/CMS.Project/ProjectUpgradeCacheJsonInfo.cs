using System.Collections.Generic;

namespace CMS.Project;

public class ProjectUpgradeCacheJsonInfo
{
	public string InstanceHash { get; set; } = string.Empty;

	public Dictionary<string, string> ProjectFileHashes { get; set; } = new Dictionary<string, string>();
}
