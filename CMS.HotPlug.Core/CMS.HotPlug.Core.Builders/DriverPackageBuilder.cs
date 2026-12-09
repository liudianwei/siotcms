using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CMS.HotPlug.Core.Models;

namespace CMS.HotPlug.Core.Builders;

public class DriverPackageBuilder : PackageBuilder
{
	private string _currentDirectory;

	private string _driverName;

	private string _driverVersion;

	private string _driverType;

	public DriverPackageBuilder(Action<PackageBuilderOptions> settings, string driverName, string driverVersion, string driverType)
		: base(settings)
	{
		_currentDirectory = Directory.GetCurrentDirectory();
		_driverName = driverName;
		_driverVersion = driverVersion;
		_driverType = driverType;
	}

	public override Package Build()
	{
		throw new NotImplementedException();
	}

	public override async Task<Package> BuildAsync()
	{
		List<DirectoryHotPlugInfo> list = new List<DirectoryHotPlugInfo>();
		if (string.IsNullOrWhiteSpace(_driverName))
		{
			throw new Exception("插件ID不能为空");
		}
		if (string.IsNullOrWhiteSpace(_driverName))
		{
			throw new Exception("Id:" + _driverName + ", 插件名称不能为空");
		}
		if (string.IsNullOrWhiteSpace(_driverType))
		{
			throw new Exception("Id:" + _driverName + ", 分类不能为空");
		}
		if (string.IsNullOrWhiteSpace(_driverVersion))
		{
			throw new Exception("Id:" + _driverName + ", 版本不能为空");
		}
		string text = Path.Combine(_currentDirectory, _driverName);
		if (!Directory.Exists(text))
		{
			throw new Exception("Id:" + _driverName + ", 插件目录不存在");
		}
		HotPlugInfo hotPlugInfo = new HotPlugInfo
		{
			HotPlugId = _driverName,
			HotPlugName = _driverName,
			Category = _driverType,
			Version = _driverVersion,
			Description = _driverName,
			Dependencies = new List<DependencyInfo>
			{
				new DependencyInfo
				{
					HotPlugId = string.Empty,
					HotPlugName = string.Empty
				}
			}
		};
		Profile profile = new Profile();
		profile.HotPlugs = new HotPlugInfo[1] { hotPlugInfo };
		Profile profile2 = profile;
		list.Add(new DirectoryHotPlugInfo(hotPlugInfo, text));
		IEnumerable<string> enumerable = from o in profile2.HotPlugs
			group o by o.HotPlugId into g
			where g.Count() > 1
			select g.Key;
		if (enumerable.Any())
		{
			throw new Exception("插件ID不能重复:" + string.Join(',', enumerable));
		}
		IEnumerable<string> enumerable2 = from o in profile2.HotPlugs
			group o by o.HotPlugName into g
			where g.Count() > 1
			select g.Key;
		if (enumerable2.Any())
		{
			throw new Exception("插件名称不能重复:" + string.Join(',', enumerable2));
		}
		PackageType = Options.PackageType;
		DirectoryPath = Options.DirectoryPath;
		Profile = profile2;
		DirectoryHotPlugInfos = list;
		PackageBuilder.CompressionFileName = $"CMS.HotPlugs_SYC_{_driverName}_V{_driverVersion}.cmsplugs";
		return this;
	}
}
