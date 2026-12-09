using CMS.HotPlug.Core.Enum;

namespace CMS.HotPlug.Core;

public class PackageBuilderOptions
{
	public PackageType PackageType { get; set; }

	public string? ZipPackagePath { get; set; }

	public string? DirectoryPath { get; set; }

	public string? RegistryPath { get; set; }
}
