using System;
using System.IO;
using System.Reflection;

namespace CMS.Project;

public static class ProjectConsts
{
	public const string ProjectFileExtension = ".cmsproj";

	public const string ProjectBackupFileExtension = ".cmsbak";

	public static string GetProjectFilePath(string path, string name)
	{
		return Path.Combine(path, name + ".cmsproj");
	}

	public static string GetDefaultProjectDirPath()
	{
		string text = Path.Combine(AppContext.BaseDirectory, "data", "projects");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public static string GetTempDirectoryPath()
	{
		return Path.Combine(AppContext.BaseDirectory, "temp", Guid.NewGuid().ToString("N"));
	}

	public static string GetVersionFromAssembly()
	{
		Version version = Assembly.GetExecutingAssembly().GetName().Version;
		if ((object)version == null)
		{
			return "Unknown";
		}
		return $"{version.Major}.{version.Minor}.{version.Build}";
	}
}
