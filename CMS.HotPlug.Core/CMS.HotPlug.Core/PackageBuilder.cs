using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Threading.Tasks;
using CMS.HotPlug.Core.Models;
using CMS.HotPlug.Core.Models.Siot;

namespace CMS.HotPlug.Core;

public abstract class PackageBuilder : Package
{
	public const string PROFILE_NAME = "hotplugsprofile.json";

	public const string REGISTRY_NAME = "hotplugsregistry.json";

	public const string HOTPLUG_FILE_PATH = "hotplugs";

	public const string HOTPLUG_FILE_PATH_PREFIX = "AppPath";

	public const string BLOCK_SUFFIX = ".cmsblock";

	public const string INVALID_SUFFIX = ".cmsinvalid";

	public const string UPGRADE_FOLDER = "plugins";

	public static readonly JsonSerializerOptions writtenJsonSerializerOptions = new JsonSerializerOptions
	{
		Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
		WriteIndented = true
	};

	public PackageBuilderOptions Options { get; protected set; }

	public static string CompressionFileName { get; set; } = "CMS.HotPlugs_" + DateTime.Now.ToString("yyyyMMddHHmm") + ".cmsplugs";

	public PackageBuilder(Action<PackageBuilderOptions> settings)
	{
		PackageBuilderOptions packageBuilderOptions = new PackageBuilderOptions();
		settings(packageBuilderOptions);
		Options = packageBuilderOptions;
	}

	public async Task<string> GenerateProfileAsync(bool withSiot = false)
	{
		if (string.IsNullOrWhiteSpace(Options.DirectoryPath))
		{
			throw new Exception("未配置目录路径");
		}
		if (!Directory.Exists(Options.DirectoryPath))
		{
			throw new Exception("目录路径不存在");
		}
		string profilePath = Path.Combine(Options.DirectoryPath, "hotplugsprofile.json");
		if (File.Exists(profilePath))
		{
			throw new Exception("配置文件已存在");
		}
		List<HotPlugInfo> list = new List<HotPlugInfo>();
		int num = 0;
		string[] directories = Directory.GetDirectories(Options.DirectoryPath);
		for (int i = 0; i < directories.Length; i++)
		{
			string name = new DirectoryInfo(directories[i]).Name;
			HotPlugInfo hotPlugInfo = new HotPlugInfo
			{
				HotPlugId = name + "_" + (++num).ToString().PadLeft(5, '0'),
				HotPlugName = name,
				Category = "待分类",
				Description = string.Empty,
				Version = "v1.0.0"
			};
			IEnumerable<DependencyInfo> dependencies;
			if (num != 1)
			{
				dependencies = Enumerable.Empty<DependencyInfo>();
			}
			else
			{
				IEnumerable<DependencyInfo> enumerable = new List<DependencyInfo>
				{
					new DependencyInfo
					{
						HotPlugId = string.Empty,
						HotPlugName = string.Empty
					}
				};
				dependencies = enumerable;
			}
			hotPlugInfo.Dependencies = dependencies;
			list.Add(hotPlugInfo);
		}
		if (!list.Any())
		{
			list.Add(new HotPlugInfo
			{
				HotPlugId = "插件Id",
				HotPlugName = "插件名称",
				Category = "插件分类",
				Description = "插件描述",
				Version = "插件版本",
				Dependencies = new List<DependencyInfo>
				{
					new DependencyInfo
					{
						HotPlugId = string.Empty,
						HotPlugName = string.Empty
					}
				}
			});
		}
		if (withSiot)
		{
			string fileName = Path.GetFileName(Directory.GetFiles(Options.DirectoryPath, "*.zip", new EnumerationOptions
			{
				MatchCasing = MatchCasing.CaseInsensitive
			}).FirstOrDefault() ?? "siot压缩包.zip");
			SiotProfile siotProfile = new SiotProfile();
			siotProfile.HotPlugs = list.ToArray();
			siotProfile.Siot = new SiotConfig
			{
				ZipPackages = new string[1] { fileName },
				ZipPluginInfo = new SiotConfigZipPluginInfo
				{
					InfoFileName = "*_Plugin_Info.json",
					PluginNameNode = "pluginName",
					PluginVersionNode = "pluginVersion",
					PluginTypeNode = "pluginType"
				},
				CmsRefPath = Path.Combine("plugins", "cms.plugin.variable", "protocols"),
				SiotRefPath = Path.Combine("ref-bin", "siot"),
				SiotZipRefPath = Path.Combine("ref-bin", "siot", "plugin_zip")
			};
			byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(siotProfile, new JsonSerializerOptions
			{
				Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
				WriteIndented = true
			});
			await File.WriteAllBytesAsync(profilePath, bytes);
			return profilePath;
		}
		byte[] bytes2 = JsonSerializer.SerializeToUtf8Bytes(new Profile
		{
			HotPlugs = list.ToArray()
		}, new JsonSerializerOptions
		{
			Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
			WriteIndented = true
		});
		await File.WriteAllBytesAsync(profilePath, bytes2);
		return profilePath;
	}

	public abstract Task<Package> BuildAsync();

	public abstract Package Build();
}
