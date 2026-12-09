using System;
using System.IO;
using System.Reflection;
using System.Text.Json;
using CMS.Supervisor.Models;

namespace CMS.Supervisor.Utils;

public static class VersionHelper
{
	public static string GetVersionFromAssembly()
	{
		Version version = Assembly.GetExecutingAssembly().GetName().Version;
		if ((object)version == null)
		{
			return string.Empty;
		}
		return $"{version.Major}.{version.Minor}.{version.Build}";
	}

	public static VersionInfo? GetBuildVersionFromJson()
	{
		string path = Path.Combine(AppContext.BaseDirectory, "version.json");
		if (!File.Exists(path))
		{
			return null;
		}
		try
		{
			return JsonSerializer.Deserialize<VersionInfo>(File.ReadAllText(path));
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static int VersionCompare(string localVersion, string newVersion)
	{
		localVersion = localVersion.TrimStart('v', 'V').Trim();
		newVersion = newVersion.TrimStart('v', 'V').Trim();
		Version version = new Version(localVersion);
		Version version2 = new Version(newVersion);
		if (version2 == version)
		{
			return 0;
		}
		if (!(version2 > version))
		{
			return -1;
		}
		return 1;
	}
}
