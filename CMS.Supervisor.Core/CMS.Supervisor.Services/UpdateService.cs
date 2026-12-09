using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;
using Ao.Lang.Runtime;
using CMS.Supervisor.Models;
using CMS.Supervisor.Models.Consts;
using CMS.Supervisor.Models.OnlineUpdate;
using CMS.Supervisor.RemoteServices.Dtos;
using CMS.Supervisor.RemoteServices.Interfaces;
using CMS.Supervisor.Utils;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CMS.Supervisor.Services;

public class UpdateService
{
	private readonly struct DecompressReport(int totalCount, int processCount)
	{
		public readonly int TotalCount = totalCount;

		public readonly int ProcessCount = processCount;
	}

	private readonly struct InstallReport(int totalCount, int processCount)
	{
		public readonly int TotalCount = totalCount;

		public readonly int ProcessCount = processCount;
	}

	public readonly struct HttpDownloadInfo(long total, long current)
	{
		public long Total { get; } = total;

		public long Current { get; } = current;

		public double Rate
		{
			get
			{
				if (Total == 0L)
				{
					return 0.0;
				}
				return (double)Current / (double)Total * 100.0;
			}
		}
	}

	private readonly IOperationRemoteService _operationRemoteService;

	private readonly IConfiguration _configuration;

	private readonly ILogger _logger;

	public UpdateService(IOperationRemoteService operationRemoteService, IConfiguration configuration, ILogger<UpdateService> logger)
	{
		_operationRemoteService = operationRemoteService;
		_configuration = configuration;
		_logger = logger;
	}

	public async Task<UpdateCheckResult> GetAsync()
	{
		AppType appType = ((_configuration["Mode"] == "0" || _configuration["Mode"] == "1") ? AppType.CmsEditor : AppType.CmsVersion);
		string json = FileUtilHelper.FileToString(Path.Combine(AppContext.BaseDirectory, "UpdateInfo.json"), Encoding.UTF8);
		UpdateInfo updateInfo = JsonSerializer.Deserialize<UpdateInfo>(json);
		VersionInfo versionInfo = VersionHelper.GetBuildVersionFromJson();
		VersionType versionType = ((!(versionInfo?.Stable ?? false)) ? VersionType.Regular : VersionType.Stable);
		List<OnlineUpdateResDto> versionItems = await _operationRemoteService.GetListBySequence(appType, versionType, versionInfo?.FileVersion, -1L);
		bool result = true;
		if (versionItems.Count == 0)
		{
			List<OnlineUpdateResDto> list = await _operationRemoteService.GetListBySequence(appType, versionType, versionInfo?.FileVersion, updateInfo?.PatchSequence ?? 0);
			if ((list != null && list.Count == 0) || updateInfo?.SkipPatchSequence == list?.MaxBy((OnlineUpdateResDto a) => a.PatchSequence)?.PatchSequence)
			{
				result = false;
			}
		}
		else if (updateInfo?.SkipVersionSequence == versionItems?.MaxBy((OnlineUpdateResDto a) => a.VersionSequence)?.VersionSequence)
		{
			result = false;
		}
		return new UpdateCheckResult(result, appType, versionInfo, versionItems, versionItems == null || versionItems.Count != 0);
	}

	public async Task<bool> IsNeedUpdate()
	{
		return (await GetAsync()).HasUpdate;
	}

	public async Task SkipVersion(List<OnlineUpdateResDto> updateItems)
	{
		await Task.CompletedTask;
		string filePath = Path.Combine(AppConst.TargetAppPath, "UpdateInfo.json");
		string text = "版本";
		string json = FileUtilHelper.FileToString(filePath, Encoding.UTF8);
		UpdateInfo updateInfo = JsonSerializer.Deserialize<UpdateInfo>(json);
		if (updateInfo != null)
		{
			new OnlineUpdateResDto();
			if (text == "补丁")
			{
				OnlineUpdateResDto onlineUpdateResDto = updateItems.MaxBy((OnlineUpdateResDto a) => a.PatchSequence);
				updateInfo.SkipPatchSequence = onlineUpdateResDto.PatchSequence;
			}
			else
			{
				OnlineUpdateResDto onlineUpdateResDto = updateItems.FirstOrDefault();
				updateInfo.SkipVersionSequence = onlineUpdateResDto.VersionSequence;
			}
			json = JsonSerializer.Serialize(updateInfo);
			_logger.LogInformation("跳过该版本：" + json);
			FileUtilHelper.WriteText(filePath, json);
		}
		SwitchProcess();
	}

	public void SwitchProcess()
	{
		Process.Start(Path.Combine(AppConst.TargetAppPath, "CMS.Supervisor.exe"), "--updatorStart");
		ShareMemory.SetClose(close: false);
		Process.GetCurrentProcess().Kill();
	}

