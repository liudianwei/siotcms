using System.Collections.Generic;
using CMS.HotPlug.Core.Enum;
using CMS.HotPlug.Core.Models;

namespace CMS.HotPlug.Core;

public class Package
{
	public PackageType PackageType { get; protected set; }

	public string? PackagePath { get; protected set; }

	public string? DirectoryPath { get; protected set; }

	public string? RegistryPath { get; protected set; }

	public Profile? Profile { get; protected set; }

	public IEnumerable<DirectoryHotPlugInfo>? DirectoryHotPlugInfos { get; protected set; }

	public IEnumerable<ZipPackageHotPlugInfo>? ZipPackageHotPlugInfos { get; protected set; }

	public Registry? Registry { get; protected set; }

	public string? RegistryFullName { get; protected set; }

	public string? HotPlugFilePath { get; protected set; }

	public IDictionary<string, IEnumerable<string>>? HotPlugFiles { get; protected set; }

	protected Package()
	{
	}
}
