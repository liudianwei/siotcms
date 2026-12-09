namespace CMS.Project;

public class ProjectFileCacheItem
{
	public bool LocalCache { get; set; }

	public string FileHash { get; set; } = string.Empty;

	public Project? Project { get; set; }
}