	public async Task<UpdateInfoDto> GetUpdatInfo()
	{
		UpdateInfoDto updateInfoDto = new UpdateInfoDto();
		try
		{
			AppType _appType = ((_configuration["Mode"] == "0" || _configuration["Mode"] == "1") ? AppType.CmsEditor : AppType.CmsVersion);
			string fullPath = Path.GetFullPath(Path.Combine(AppConst.TargetAppPath, "version.json"));
			VersionInfo versionInfo = JsonSerializer.Deserialize<VersionInfo>(FileUtilHelper.FileToString(fullPath, Encoding.UTF8));
			VersionType versionType = ((!(versionInfo?.Stable ?? false)) ? VersionType.Regular : VersionType.Stable);
			updateInfoDto.VersionInfo = versionInfo?.ProductVersion ?? string.Empty;
			List<OnlineUpdateResDto> list = await _operationRemoteService.GetListBySequence(_appType, versionType, versionInfo?.FileVersion, -1L);
			if (list.Count == 0)
			{
				UpdateInfo updateInfo = JsonSerializer.Deserialize<UpdateInfo>(FileUtilHelper.FileToString(Path.Combine(AppConst.TargetAppPath, "UpdateInfo.json"), Encoding.UTF8));
				(string, List<OnlineUpdateResDto>) tuple = ResolveContent(versionInfo, await _operationRemoteService.GetListBySequence(_appType, versionType, versionInfo?.FileVersion, updateInfo?.PatchSequence ?? 0), 2);
				updateInfoDto.UpdateContent = tuple.Item1;
				updateInfoDto.UpdateType = "补丁";
				updateInfoDto.UpdateItems = tuple.Item2;
			}
			else
			{
				(string, List<OnlineUpdateResDto>) tuple2 = ResolveContent(versionInfo, list, 1);
				updateInfoDto.UpdateContent = tuple2.Item1;
				updateInfoDto.UpdateType = "版本";
				updateInfoDto.UpdateItems = tuple2.Item2;
			}
		}
		catch (Exception ex)
		{
			_logger.LogError("获取更新信息出错", ex.ToString());
		}
		return updateInfoDto;
	}

	private (string UpdateContent, List<OnlineUpdateResDto> UpdateItems) ResolveContent(VersionInfo? versionInfo, List<OnlineUpdateResDto> updateItems, int type)
	{
		string text = string.Empty;
		updateItems = updateItems.OrderByDescending((OnlineUpdateResDto a) => a.VersionSequence).ToList();
		updateItems.FirstOrDefault();
		foreach (OnlineUpdateResDto updateItem in updateItems)
		{
			string empty = string.Empty;
			empty = ((type != 1) ? (updateItem.PatchVersion + LanguageManager.Instance.Root["Updater:Contents:Patch", Array.Empty<object>()]) : (updateItem.ProductVersion + LanguageManager.Instance.Root["Updater:Contents:Version", Array.Empty<object>()]));
			text = text + "\r\n<div style=\"margin: 20px 0 0 0\"><span style=\"vertical-align: middle;\">" + empty + LanguageManager.Instance.Root["Updater:Contents:Detail", Array.Empty<object>()] + " </span><img style=\"height:20px\"\r\n        src=\"https://alipic.lanhuapp.com/psh4wrbxoo1fhzqjiz6s3fcecadne7fuc7f604a982-3602-481b-b61e-8d6c1b24a0eb\"></img>\r\n</div>\r\n" + updateItem.Content;
		}
		return (UpdateContent: text, UpdateItems: updateItems);
	}

