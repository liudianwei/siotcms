using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.HotPlug.Core.Models;

namespace CMS.HotPlug.Core.Builders;

public class RegistryPackageBuilder : PackageBuilder
{
	public RegistryPackageBuilder(Action<PackageBuilderOptions> settings)
		: base(settings)
	{
	}

	public override async Task<Package> BuildAsync()
	{
		if (string.IsNullOrWhiteSpace(Options.RegistryPath))
		{
			throw new Exception("插件注册路径未配置");
		}
		PackageType = Options.PackageType;
		RegistryPath = Options.RegistryPath;
		RegistryFullName = Path.Combine(Options.RegistryPath, "hotplugsregistry.json");
		HotPlugFilePath = Path.Combine(Options.RegistryPath, "hotplugs");
		if (!File.Exists(RegistryFullName))
		{
			return this;
		}
		Registry = JsonSerializer.Deserialize<Registry>(await File.ReadAllTextAsync(RegistryFullName));
		if (Registry?.RegistryInfos == null)
		{
			return this;
		}
		Dictionary<string, IEnumerable<string>> hotPlugFiles = new Dictionary<string, IEnumerable<string>>();
		foreach (RegistryHotPlugInfo hotPlug in Registry.RegistryInfos)
		{
			if (string.IsNullOrWhiteSpace(hotPlug.HotPlugId))
			{
				continue;
			}
			string path = Path.Combine(HotPlugFilePath, hotPlug.HotPlugId);
			if (!File.Exists(path))
			{
				continue;
			}
			string[] array = await File.ReadAllLinesAsync(path);
			List<string> list = new List<string>();
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text.StartsWith("AppPath"))
				{
					string text2 = text.Remove(0, "AppPath".Length);
					list.Add(text2.Insert(0, RegistryPath));
				}
				else
				{
					list.Add(text);
				}
			}
			hotPlugFiles[hotPlug.HotPlugId] = list;
		}
		HotPlugFiles = hotPlugFiles;
		return this;
	}

	public override Package Build()
	{
		if (string.IsNullOrWhiteSpace(Options.RegistryPath))
		{
			throw new Exception("插件注册路径未配置");
		}
		PackageType = Options.PackageType;
		RegistryPath = Options.RegistryPath;
		RegistryFullName = Path.Combine(Options.RegistryPath, "hotplugsregistry.json");
		HotPlugFilePath = Path.Combine(Options.RegistryPath, "hotplugs");
		if (!File.Exists(RegistryFullName))
		{
			return this;
		}
		string json = File.ReadAllText(RegistryFullName);
		Registry = JsonSerializer.Deserialize<Registry>(json);
		if (Registry?.RegistryInfos == null)
		{
			return this;
		}
		Dictionary<string, IEnumerable<string>> dictionary = new Dictionary<string, IEnumerable<string>>();
		foreach (RegistryHotPlugInfo registryInfo in Registry.RegistryInfos)
		{
			if (string.IsNullOrWhiteSpace(registryInfo.HotPlugId))
			{
				continue;
			}
			string path = Path.Combine(HotPlugFilePath, registryInfo.HotPlugId);
			if (!File.Exists(path))
			{
				continue;
			}
			string[] array = File.ReadAllLines(path);
			List<string> list = new List<string>();
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text.StartsWith("AppPath"))
				{
					string text2 = text.Remove(0, "AppPath".Length);
					list.Add(text2.Insert(0, RegistryPath));
				}
				else
				{
					list.Add(text);
				}
			}
			dictionary[registryInfo.HotPlugId] = list;
		}
		HotPlugFiles = dictionary;
		return this;
	}
}
