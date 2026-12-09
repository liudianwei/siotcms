namespace CMS.Project.Abstractions;

public interface IProjectUpgradedCache
{
	bool IsUpgraded(Project project);

	void AddOrUpdate(Project project);

	void Remote(string projectId);

	void LoadCache();

	void SaveCache();
}