	public async Task UpdateAsync(string updateType, List<OnlineUpdateResDto> updateItems, Action<double>? downLoadProgressRateCallback, Action<double>? decompressProcessRateCallback, Action<double>? installProcessRateCallback, Action<bool>? cancelBtnStatusCallBack)
	{
		try
		{
			int okCount = 0;
			double pre = 1.0 / (double)updateItems.Count;
			if (updateItems.Any((OnlineUpdateResDto x) => x.Type == UpdateType.Version))
			{
				pre = 1.0;
			}
			double lastProc = 0.0;
			foreach (OnlineUpdateResDto item in updateItems)
			{
				double curr = pre * (double)okCount;
				_logger.LogInformation("开始更新" + item.ProductVersion + "--" + item.PatchVersion);
				Progress<HttpDownloadInfo> downLoadProgress = new Progress<HttpDownloadInfo>((HttpDownloadInfo info) =>
				{
					lastProc = curr + pre * info.Rate;
					if (downLoadProgressRateCallback != null)
					{
						downLoadProgressRateCallback(lastProc);
					}
				});
				Progress<DecompressReport> decompressProcess = new Progress<DecompressReport>((DecompressReport info) =>
				{
					double obj2 = Math.Min(100.0, (double)info.ProcessCount / (double)info.TotalCount * 100.0);
					if (decompressProcessRateCallback != null)
					{
						decompressProcessRateCallback(obj2);
					}
				});
				Progress<InstallReport> installProcess = new Progress<InstallReport>((InstallReport info) =>
				{
					double obj2 = Math.Min(100.0, (double)info.ProcessCount / (double)info.TotalCount * 100.0);
					if (installProcessRateCallback != null)
					{
						installProcessRateCallback(obj2);
					}
				});
				await DownloadUpdate(item.Url, updateType, downLoadProgress, decompressProcess, installProcess, cancelBtnStatusCallBack);
				if (okCount != 0)
				{
					double obj = (double)okCount / (double)updateItems.Count * 100.0;
					if (downLoadProgressRateCallback != null)
					{
						downLoadProgressRateCallback(obj);
					}
				}
				okCount++;
				if (item.Type == UpdateType.Version)
				{
					break;
				}
			}
			if (updateType == "补丁")
			{
				OnlineUpdateResDto onlineUpdateResDto = updateItems.MaxBy((OnlineUpdateResDto a) => a.PatchSequence);
				string content = JsonSerializer.Serialize(new UpdateInfo
				{
					VersionSequence = onlineUpdateResDto.VersionSequence,
					PatchSequence = onlineUpdateResDto.PatchSequence
				});
				FileUtilHelper.WriteText(Path.Combine(AppConst.TargetAppPath, "UpdateInfo.json"), content);
			}
		}
		catch (Exception ex)
		{
			_logger.LogError("更新程序失败，详细信息：" + ex.ToString());
		}
		finally
		{
			SwitchProcess();
		}
	}

	private async Task DownloadUpdate(string updateFileUrl, string updateType, IProgress<HttpDownloadInfo> downLoadProgress, IProgress<DecompressReport> decompressProcess, IProgress<InstallReport> installProcess, Action<bool>? cancelBtnStatusCallBack)
	{
		updateFileUrl = HttpUtility.UrlDecode(updateFileUrl);
		string tempPath = Path.Combine(AppContext.BaseDirectory, "temp");
		FileUtilHelper.CreateDirectory(tempPath);
		string fiName = FileUtilHelper.GetFileNameNoExtension(updateFileUrl);
		try
		{
			string updateFilePath = await DownLoadAsync(updateFileUrl, updateType, downLoadProgress, tempPath, fiName);
			_logger.LogInformation("开始安装" + updateType + ": " + fiName);
			cancelBtnStatusCallBack?.Invoke(obj: false);
			await Task.Run(() =>
			{
				InstallUpdate(updateFilePath, tempPath, decompressProcess, installProcess);
			}).ConfigureAwait(continueOnCapturedContext: false);
			cancelBtnStatusCallBack?.Invoke(obj: true);
			_logger.LogInformation(updateType + ": " + fiName + "安装结束");
		}
		catch (Exception ex)
		{
			_logger.LogError(ex.ToString());
			throw;
		}
		finally
		{
			Directory.Delete(tempPath, recursive: true);
			SwitchProcess();
		}
	}

	public async Task<string> DownLoadAsync(string updateFileUrl, string updateType, IProgress<HttpDownloadInfo> downLoadProgress, string tempPath, string fiName)
	{
		_logger.LogInformation($"开始下载{updateType}: {fiName}安装包");
		string fileName = FileUtilHelper.GetFileName(updateFileUrl);
		string updateFilePath = Path.Combine(tempPath, fileName);
		using (HttpClient client = new HttpClient())
		{
			using HttpResponseMessage response = await client.GetAsync(updateFileUrl, HttpCompletionOption.ResponseHeadersRead);
			response.EnsureSuccessStatusCode();
			long total = response.Content.Headers.ContentLength.GetValueOrDefault();
			downLoadProgress?.Report(new HttpDownloadInfo(total, 0L));
			byte[] buffer = ArrayPool<byte>.Shared.Rent(5242880);
			try
			{
				long read = 0L;
				using Stream contentStream = await response.Content.ReadAsStreamAsync();
				using Stream fileStream = new FileStream(updateFilePath, FileMode.Create, FileAccess.Write, FileShare.None);
				int num;
				while ((num = await contentStream.ReadAsync(buffer)) != 0)
				{
					read += num;
					await fileStream.WriteAsync(buffer, 0, num);
					downLoadProgress?.Report(new HttpDownloadInfo(total, read));
				}
			}
			finally
			{
				ArrayPool<byte>.Shared.Return(buffer);
			}
		}
		_logger.LogInformation(updateType + ": " + fiName + "安装包下载完成");
		return updateFilePath;
	}

