using System;
using System.IO;
using System.Runtime.InteropServices;
using CMS.Supervisor.Models;

namespace CMS.Supervisor;

public static class AppConsts
{
	public const string CMSFolderName = "CMSv2";

	public const string SupervisorFolderName = "Supervisor";

	public const string DataDbFileName = "data.db";

	public const string AccessTokenFileName = "access_token";

	public const int AuthTrialHours = 2;

	public static string RootDataFolderPath => Path.Combine(Environment.GetFolderPath(RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? Environment.SpecialFolder.CommonApplicationData : Environment.SpecialFolder.ApplicationData), "CMSv2");

	public static string DataFolderPath => Path.Combine(RootDataFolderPath, "Supervisor");

	public static string DataDbFilePath => Path.Combine(DataFolderPath, "data.db");

	public static string AccessTokenFilePath => Path.Combine(DataFolderPath, "access_token");

	public static string GetAppName(RunMode mode)
	{
		return $"CMS {mode}";
	}

	public static void Init()
	{
		if (!Directory.Exists(RootDataFolderPath))
		{
			Directory.CreateDirectory(RootDataFolderPath);
		}
		if (!Directory.Exists(DataFolderPath))
		{
			Directory.CreateDirectory(DataFolderPath);
		}
	}
}
