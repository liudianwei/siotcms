using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.HotPlug.Core;
using CMS.HotPlug.Core.Builders;
using CMS.HotPlug.Core.Enum;
using CMS.HotPlug.Core.Models;
using CMS.HotPlug.Core.Utils;
using CMS.HotPlug.Manager.Models;
using CMS.HotPlug.Manager.Utils;

namespace CMS.HotPlug.Manager;

public class HotPlugManager : IHotPlugManagerAsync, IHotPlugManager
{
	protected HotPlugManagerOptions _options;

	protected Package? _package;

	private readonly HotPlugManager? _parentManager;

	public HotPlugManager? ZipManager { get; set; }

	private HotPlugManager(HotPlugManagerOptions options, Package? package, HotPlugManager? parentManager)
	{
		_options = options;
		_package = package;
		_parentManager = parentManager;
	}

	public static IHotPlugManager Create(Action<HotPlugManagerOptions>? settings = null)
	{
		HotPlugManagerOptions hotPlugManagerOptions = new HotPlugManagerOptions((PackageType)2);
		settings?.Invoke(hotPlugManagerOptions);
		HotPlugManagerOptions hotPlugManagerOptions2 = new HotPlugManagerOptions((PackageType)1, hotPlugManagerOptions);
		Package package = (string.IsNullOrWhiteSpace(hotPlugManagerOptions.AppPath) ? null : BuildPackage(hotPlugManagerOptions));
		HotPlugManager hotPlugManager = new HotPlugManager(hotPlugManagerOptions, package, null);
		if (!string.IsNullOrWhiteSpace(hotPlugManagerOptions.PackagePath))
		{
			Package package2 = BuildPackage(hotPlugManagerOptions2);
			HotPlugManager zipManager = new HotPlugManager(hotPlugManagerOptions2, package2, hotPlugManager);
			hotPlugManager.ZipManager = zipManager;
		}
		return hotPlugManager;
	}

	public void AppointZipManager(string packagePath)
	{
		_options.PackagePath = packagePath;
		HotPlugManagerOptions hotPlugManagerOptions = new HotPlugManagerOptions((PackageType)1, _options);
		Package package = BuildPackage(hotPlugManagerOptions);
		HotPlugManager zipManager = new HotPlugManager(hotPlugManagerOptions, package, this);
		ZipManager = zipManager;
	}

	public void AppointZipPatchManager(string packagePath)
	{
		_options.PackagePath = packagePath;
		HotPlugManagerOptions hotPlugManagerOptions = new HotPlugManagerOptions((PackageType)3, _options);
		Package package = BuildPackage(hotPlugManagerOptions);
		HotPlugManager zipManager = new HotPlugManager(hotPlugManagerOptions, package, this);
		ZipManager = zipManager;
	}

