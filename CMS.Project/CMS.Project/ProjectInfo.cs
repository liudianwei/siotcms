using System;
using System.Collections.Generic;

namespace CMS.Project;

public class ProjectInfo
{
	public string Id { get; private set; } = string.Empty;

	public string Version { get; private set; } = string.Empty;

	public DateTime CreateTime { get; private set; }

	public static ProjectInfo NewInfo()
	{
		return new ProjectInfo
		{
			Id = Guid.NewGuid().ToString("N"),
			Version = ProjectConsts.GetVersionFromAssembly(),
			CreateTime = DateTime.Now
		};
	}

	public static ProjectInfo NewInfo(Dictionary<string, string> infos)
	{
		ProjectInfo projectInfo = NewInfo();
		foreach (KeyValuePair<string, string> info in infos)
		{
			switch (info.Key)
			{
			case "Id":
				projectInfo.Id = info.Value;
				break;
			case "Version":
				projectInfo.Version = info.Value;
				break;
			case "CreateTime":
				projectInfo.CreateTime = DateTime.Parse(info.Value);
				break;
			}
		}
		return projectInfo;
	}

	public static ProjectInfo UpdateInfo(ProjectInfo info)
	{
		info.Version = ProjectConsts.GetVersionFromAssembly();
		return info;
	}

	public static ProjectInfo CopyInfo(ProjectInfo info)
	{
		return new ProjectInfo
		{
			Id = info.Id,
			Version = info.Version,
			CreateTime = info.CreateTime
		};
	}

	public Dictionary<string, string> GetInfos()
	{
		return new Dictionary<string, string>
		{
			{ "Id", Id },
			{ "Version", Version },
			{
				"CreateTime",
				CreateTime.ToString("O")
			}
		};
	}

	public void NewId()
	{
		Id = Guid.NewGuid().ToString("N");
	}
}
