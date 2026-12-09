using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using CMS.Environment;
using CMS.Project.Abstractions;

namespace CMS.Project;

public class JsonProjectUpgradeCache : IProjectUpgradedCache
{
	public const string JsonFileName = "cache.json";

	private readonly AppEnvironment _environment;

	private readonly Dictionary<string, ProjectFileCacheItem> _projectCache = new Dictionary<string, ProjectFileCacheItem>();

	public JsonProjectUpgradeCache(AppEnvironment environment)
	{
		_environment = environment;
		LoadCache();
	}

	public bool IsUpgraded(Project project)
	{
		if (!_projectCache.ContainsKey(project.Info.Id))
		{
			return false;
		}
		ProjectFileCacheItem projectFileCacheItem = _projectCache[project.Info.Id];
		if (projectFileCacheItem.LocalCache || projectFileCacheItem.Project == null)
		{
			string fileHash = project.GetFileHash();
			bool flag = projectFileCacheItem.FileHash == fileHash;
			if (flag)
			{
				projectFileCacheItem.LocalCache = false;
				projectFileCacheItem.Project = project;
				projectFileCacheItem.FileHash = fileHash;
			}
			return flag;
		}
		if (projectFileCacheItem.Project.FilePath == project.FilePath && projectFileCacheItem.Project.Info.Id == project.Info.Id)
		{
			return projectFileCacheItem.Project.Info.Version == project.Info.Version;
		}
		return false;
	}

	public void AddOrUpdate(Project project)
	{
		_projectCache[project.Info.Id] = new ProjectFileCacheItem
		{
			LocalCache = false,
			FileHash = project.GetFileHash(),
			Project = project
		};
	}

	public void Remote(string projectId)
	{
		if (_projectCache.ContainsKey(projectId))
		{
			_projectCache.Remove(projectId);
		}
	}

	public void LoadCache()
	{
		string path = Path.Combine(ProjectConsts.GetDefaultProjectDirPath(), "cache.json");
		if (!File.Exists(path))
		{
			return;
		}
		try
		{
			ProjectUpgradeCacheJsonInfo projectUpgradeCacheJsonInfo = JsonSerializer.Deserialize<ProjectUpgradeCacheJsonInfo>(File.ReadAllText(path));
			if (projectUpgradeCacheJsonInfo == null || _environment.InstanceHash != projectUpgradeCacheJsonInfo.InstanceHash)
			{
				return;
			}
			foreach (KeyValuePair<string, string> projectFileHash in projectUpgradeCacheJsonInfo.ProjectFileHashes)
			{
				_projectCache[projectFileHash.Key] = new ProjectFileCacheItem
				{
					LocalCache = true,
					FileHash = projectFileHash.Value
				};
			}
		}
		catch
		{
		}
	}

	public void SaveCache()
	{
		string contents = JsonSerializer.Serialize(new ProjectUpgradeCacheJsonInfo
		{
			InstanceHash = _environment.InstanceHash,
			ProjectFileHashes = _projectCache.ToDictionary((KeyValuePair<string, ProjectFileCacheItem> x) => x.Key, (KeyValuePair<string, ProjectFileCacheItem> x) => x.Value.FileHash)
		}, new JsonSerializerOptions
		{
			WriteIndented = true
		});
		File.WriteAllText(Path.Combine(ProjectConsts.GetDefaultProjectDirPath(), "cache.json"), contents);
	}
}
