using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CMS.HotPlug.Core.Models;

namespace CMS.HotPlug.Core.Builders;

public class DesktopPackageBuilder : PackageBuilder
{
	private string _currentDirectory;

	private string _hotPlugId;

	private string _hotPlugName;

	private string _category;

	private string _version;

	private string _description;

	private string _hotPlugPath;

	public DesktopPackageBuilder(Action<PackageBuilderOptions> settings, string hotPlugId, string hotPlugName, string category, string version, string description, string hotPlugPath)
		: base(settings)
	{
		_currentDirectory = Directory.GetCurrentDirectory();
		_hotPlugId = hotPlugId;
		_hotPlugName = hotPlugName;
		_category = category;
		_version = version;
		_description = description;
		_hotPlugPath = hotPlugPath;
	}

	public override Package Build()
	{
		throw new NotImplementedException();
	}

	public override async Task<Package> BuildAsync()
	{
		List<DirectoryHotPlugInfo> list = new List<DirectoryHotPlugInfo>();
		if (string.IsNullOrWhiteSpace(_hotPlugId))
		{
			throw new Exception("插件ID不能为空");
		}
		if (string.IsNullOrWhiteSpace(_hotPlugName))
		{
			throw new Exception("Id:" + _hotPlugId + ", 插件名称不能为空");
		}
		if (string.IsNullOrWhiteSpace(_category))
		{
			throw new Exception("Id:" + _hotPlugId + ", 分类不能为空");
		}
		if (string.IsNullOrWhiteSpace(_version))
		{
			throw new Exception("Id:" + _hotPlugId + ", 版本不能为空");
		}
		string text = Path.Combine(_hotPlugPath, _hotPlugName);
		if (!Directory.Exists(text))
		{
			throw new Exception("Id:" + _hotPlugId + ", 插件目录不存在");
		}
		HotPlugInfo hotPlugInfo = new HotPlugInfo
		{
			HotPlugId = _hotPlugId,
			HotPlugName = _hotPlugName,
			Category = _category,
			Version = _version,
			Description = _description,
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
		DirectoryPath = _hotPlugPath;
		Profile = profile2;
		DirectoryHotPlugInfos = list;
		PackageBuilder.CompressionFileName = $"CMS.HotPlugs_SYC_{_hotPlugName}_V{_version}.cmsplugs";
		return this;
	}
}
