using System;
using System.IO;
using CMS.Supervisor.Models;
using CMS.Supervisor.Utils;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Supervisor.Services;

public class UpgradeService
{
	private readonly IServiceScopeFactory _scopeFactory;

	public UpgradeService(IServiceScopeFactory scopeFactory)
	{
		_scopeFactory = scopeFactory;
	}

	public void UpgradeMigrate()
	{
		AutostartMigrate();
	}

	private void AutostartMigrate()
	{
		try
		{
			string path = "Supervisor";
			string path2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CMSv2");
			string text = Path.Combine(AppConsts.RootDataFolderPath, path);
			string text2 = Path.Combine(path2, path);
			if (Directory.Exists(text) || !Directory.Exists(text2))
			{
				return;
			}
			CopyDirectory(text2, text);
			using IServiceScope serviceScope = _scopeFactory.CreateScope();
			int.TryParse(serviceScope.ServiceProvider.GetService<IConfiguration>()["Mode"], out var result);
			string appName = AppConsts.GetAppName((RunMode)result);
			if (AutoStartTool.IsEnableAutoStart(appName))
			{
				AutoStartTool.SetAutoStart(false, appName, false);
				AutoStartTool.SetAutoStart(true, appName, true);
			}
		}
		catch (Exception)
		{
		}
	}

	private void CopyDirectory(string sourceDir, string destDir)
	{
		Directory.CreateDirectory(destDir);
		string[] files = Directory.GetFiles(sourceDir);
		foreach (string text in files)
		{
			string destFileName = Path.Combine(destDir, Path.GetFileName(text));
			File.Copy(text, destFileName, overwrite: false);
		}
		files = Directory.GetDirectories(sourceDir);
		foreach (string text2 in files)
		{
			string destDir2 = Path.Combine(destDir, Path.GetFileName(text2));
			CopyDirectory(text2, destDir2);
		}
	}
}
