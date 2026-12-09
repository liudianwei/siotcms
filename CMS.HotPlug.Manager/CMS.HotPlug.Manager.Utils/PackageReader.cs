using System.Collections.Generic;
using System.Linq;
using CMS.HotPlug.Core;
using CMS.HotPlug.Core.Models;

namespace CMS.HotPlug.Manager.Utils;

internal class PackageReader
{
	private readonly Package _package;

	public PackageReader(Package package)
	{
		_package = package;
	}

	public IEnumerable<ZipPackageHotPlugInfo> GetZipPackageHotPlugInfos()
	{
		return _package.ZipPackageHotPlugInfos ?? Enumerable.Empty<ZipPackageHotPlugInfo>();
	}

	public IEnumerable<RegistryHotPlugInfo> GetRegistryHotPlugInfos()
	{
		Registry registry = _package.Registry;
		return ((registry != null) ? registry.RegistryInfos : null) ?? Enumerable.Empty<RegistryHotPlugInfo>();
	}
}
