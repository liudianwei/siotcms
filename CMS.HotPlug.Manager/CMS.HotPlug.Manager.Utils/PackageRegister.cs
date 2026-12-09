using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.HotPlug.Core;
using CMS.HotPlug.Core.Enum;
using CMS.HotPlug.Core.Models;
using CMS.HotPlug.Manager.Models;

namespace CMS.HotPlug.Manager.Utils;

internal class PackageRegister
{
	private readonly Package _package;

	private readonly string _rootPath;

	public PackageRegister(Package package, string rootPath)
	{
		_package = package;
		_rootPath = rootPath;
	}

	public void Remove(UninstallResult uninstallResult)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (uninstallResult.Results == null)
		{
			return;
		}
		Registry val = _package.Registry ?? new Registry();
		List<RegistryHotPlugInfo> list = val.RegistryInfos?.ToList() ?? new List<RegistryHotPlugInfo>();
		foreach (HotPlugUninstallResult result in uninstallResult.Results)
		{
			RegistryHotPlugInfo val2 = list.FirstOrDefault((RegistryHotPlugInfo o) => ((HotPlugInfo)result).HotPlugId?.Equals(((HotPlugInfo)o).HotPlugId) ?? false);
			if (val2 != null)
			{
				list.Remove(val2);
			}
		}
		val.RegistryInfos = list;
		Calibrate(val);
		byte[] bytes = JsonSerializer.SerializeToUtf8Bytes<Registry>(val, PackageBuilder.writtenJsonSerializerOptions);
		File.WriteAllBytes(_package.RegistryFullName, bytes);
		DeleteFileFullName(uninstallResult);
	}

	public void Switch(BlockResult blockResult, bool enable)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (blockResult.Results == null)
		{
			return;
		}
		Registry val = _package.Registry ?? new Registry();
		List<RegistryHotPlugInfo> list = val.RegistryInfos?.ToList() ?? new List<RegistryHotPlugInfo>();
		foreach (HotPlugBlockResult result in blockResult.Results)
		{
			RegistryHotPlugInfo val2 = list.FirstOrDefault((RegistryHotPlugInfo o) => ((HotPlugInfo)result).HotPlugId?.Equals(((HotPlugInfo)o).HotPlugId) ?? false);
			if (val2 != null)
			{
				val2.HotPlugStatus = (HotPlugStatus)(!enable ? 1 : 0);
				val2.HotPlugStatusMsg = val2.HotPlugStatus.ToString();
			}
		}
		val.RegistryInfos = list;
		Calibrate(val);
		byte[] bytes = JsonSerializer.SerializeToUtf8Bytes<Registry>(val, PackageBuilder.writtenJsonSerializerOptions);
		File.WriteAllBytes(_package.RegistryFullName, bytes);
		SwitchFileFullName(blockResult);
	}

	private void SwitchFileFullName(BlockResult blockResult)
	{
		if (blockResult.Results == null)
		{
			return;
		}
		foreach (HotPlugBlockResult result in blockResult.Results)
		{
			if (result.ResultDetails == null)
			{
				continue;
			}
			List<string> list = new List<string>();
			foreach (HotPlugDetailBlockResult resultDetail in result.ResultDetails)
			{
				if (resultDetail.IsSucceed && !string.IsNullOrWhiteSpace(resultDetail.DestFileFullName))
				{
					string relativePath = Path.GetRelativePath(_rootPath, resultDetail.DestFileFullName);
					list.Add(Path.Combine("AppPath", relativePath) ?? "");
				}
			}
			File.WriteAllLines(Path.Combine(_package.HotPlugFilePath, ((HotPlugInfo)result).HotPlugId), list);
		}
	}

	public async Task RegisterAsync(InstallResult installResult)
	{
		if (installResult.Results == null)
		{
			return;
		}
		Registry val = _package.Registry ?? new Registry();
		List<RegistryHotPlugInfo> list = val.RegistryInfos?.ToList() ?? new List<RegistryHotPlugInfo>();
		foreach (HotPlugInstallResult result in installResult.Results)
		{
			RegistryHotPlugInfo val2 = list.FirstOrDefault((RegistryHotPlugInfo o) => ((HotPlugInfo)result).HotPlugId?.Equals(((HotPlugInfo)o).HotPlugId) ?? false);
			if (val2 == null)
			{
				list.Add(new RegistryHotPlugInfo(new HotPlugInfo
				{
					HotPlugId = ((HotPlugInfo)result).HotPlugId,
					HotPlugName = ((HotPlugInfo)result).HotPlugName,
					Category = ((HotPlugInfo)result).Category,
					Description = ((HotPlugInfo)result).Description,
					Version = ((HotPlugInfo)result).Version,
					Dependencies = ((HotPlugInfo)result).Dependencies
				}, (HotPlugStatus?)((HotPlugStatus)0), (RegisterStatus?)((RegisterStatus)0), ((object)(HotPlugStatus)0/*cast due to constrained. prefix*/).ToString(), (DateTime?)DateTime.Now));
			}
			else
			{
				((HotPlugInfo)val2).HotPlugName = ((HotPlugInfo)result).HotPlugName;
				((HotPlugInfo)val2).Category = ((HotPlugInfo)result).Category;
				((HotPlugInfo)val2).Description = ((HotPlugInfo)result).Description;
				val2.RegisterStatus = (RegisterStatus)((string.Compare(((HotPlugInfo)result).Version, ((HotPlugInfo)val2).Version) < 0) ? 3 : 2);
				((HotPlugInfo)val2).Version = ((HotPlugInfo)result).Version;
				val2.HotPlugStatus = (HotPlugStatus)0;
				val2.HotPlugStatusMsg = val2.HotPlugStatus.ToString();
				((HotPlugInfo)val2).Dependencies = ((HotPlugInfo)result).Dependencies;
				val2.LastRegisterDateTime = DateTime.Now;
			}
		}
		val.RegistryInfos = list;
		Calibrate(val);
		byte[] bytes = JsonSerializer.SerializeToUtf8Bytes<Registry>(val, PackageBuilder.writtenJsonSerializerOptions);
		await File.WriteAllBytesAsync(_package.RegistryFullName, bytes);
		await RecordFileFullNameAsync(installResult);
	}

	public async Task RemoveAsync(UninstallResult uninstallResult)
	{
		if (uninstallResult.Results == null)
		{
			return;
		}
		Registry val = _package.Registry ?? new Registry();
		List<RegistryHotPlugInfo> list = val.RegistryInfos?.ToList() ?? new List<RegistryHotPlugInfo>();
		foreach (HotPlugUninstallResult result in uninstallResult.Results)
		{
			RegistryHotPlugInfo val2 = list.FirstOrDefault((RegistryHotPlugInfo o) => ((HotPlugInfo)result).HotPlugId?.Equals(((HotPlugInfo)o).HotPlugId) ?? false);
			if (val2 != null)
			{
				list.Remove(val2);
			}
		}
		val.RegistryInfos = list;
		Calibrate(val);
		byte[] bytes = JsonSerializer.SerializeToUtf8Bytes<Registry>(val, PackageBuilder.writtenJsonSerializerOptions);
		await File.WriteAllBytesAsync(_package.RegistryFullName, bytes);
		DeleteFileFullName(uninstallResult);
	}

	public async Task SwitchAsync(BlockResult blockResult, bool enable)
	{
		if (blockResult.Results == null)
		{
			return;
		}
		Registry val = _package.Registry ?? new Registry();
		List<RegistryHotPlugInfo> list = val.RegistryInfos?.ToList() ?? new List<RegistryHotPlugInfo>();
		foreach (HotPlugBlockResult result in blockResult.Results)
		{
			RegistryHotPlugInfo val2 = list.FirstOrDefault((RegistryHotPlugInfo o) => ((HotPlugInfo)result).HotPlugId?.Equals(((HotPlugInfo)o).HotPlugId) ?? false);
			if (val2 != null)
			{
				val2.HotPlugStatus = (HotPlugStatus)(!enable ? 1 : 0);
				val2.HotPlugStatusMsg = val2.HotPlugStatus.ToString();
			}
		}
		val.RegistryInfos = list;
		Calibrate(val);
		byte[] bytes = JsonSerializer.SerializeToUtf8Bytes<Registry>(val, PackageBuilder.writtenJsonSerializerOptions);
		await File.WriteAllBytesAsync(_package.RegistryFullName, bytes);
		await SwitchFileFullNameAsync(blockResult);
	}

	public async Task InvalidateAsync(InvalidateResult invalidateResult)
	{
		if (invalidateResult.Results == null)
		{
			return;
		}
		Registry val = _package.Registry ?? new Registry();
		List<RegistryHotPlugInfo> list = val.RegistryInfos?.ToList() ?? new List<RegistryHotPlugInfo>();
		foreach (HotPlugInvalidateResult result in invalidateResult.Results)
		{
			RegistryHotPlugInfo val2 = list.FirstOrDefault((RegistryHotPlugInfo o) => ((HotPlugInfo)o).HotPlugId == ((HotPlugInfo)result).HotPlugId);
			if (val2 != null)
			{
				val2.RegisterStatus = (RegisterStatus)1;
			}
		}
		val.RegistryInfos = list;
		byte[] bytes = JsonSerializer.SerializeToUtf8Bytes<Registry>(val, PackageBuilder.writtenJsonSerializerOptions);
		await File.WriteAllBytesAsync(_package.RegistryFullName, bytes);
	}

	public async Task RestoreInvalidateAsync(RestoreInvalidateResult restoreInvalidateResult)
	{
		if (restoreInvalidateResult.Results == null)
		{
			return;
		}
		Registry val = _package.Registry ?? new Registry();
		List<RegistryHotPlugInfo> list = val.RegistryInfos?.ToList() ?? new List<RegistryHotPlugInfo>();
		foreach (HotPlugRestoreInvalidateResult result in restoreInvalidateResult.Results)
		{
			RegistryHotPlugInfo val2 = list.FirstOrDefault((RegistryHotPlugInfo o) => ((HotPlugInfo)o).HotPlugId == ((HotPlugInfo)result).HotPlugId);
			if (val2 != null)
			{
				val2.RegisterStatus = result.PrevRegisterStatus;
			}
		}
		val.RegistryInfos = list;
		byte[] bytes = JsonSerializer.SerializeToUtf8Bytes<Registry>(val, PackageBuilder.writtenJsonSerializerOptions);
		await File.WriteAllBytesAsync(_package.RegistryFullName, bytes);
	}

	private async Task RecordFileFullNameAsync(InstallResult installResult)
	{
		if (installResult.Results == null)
		{
			return;
		}
		if (!Directory.Exists(_package.HotPlugFilePath))
		{
			Directory.CreateDirectory(_package.HotPlugFilePath);
		}
		foreach (HotPlugInstallResult result in installResult.Results)
		{
			if (result.ResultDetails == null)
			{
				continue;
			}
			string file = Path.Combine(_package.HotPlugFilePath, ((HotPlugInfo)result).HotPlugId);
			List<string> list = new List<string>();
			if (installResult.IsUpgrade && File.Exists(file))
			{
				list = (await File.ReadAllLinesAsync(file)).ToList();
			}
			foreach (HotPlugDetailInstallResult resultDetail in result.ResultDetails)
			{
				if (resultDetail.IsSucceed && !string.IsNullOrWhiteSpace(resultDetail.FileFullName))
				{
					string relativePath = Path.GetRelativePath(_rootPath, resultDetail.FileFullName);
					string item = Path.Combine("AppPath", relativePath) ?? "";
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
			await File.WriteAllLinesAsync(file, list);
		}
	}

	private void DeleteFileFullName(UninstallResult uninstallResult)
	{
		if (uninstallResult.Results == null)
		{
			return;
		}
		foreach (HotPlugUninstallResult result in uninstallResult.Results)
		{
			File.Delete(Path.Combine(_package.HotPlugFilePath, ((HotPlugInfo)result).HotPlugId));
		}
	}

	private async Task SwitchFileFullNameAsync(BlockResult blockResult)
	{
		if (blockResult.Results == null)
		{
			return;
		}
		foreach (HotPlugBlockResult result in blockResult.Results)
		{
			if (result.ResultDetails == null)
			{
				continue;
			}
			List<string> list = new List<string>();
			foreach (HotPlugDetailBlockResult resultDetail in result.ResultDetails)
			{
				if (resultDetail.IsSucceed && !string.IsNullOrWhiteSpace(resultDetail.DestFileFullName))
				{
					string relativePath = Path.GetRelativePath(_rootPath, resultDetail.DestFileFullName);
					list.Add(Path.Combine("AppPath", relativePath) ?? "");
				}
			}
			await File.WriteAllLinesAsync(Path.Combine(_package.HotPlugFilePath, ((HotPlugInfo)result).HotPlugId), list);
		}
	}

	private void Calibrate(Registry? registry, IEnumerable<string>? hotPlugIds = null)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Invalid comparison between Unknown and I4
		if (((registry != null) ? registry.RegistryInfos : null) == null || !registry.RegistryInfos.Any())
		{
			return;
		}
		IEnumerable<RegistryHotPlugInfo> enumerable = registry.RegistryInfos.Where((RegistryHotPlugInfo o) =>
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Invalid comparison between Unknown and I4
			return (int)o.HotPlugStatus.GetValueOrDefault() != 1;
		});
		IEnumerable<RegistryHotPlugInfo> enumerable2 = enumerable;
		if (hotPlugIds != null)
		{
			enumerable2 = enumerable2.Where((RegistryHotPlugInfo o) => hotPlugIds.Contains(((HotPlugInfo)o).HotPlugId));
		}
		foreach (RegistryHotPlugInfo item in enumerable2)
		{
			item.HotPlugStatus = (HotPlugStatus)0;
			item.HotPlugStatusMsg = item.HotPlugStatus.ToString();
		}
		foreach (RegistryHotPlugInfo item2 in enumerable2)
		{
			if ((int)item2.HotPlugStatus.GetValueOrDefault() == 2 || ((HotPlugInfo)item2).Dependencies == null || !((HotPlugInfo)item2).Dependencies.Any())
			{
				continue;
			}
			List<DependencyInfo> list = new List<DependencyInfo>();
			foreach (DependencyInfo dependency in ((HotPlugInfo)item2).Dependencies)
			{
				if (!string.IsNullOrWhiteSpace(dependency.HotPlugId) && enumerable.FirstOrDefault((RegistryHotPlugInfo o) => ((HotPlugInfo)o).HotPlugId == dependency.HotPlugId) == null)
				{
					list.Add(dependency);
				}
			}
			if (list.Any())
			{
				Abnormal(((HotPlugInfo)item2).HotPlugId, GeneAbnormalMsg(list.Select((DependencyInfo o) => (!string.IsNullOrWhiteSpace(o.HotPlugName)) ? o.HotPlugName : o.HotPlugId).ToArray()), enumerable);
			}
		}
	}

	private void Abnormal(string? hotPlugId, string? abnormalMsg, IEnumerable<RegistryHotPlugInfo> existHotPlugs, int iteration = 0)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		if (iteration > 10 || string.IsNullOrWhiteSpace(hotPlugId))
		{
			return;
		}
		RegistryHotPlugInfo hotPlug = existHotPlugs.FirstOrDefault((RegistryHotPlugInfo o) => ((HotPlugInfo)o).HotPlugId == hotPlugId);
		if (hotPlug == null || (int)hotPlug.HotPlugStatus.GetValueOrDefault() == 2)
		{
			return;
		}
		hotPlug.HotPlugStatus = (HotPlugStatus)2;
		hotPlug.HotPlugStatusMsg = $"{hotPlug.HotPlugStatus}：{abnormalMsg}";
		IEnumerable<RegistryHotPlugInfo> enumerable = existHotPlugs.Where((RegistryHotPlugInfo o) => ((HotPlugInfo)o).Dependencies?.Select((DependencyInfo val) => val.HotPlugId).Contains(((HotPlugInfo)hotPlug).HotPlugId) ?? false);
		if (!enumerable.Any())
		{
			return;
		}
		foreach (RegistryHotPlugInfo item in enumerable)
		{
			Abnormal(((HotPlugInfo)item).HotPlugId, GeneAbnormalMsg(((HotPlugInfo)hotPlug).HotPlugName), existHotPlugs, iteration + 1);
		}
	}

	private string GeneAbnormalMsg(params string?[] hotPlugNames)
	{
		return "缺失" + string.Join('，', hotPlugNames);
	}
}