	public UninstallResult UninstallHotPlugs(IEnumerable<string> hotPlugIds)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)_options.PackageType != 2)
		{
			throw new Exception("不支持当前插件包提供类型");
		}
		if (_package == null)
		{
			return new UninstallResult();
		}
		UninstallResult uninstallResult = new PackageInstaller(_package, _options.AppPath ?? Environment.CurrentDirectory).Unistall(hotPlugIds);
		new PackageRegister(_package, _options.AppPath ?? Environment.CurrentDirectory).Remove(uninstallResult);
		ReBuildPackage();
		return uninstallResult;
	}

	public ExportResult Export(IEnumerable<string> hotPlugIds, string path)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)_options.PackageType != 2)
		{
			throw new Exception("不支持当前插件包提供类型");
		}
		if (_package == null)
		{
			return new ExportResult();
		}
		return new PackageExporter(_package).Export(hotPlugIds, path);
	}

	public BlockResult Switch(IEnumerable<string> hotPlugIds, bool enable)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)_options.PackageType != 2)
		{
			throw new Exception("不支持当前插件包提供类型");
		}
		if (_package == null)
		{
			return new BlockResult();
		}
		BlockResult blockResult = new PackageBlocker(_package).Switch(hotPlugIds, enable);
		new PackageRegister(_package, _options.AppPath ?? Environment.CurrentDirectory).Switch(blockResult, enable);
		ReBuildPackage();
		return blockResult;
	}

	private static Package BuildPackage(HotPlugManagerOptions setting)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected I4, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		PackageType packageType = setting.PackageType;
		return ((int)packageType - 1) switch
		{
			0 => ((PackageBuilder)new ZipPackageBuilder((Action<PackageBuilderOptions>)((PackageBuilderOptions options) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				options.PackageType = setting.PackageType;
				options.ZipPackagePath = setting.PackagePath;
			}))).Build(), 
			2 => ((PackageBuilder)new ZipPatchPackageBuilder((Action<PackageBuilderOptions>)((PackageBuilderOptions options) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				options.PackageType = setting.PackageType;
				options.ZipPackagePath = setting.PackagePath;
				options.RegistryPath = setting.AppPath;
			}))).Build(), 
			1 => ((PackageBuilder)new RegistryPackageBuilder((Action<PackageBuilderOptions>)((PackageBuilderOptions options) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				options.PackageType = setting.PackageType;
				options.RegistryPath = setting.AppPath;
			}))).Build(), 
			_ => throw new Exception("不支持当前插件包提供类型"), 
		};
	}

	private void ReBuildPackage()
	{
		_package = BuildPackage(_options);
		if (_parentManager != null)
		{
			_parentManager._package = BuildPackage(_parentManager._options);
		}
		if (ZipManager != null)
		{
			ZipManager._package = BuildPackage(ZipManager._options);
		}
	}

	public static async Task<IHotPlugManagerAsync> CreateAsync(Action<HotPlugManagerOptions>? settings = null)
	{
		HotPlugManagerOptions options = new HotPlugManagerOptions((PackageType)2);
		settings?.Invoke(options);
		HotPlugManagerOptions subOptions = new HotPlugManagerOptions((PackageType)1, options);
		Package val = ((!string.IsNullOrWhiteSpace(options.AppPath)) ? (await BuildPackageAsync(options)) : null);
		Package package = val;
		HotPlugManager manager = new HotPlugManager(options, package, null);
		if (!string.IsNullOrWhiteSpace(options.PackagePath))
		{
			HotPlugManager zipManager = new HotPlugManager(subOptions, await BuildPackageAsync(subOptions), manager);
			manager.ZipManager = zipManager;
		}
		return manager;
	}

	public async Task AppointZipManagerAsync(string packagePath)
	{
		_options.PackagePath = packagePath;
		HotPlugManagerOptions subOptions = new HotPlugManagerOptions((PackageType)1, _options);
		HotPlugManager zipManager = new HotPlugManager(subOptions, await BuildPackageAsync(subOptions), this);
		ZipManager = zipManager;
	}

	public async Task<UninstallResult> UninstallHotPlugsAsync(IEnumerable<string> hotPlugIds)
	{
		if ((int)_options.PackageType != 2)
		{
			throw new Exception("不支持当前插件包提供类型");
		}
		if (_package == null)
		{
			return new UninstallResult();
		}
		UninstallResult uninstallResult = new PackageInstaller(_package, _options.AppPath ?? Environment.CurrentDirectory).Unistall(hotPlugIds);
		await new PackageRegister(_package, _options.AppPath ?? Environment.CurrentDirectory).RemoveAsync(uninstallResult);
		await ReBuildPackageAsync();
		return uninstallResult;
	}

	public Task<ExportResult> ExportAsync(IEnumerable<string> hotPlugIds, string path)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)_options.PackageType != 2)
		{
			throw new Exception("不支持当前插件包提供类型");
		}
		if (_package == null)
		{
			return Task.FromResult(new ExportResult());
		}
		return new PackageExporter(_package).ExportAsync(hotPlugIds, path);
	}

	public async Task<BlockResult> SwitchAsync(IEnumerable<string> hotPlugIds, bool enable)
	{
		if ((int)_options.PackageType != 2)
		{
			throw new Exception("不支持当前插件包提供类型");
		}
		if (_package == null)
		{
			return new BlockResult();
		}
		BlockResult blockResult = new PackageBlocker(_package).Switch(hotPlugIds, enable);
		await new PackageRegister(_package, _options.AppPath ?? Environment.CurrentDirectory).SwitchAsync(blockResult, enable);
		await ReBuildPackageAsync();
		return blockResult;
	}

	private static Task<Package> BuildPackageAsync(HotPlugManagerOptions setting)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected I4, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		PackageType packageType = setting.PackageType;
		return ((int)packageType - 1) switch
		{
			0 => ((PackageBuilder)new ZipPackageBuilder((Action<PackageBuilderOptions>)((PackageBuilderOptions options) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				options.PackageType = setting.PackageType;
				options.ZipPackagePath = setting.PackagePath;
			}))).BuildAsync(), 
			2 => ((PackageBuilder)new ZipPatchPackageBuilder((Action<PackageBuilderOptions>)((PackageBuilderOptions options) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				options.PackageType = setting.PackageType;
				options.ZipPackagePath = setting.PackagePath;
			}))).BuildAsync(), 
			1 => ((PackageBuilder)new RegistryPackageBuilder((Action<PackageBuilderOptions>)((PackageBuilderOptions options) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				options.PackageType = setting.PackageType;
				options.RegistryPath = setting.AppPath;
			}))).BuildAsync(), 
			_ => throw new Exception("不支持当前插件包提供类型"), 
		};
	}

	private async Task ReBuildPackageAsync()
	{
		_package = await BuildPackageAsync(_options);
		if (_parentManager != null)
		{
			HotPlugManager parentManager = _parentManager;
			parentManager._package = await BuildPackageAsync(_parentManager._options);
		}
		if (ZipManager != null)
		{
			HotPlugManager parentManager = ZipManager;
			parentManager._package = await BuildPackageAsync(ZipManager._options);
		}
	}

	private async Task<InvalidateResult> PrevInstallHotPlugsAsync(IEnumerable<string> hotPlugIds)
	{
		if ((int)_options.PackageType != 2)
		{
			throw new Exception("不支持当前插件包提供类型");
		}
		if (_package == null)
		{
			return new InvalidateResult();
		}
		InvalidateResult invalidResult = new PackageInstaller(_package, _options.AppPath ?? Environment.CurrentDirectory).Invalidate(hotPlugIds);
		await new PackageRegister(_package, _options.AppPath ?? Environment.CurrentDirectory).InvalidateAsync(invalidResult);
		return invalidResult;
	}

	private async Task<RestoreInvalidateResult> CancelInstallHotPlugAsync(InvalidateResult invalidateResult, InstallResult? installResult = null)
	{
		if ((int)_options.PackageType != 2)
		{
			throw new Exception("不支持当前插件包提供类型");
		}
		if (_package == null)
		{
			return new RestoreInvalidateResult();
		}
		RestoreInvalidateResult restoreValidateResult = new PackageInstaller(_package, _options.AppPath ?? Environment.CurrentDirectory).RestoreInvalidate(invalidateResult, installResult);
		await new PackageRegister(_package, _options.AppPath ?? Environment.CurrentDirectory).RestoreInvalidateAsync(restoreValidateResult);
		return restoreValidateResult;
	}

	private async Task<DeleteInvalidateResult> AfterInstallHotPlugAsync(InvalidateResult invalidateResult, InstallResult installResult)
	{
		if ((int)_options.PackageType != 2)
		{
			throw new Exception("不支持当前插件包提供类型");
		}
		if (_package == null)
		{
			return new DeleteInvalidateResult();
		}
		DeleteInvalidateResult deleteValidateResult = new PackageInstaller(_package, _options.AppPath ?? Environment.CurrentDirectory).DeleteInvalidate(invalidateResult);
		await new PackageRegister(_package, _options.AppPath ?? Environment.CurrentDirectory).RegisterAsync(installResult);
		return deleteValidateResult;
	}

	private async Task<InvalidateResult> PrevUpgradeHotPlugsAsync(string hostPluginId, IEnumerable<string> fileNames)
	{
		if ((int)_options.PackageType != 2)
		{
			throw new Exception("不支持当前插件包提供类型");
		}
		if (_package == null)
		{
			return new InvalidateResult();
		}
		InvalidateResult invalidResult = new PackageInstaller(_package, _options.AppPath ?? Environment.CurrentDirectory).Invalidate(hostPluginId, fileNames);
		await new PackageRegister(_package, _options.AppPath ?? Environment.CurrentDirectory).InvalidateAsync(invalidResult);
		return invalidResult;
	}

	private Task<RestoreInvalidateResult> CancelUpgradeHotPlugAsync(InvalidateResult invalidateResult, InstallResult? installResult = null)
	{
		return CancelInstallHotPlugAsync(invalidateResult, installResult);
	}

	private Task<DeleteInvalidateResult> AfterUpgradeHotPlugAsync(InvalidateResult invalidateResult, InstallResult installResult)
	{
		return AfterUpgradeHotPlugAsync(invalidateResult, installResult);
	}

	public IEnumerable<RegistryHotPlugInfo> GetHotPlugInfos()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected I4, but got Unknown
		if (_package == null)
		{
			return Enumerable.Empty<RegistryHotPlugInfo>();
		}
		PackageType packageType = _options.PackageType;
		return ((int)packageType - 1) switch
		{
			0 => new PackageReader(_package).GetZipPackageHotPlugInfos().Select((Func<ZipPackageHotPlugInfo, RegistryHotPlugInfo>)((ZipPackageHotPlugInfo o) =>
			{
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Expected Obj, but got Unknown
				return new RegistryHotPlugInfo((HotPlugInfo)(object)o, (HotPlugStatus?)null, (RegisterStatus?)null, (string)null, (DateTime?)null);
			})), 
			2 => new PackageReader(_package).GetZipPackageHotPlugInfos().Select((Func<ZipPackageHotPlugInfo, RegistryHotPlugInfo>)((ZipPackageHotPlugInfo o) =>
			{
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Expected Obj, but got Unknown
				return new RegistryHotPlugInfo((HotPlugInfo)(object)o, (HotPlugStatus?)null, (RegisterStatus?)null, (string)null, (DateTime?)null);
			})), 
			1 => new PackageReader(_package).GetRegistryHotPlugInfos(), 
			_ => throw new Exception("不支持当前插件包提供类型"), 
		};
	}

	public Task<InstallResult> InstallHotPlugs(IEnumerable<string> hotPlugIds, Action<Progress>? progressChanged, CancellationToken cancellationToken = default(CancellationToken))
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		if ((int)_options.PackageType != 1)
		{
			throw new Exception("不支持当前插件包提供类型");
		}
		if (_package == null || _parentManager == null || _parentManager._package == null)
		{
			return Task.FromResult(new InstallResult());
		}
		return Task.Run(async () =>
		{
			Progress progress = new Progress
			{
				Description = "请稍等, 正在准备安装..."
			};
			progressChanged?.Invoke(progress);
			InvalidateResult invalidateResult = await _parentManager.PrevInstallHotPlugsAsync(hotPlugIds);
			await ReBuildPackageAsync();
			if (cancellationToken.IsCancellationRequested)
			{
				await _parentManager.CancelInstallHotPlugAsync(invalidateResult);
				progress.Description = "已取消安装";
				progressChanged?.Invoke(progress);
				return new InstallResult
				{
					CancelInstallation = true
				};
			}
			InstallResult installResult = new PackageInstaller(_package, _options.AppPath ?? Environment.CurrentDirectory).Install(hotPlugIds, progressChanged, cancellationToken, ref progress);
			if (installResult.CancelInstallation)
			{
				progress.Description = "正在取消安装";
				progressChanged?.Invoke(progress);
				await _parentManager.CancelInstallHotPlugAsync(invalidateResult, installResult);
				await ReBuildPackageAsync();
				progress.Description = "已取消安装";
				progressChanged?.Invoke(progress);
			}
			else
			{
				progress.Description = "安装完成, 正在清理旧版本";
				progressChanged?.Invoke(progress);
				await _parentManager.AfterInstallHotPlugAsync(invalidateResult, installResult);
				await ReBuildPackageAsync();
				progress.Description = "安装成功";
				progressChanged?.Invoke(progress);
			}
			return installResult;
		}, cancellationToken);
	}

	public Task<InstallResult> UpgradeHotPlugs(string hotPlugId, Action<Progress>? progressChanged, CancellationToken cancellationToken = default(CancellationToken))
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		if ((int)_options.PackageType != 3)
		{
			throw new Exception("不支持当前插件包提供类型");
		}
		if (_package == null || _parentManager == null || _parentManager._package == null)
		{
			return Task.FromResult(new InstallResult());
		}
		Registry registry = _parentManager._package.Registry;
		RegistryHotPlugInfo registryInfo = ((registry == null) ? null : registry.RegistryInfos?.FirstOrDefault((RegistryHotPlugInfo e) => ((HotPlugInfo)e).HotPlugId == hotPlugId));
		if (registryInfo == null)
		{
			return Task.FromResult(new InstallResult());
		}
		return Task.Run(async () =>
		{
			Progress progress = new Progress
			{
				Description = "请稍等, 正在准备升级..."
			};
			progressChanged?.Invoke(progress);
			using ZipArchive archive = ZipFile.OpenRead(_package.PackagePath);
			List<ZipArchiveEntry> source = archive.Entries.Where((ZipArchiveEntry e) => (e.ExternalAttributes & 0xFF) != FileAttributes.Directory.GetHashCode()).ToList();
			InvalidateResult invalidateResult = await _parentManager.PrevUpgradeHotPlugsAsync(hotPlugId, source.Select((ZipArchiveEntry e) => e.FullName).ToList());
			await ReBuildPackageAsync();
			if (cancellationToken.IsCancellationRequested)
			{
				await _parentManager.CancelUpgradeHotPlugAsync(invalidateResult);
				progress.Description = "已取消升级";
				progressChanged?.Invoke(progress);
				return new InstallResult
				{
					CancelInstallation = true
				};
			}
			InstallResult installResult = new PackageInstaller(_package, _options.AppPath ?? Environment.CurrentDirectory).Upgrade(registryInfo, progressChanged, cancellationToken, ref progress);
			if (installResult.CancelInstallation)
			{
				progress.Description = "正在取消升级";
				progressChanged?.Invoke(progress);
				await _parentManager.CancelUpgradeHotPlugAsync(invalidateResult, installResult);
				await ReBuildPackageAsync();
				progress.Description = "已取消升级";
				progressChanged?.Invoke(progress);
			}
			else
			{
				progress.Description = "升级完成, 正在更新版本信息";
				progressChanged?.Invoke(progress);
				HotPlugInstallResult hotPlugInstallResult = installResult.Results.First();
				string text = UpgradeHelper.AnalyseVersionFromFile(Path.GetFileNameWithoutExtension(_package.PackagePath), true);
				progress.Description = "更新版本号：" + ((HotPlugInfo)hotPlugInstallResult).Version + "->" + text;
				progressChanged?.Invoke(progress);
				((HotPlugInfo)hotPlugInstallResult).Version = text;
				await _parentManager.AfterInstallHotPlugAsync(invalidateResult, installResult);
				await ReBuildPackageAsync();
				progress.Description = "升级成功";
				progressChanged?.Invoke(progress);
			}
			return installResult;
		}, cancellationToken);
	}
}