	public void OfficeUpdate(Action<double>? decompressProcessRateCallback, Action<double>? installProcessRateCallback)
	{
		string text = Path.Combine(AppContext.BaseDirectory, "temp");
		FileUtilHelper.CreateDirectory(text);
		try
		{
			string offlineUpdatePackagePath = AppConst.OfflineUpdatePackagePath;
			Progress<DecompressReport> decompressProgress = new Progress<DecompressReport>((DecompressReport info) =>
			{
				double obj = Math.Min(100.0, (double)info.ProcessCount / (double)info.TotalCount * 100.0);
				if (decompressProcessRateCallback != null)
				{
					decompressProcessRateCallback(obj);
				}
			});
			Progress<InstallReport> installProgress = new Progress<InstallReport>((InstallReport info) =>
			{
				double obj = Math.Min(100.0, (double)info.ProcessCount / (double)info.TotalCount * 100.0);
				if (installProcessRateCallback != null)
				{
					installProcessRateCallback(obj);
				}
			});
			InstallUpdate(offlineUpdatePackagePath, text, decompressProgress, installProgress);
		}
		catch (Exception ex)
		{
			_logger?.LogError("离线更新出现异常，" + ex.ToString());
		}
		finally
		{
			Directory.Delete(text, recursive: true);
			SwitchProcess();
		}
	}

	private void InstallUpdate(string updateFilePath, string tempPath, IProgress<DecompressReport> decompressProgress, IProgress<InstallReport> installProgress)
	{
		Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
		using (FileStream stream = File.OpenRead(updateFilePath))
		{
			using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Read);
			int count = zipArchive.Entries.Count;
			int num = 0;
			decompressProgress.Report(new DecompressReport(count, 0));
			foreach (ZipArchiveEntry entry in zipArchive.Entries)
			{
				ExtractRelativeToDirectory(entry, tempPath, overwrite: true);
				num++;
				decompressProgress.Report(new DecompressReport(count, num));
			}
		}
		string path = (Directory.GetDirectories(tempPath) ?? throw new Exception("解压安装包出现异常！"))[0];
		string targetAppPath = AppConst.TargetAppPath;
		Directory.CreateDirectory(AppConst.TargetAppPath);
		string[] files = Directory.GetFiles(path);
		string[] directories = Directory.GetDirectories(path);
		int num2 = files.Length + directories.Length;
		int num3 = 0;
		string[] array = directories;
		foreach (string obj in array)
		{
			_ = new DirectoryInfo(obj).Name;
			string fileName = Path.GetFileName(obj);
			string destinationFolder = Path.Combine(targetAppPath, fileName);
			FileUtilHelper.ReplaceFiles(obj, destinationFolder, null);
			num3++;
			if (num2 > 0)
			{
				installProgress.Report(new InstallReport(num2, num3));
			}
		}
		array = files;
		foreach (string obj2 in array)
		{
			string fileName2 = Path.GetFileName(obj2);
			string destFileName = Path.Combine(targetAppPath, fileName2);
			File.Copy(obj2, destFileName, overwrite: true);
			num3++;
			if (num2 > 0)
			{
				installProgress.Report(new InstallReport(num2, num3));
			}
		}
	}

	internal static void ExtractRelativeToDirectory(ZipArchiveEntry source, string destinationDirectoryName, bool overwrite)
	{
		ArgumentNullException.ThrowIfNull(source, "source");
		ArgumentNullException.ThrowIfNull(destinationDirectoryName, "destinationDirectoryName");
		string text = Directory.CreateDirectory(destinationDirectoryName).FullName;
		if (!text.EndsWith(Path.DirectorySeparatorChar))
		{
			char directorySeparatorChar = Path.DirectorySeparatorChar;
			text += directorySeparatorChar;
		}
		string fullPath = Path.GetFullPath(Path.Combine(text, SanitizeEntryFilePath(source.FullName)));
		if (!fullPath.StartsWith(text, StringComparison.OrdinalIgnoreCase))
		{
			throw new IOException();
		}
		if (Path.GetFileName(fullPath).Length == 0)
		{
			if (source.Length != 0L)
			{
				throw new IOException();
			}
			Directory.CreateDirectory(fullPath);
		}
		else
		{
			Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
			source.ExtractToFile(fullPath, overwrite);
		}
	}

	internal static string SanitizeEntryFilePath(string entryPath, bool preserveDriveRoot = false)
	{
		return entryPath.Replace('\0', '_');
	}
}
