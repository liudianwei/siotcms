using System;
using System.IO;
using System.Threading.Tasks;

namespace CMS.HotPlug.Core.Builders;

public class ZipPatchPackageBuilder : PackageBuilder
{
	public ZipPatchPackageBuilder(Action<PackageBuilderOptions> settings)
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
		PackageType = Options.PackageType;
		PackagePath = Options.ZipPackagePath;
		return this;
	}
}
