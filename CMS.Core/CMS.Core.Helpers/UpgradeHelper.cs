using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace CMS.Core.Helpers;

/// <summary>
/// 升级帮助类
/// </summary>
public static class UpgradeHelper
{
	private static List<string> pluginTags = new List<string>
	{
		"cms.plugin.view", "cms.plugin.variable", "cms.plugin.data", "cms.plugin.dataconfig", "cms.plugin.project", "cms.plugin.runtimevariable", "cms.plugin.logmanagement", "cms.plugin.authoritymanagement", "cms.plugin.dataminingTry", "cms.plugin.alarm",
		"cms.plugin.dataevent", "cms.plugin.multiplelanguage", "cms.plugin.userbehavioranalysis", "cms.plugin.variabletimingData", "cms.plugin.connection", "cms.plugin.trend", "cms.plugin.historicarchive", "cms.plugin.scripts", "cms.plugin.speciallogin", "cms.plugin.interconnection",
		"cms.plugin.interconnectionconfig", "cms.plugin.formula"
	};

	/// <summary>
	/// 2.20.0将功能模块插件融合到宿主程序，对旧版本的程序进行升级迁移
	/// </summary>
	public static void PluginMergeUpgradeMigrate(IConfiguration configuration)
	{
		string text = configuration["PluginPath"];
		string path = Path.Combine(AppContext.BaseDirectory, "Protocols");
		string text2 = Path.Combine(AppContext.BaseDirectory, text ?? string.Empty);
		string path2 = Path.Combine(text2, "cms.plugin.variable", "Protocols");
		string[] files;
		if (Directory.Exists(path2))
		{
			files = Directory.GetFiles(path2);
			foreach (string obj in files)
			{
				string fileName = Path.GetFileName(obj);
				string destFileName = Path.Combine(path, fileName);
				File.Copy(obj, destFileName, overwrite: true);
			}
		}
		if (!Directory.Exists(text2))
		{
			return;
		}
		files = Directory.GetDirectories(text2);
		foreach (string path3 in files)
		{
			string fileName2 = Path.GetFileName(Path.GetFullPath(path3));
			if (pluginTags.Contains(fileName2.ToLower()))
			{
				Directory.Delete(path3, recursive: true);
			}
		}
	}
}
