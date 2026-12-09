using System;
using System.IO;

namespace CMS.Supervisor.Models;

public class ProjectInfo
{
	internal string? password;

	public const string IdDbKey = "Id";

	public const string VersionDbKey = "Version";

	public const string CreateTimeDbKey = "CreateTime";

	public const string PasswordKey = "password";

	public string Id { get; set; } = string.Empty;

	public string Name { get; set; } = string.Empty;

	public string Path { get; set; } = string.Empty;

	public string Version { get; set; } = string.Empty;

	public bool HasPassword { get; set; }

	public DateTime CreateTime { get; set; }

	public DateTime UpdateTime { get; set; }

	public bool IsCurrent { get; set; }

	public ProjectInfo()
	{
	}

	public ProjectInfo(string projectFilePath)
	{
		Name = System.IO.Path.GetFileNameWithoutExtension(projectFilePath);
		Path = projectFilePath;
		FileInfo fileInfo = new FileInfo(projectFilePath);
		CreateTime = fileInfo.CreationTime;
		UpdateTime = fileInfo.LastWriteTime;
	}

	public string? GetPassword()
	{
		return password;
	}

	public void SetDbValue(string key, string value)
	{
		switch (key)
		{
		case "Id":
			Id = value;
			break;
		case "Version":
			Version = value;
			break;
		case "CreateTime":
			CreateTime = DateTime.Parse(value);
			break;
		case "password":
			HasPassword = !string.IsNullOrEmpty(value);
			password = value;
			break;
		}
	}
}
