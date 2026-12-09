using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.HotPlug.Core.Models;

namespace CMS.HotPlug.Core.Builders;

public class DirectoryPackageBuilder : PackageBuilder
{
	public DirectoryPackageBuilder(Action<PackageBuilderOptions> settings)
		: base(settings)
	{
	}

	public override Package Build()
	{
		if (string.IsNullOrWhiteSpace(Options.DirectoryPath))
		{
			throw new Exception("未配置目录路径");
		}
		string text = Path.Combine(Options.DirectoryPath, "hotplugsprofile.json");
		if (!File.Exists(text))
		{
			throw new Exception("配置文件不存在: " + text);
		}
		Profile profile = JsonSerializer.Deserialize<Profile>(File.ReadAllText(text));
		if (profile == null)
		{
			throw new Exception("配置文件内容无效");
		}
		if (profile.HotPlugs == null || !profile.HotPlugs.Any())
		{
			throw new Exception("配置文件未配置任何插件");
		}
		List<DirectoryHotPlugInfo> list = new List<DirectoryHotPlugInfo>();
		HotPlugInfo[] hotPlugs = profile.HotPlugs;
		foreach (HotPlugInfo hotPlugInfo in hotPlugs)
		{
			if (string.IsNullOrWhiteSpace(hotPlugInfo.HotPlugId))
			{
				throw new Exception("插件ID不能为空");
			}
			if (string.IsNullOrWhiteSpace(hotPlugInfo.HotPlugName))
			{
				throw new Exception("Id:" + hotPlugInfo.HotPlugId + ", 插件名称不能为空");
			}
			if (string.IsNullOrWhiteSpace(hotPlugInfo.Category))
			{
				throw new Exception("Id:" + hotPlugInfo.HotPlugId + ", 分类不能为空");
			}
			if (string.IsNullOrWhiteSpace(hotPlugInfo.Version))
			{
				throw new Exception("Id:" + hotPlugInfo.HotPlugId + ", 版本不能为空");
			}
			string text2 = Path.Combine(Options.DirectoryPath, hotPlugInfo.HotPlugName);
			if (!Directory.Exists(text2))
			{
				throw new Exception("Id:" + hotPlugInfo.HotPlugId + ", 插件目录不存在");
			}
			list.Add(new DirectoryHotPlugInfo(hotPlugInfo, text2));
		}
		IEnumerable<string> enumerable = from o in profile.HotPlugs
			group o by o.HotPlugId into g
			where g.Count() > 1
			select g.Key;
		if (enumerable.Any())
		{
			throw new Exception("插件ID不能重复:" + string.Join(',', enumerable));
		}
		IEnumerable<string> enumerable2 = from o in profile.HotPlugs
			group o by o.HotPlugName into g
			where g.Count() > 1
			select g.Key;
		if (enumerable2.Any())
		{
			throw new Exception("插件名称不能重复:" + string.Join(',', enumerable2));
		}
		PackageType = Options.PackageType;
		DirectoryPath = Options.DirectoryPath;
		Profile = profile;
		DirectoryHotPlugInfos = list;
		return this;
	}

	public override async Task<Package> BuildAsync()
	{
		if (string.IsNullOrWhiteSpace(Options.DirectoryPath))
		{
			throw new Exception("未配置目录路径");
		}
		string text = Path.Combine(Options.DirectoryPath, "hotplugsprofile.json");
		if (!File.Exists(text))
		{
			throw new Exception("配置文件不存在: " + text);
		}
		Profile profile = JsonSerializer.Deserialize<Profile>(await File.ReadAllTextAsync(text));
		if (profile == null)
		{
			throw new Exception("配置文件内容无效");
		}
		if (profile.HotPlugs == null || !profile.HotPlugs.Any())
		{
			throw new Exception("配置文件未配置任何插件");
		}
		List<DirectoryHotPlugInfo> list = new List<DirectoryHotPlugInfo>();
		HotPlugInfo[] hotPlugs = profile.HotPlugs;
		foreach (HotPlugInfo hotPlugInfo in hotPlugs)
		{
			if (string.IsNullOrWhiteSpace(hotPlugInfo.HotPlugId))
			{
				throw new Exception("插件ID不能为空");
			}
			if (string.IsNullOrWhiteSpace(hotPlugInfo.HotPlugName))
			{
				throw new Exception("Id:" + hotPlugInfo.HotPlugId + ", 插件名称不能为空");
			}
			if (string.IsNullOrWhiteSpace(hotPlugInfo.Category))
			{
				throw new Exception("Id:" + hotPlugInfo.HotPlugId + ", 分类不能为空");
			}
			if (string.IsNullOrWhiteSpace(hotPlugInfo.Version))
			{
				throw new Exception("Id:" + hotPlugInfo.HotPlugId + ", 版本不能为空");
			}
			string text2 = Path.Combine(Options.DirectoryPath, hotPlugInfo.HotPlugName);
			if (!Directory.Exists(text2))
			{
				throw new Exception("Id:" + hotPlugInfo.HotPlugId + ", 插件目录不存在");
			}
			list.Add(new DirectoryHotPlugInfo(hotPlugInfo, text2));
		}
		IEnumerable<string> enumerable = from o in profile.HotPlugs
			group o by o.HotPlugId into g
			where g.Count() > 1
			select g.Key;
		if (enumerable.Any())
		{
			throw new Exception("插件ID不能重复:" + string.Join(',', enumerable));
		}
		IEnumerable<string> enumerable2 = from o in profile.HotPlugs
			group o by o.HotPlugName into g
			where g.Count() > 1
			select g.Key;
		if (enumerable2.Any())
		{
			throw new Exception("插件名称不能重复:" + string.Join(',', enumerable2));
		}
		PackageType = Options.PackageType;
		DirectoryPath = Options.DirectoryPath;
		Profile = profile;
		DirectoryHotPlugInfos = list;
		return this;
	}
}
