using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.HotPlug.Core.Models;

namespace CMS.HotPlug.Core.Builders;

public class ZipPackageBuilder : PackageBuilder
{
	public ZipPackageBuilder(Action<PackageBuilderOptions> settings)
		: base(settings)
	{
	}

	public override async Task<Package> BuildAsync()
	{
		if (string.IsNullOrWhiteSpace(Options.ZipPackagePath))
		{
			throw new Exception("未选择插件包");
		}
		if (!File.Exists(Options.ZipPackagePath))
		{
			throw new Exception("插件包不存在");
		}
		using (ZipArchive archive = ZipFile.OpenRead(Options.ZipPackagePath))
		{
			ZipArchiveEntry entry = archive.GetEntry("hotplugsprofile.json");
			if (entry == null)
			{
				throw new Exception("插件包无效, 描述文件已丢失");
			}
			using StreamReader streamReader = new StreamReader(entry.Open());
			Profile profile = JsonSerializer.Deserialize<Profile>(await streamReader.ReadToEndAsync());
			if (profile == null)
			{
				throw new Exception("插件包无效, 描述文件为空");
			}
			Profile = profile;
			ZipPackageHotPlugInfos = profile.HotPlugs?.Select((HotPlugInfo o) => new ZipPackageHotPlugInfo(o, o.HotPlugName + Path.DirectorySeparatorChar));
		}
		PackageType = Options.PackageType;
		PackagePath = Options.ZipPackagePath;
		return this;
	}

	public override Package Build()
	{
		if (string.IsNullOrWhiteSpace(Options.ZipPackagePath))
		{
			throw new Exception("未选择插件包");
		}
		if (!File.Exists(Options.ZipPackagePath))
		{
			throw new Exception("插件包不存在");
		}
		using (ZipArchive zipArchive = ZipFile.OpenRead(Options.ZipPackagePath))
		{
			using StreamReader streamReader = new StreamReader((zipArchive.GetEntry("hotplugsprofile.json") ?? throw new Exception("插件包无效, 描述文件已丢失")).Open());
			Profile profile = JsonSerializer.Deserialize<Profile>(streamReader.ReadToEnd());
			if (profile == null)
			{
				throw new Exception("插件包无效, 描述文件为空");
			}
			Profile = profile;
			ZipPackageHotPlugInfos = profile.HotPlugs?.Select((HotPlugInfo o) => new ZipPackageHotPlugInfo(o, o.HotPlugName + Path.DirectorySeparatorChar));
		}
		PackageType = Options.PackageType;
		PackagePath = Options.ZipPackagePath;
		return this;
	}
}
