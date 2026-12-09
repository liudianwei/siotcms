using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;
using CMS.HotPlug.Core;
using CMS.HotPlug.Core.Models;
using CMS.HotPlug.Manager.Models;

namespace CMS.HotPlug.Manager.Utils;

internal class PackageInstaller
{
	private readonly Package _package;

	private readonly string _rootPath;

	public PackageInstaller(Package package, string rootPath)
	{
		_package = package;
		_rootPath = rootPath;
	}

	public InvalidateResult Invalidate(IEnumerable<string> hotPlugIds)
	{
		if (_package.HotPlugFiles == null || !_package.HotPlugFiles.Any())
		{
			return new InvalidateResult();
		}
		List<HotPlugInvalidateResult> list = new List<HotPlugInvalidateResult>();
		foreach (string hotPlugId in hotPlugIds)
		{
			_package.HotPlugFiles.TryGetValue(hotPlugId, out var value);
			InvalidateResult invalidateResult = Invalidate(hotPlugId, value);
			if (invalidateResult != null)
			{
				list.AddRange(invalidateResult.Results);
			}
		}
		return new InvalidateResult
		{
			Results = list
		};
	}

	public InvalidateResult Invalidate(string hotPlugId, IEnumerable<string> fileNames)
	{
		Registry registry = _package.Registry;
		RegistryHotPlugInfo val = ((registry == null) ? null : registry.RegistryInfos?.FirstOrDefault((RegistryHotPlugInfo o) => hotPlugId.Equals(((HotPlugInfo)o).HotPlugId)));
		if (val == null)
		{
			return null;
		}
		if (!_package.HotPlugFiles.ContainsKey(hotPlugId))
		{
			return null;
		}
		List<HotPlugDetailInvalidateResult> list = new List<HotPlugDetailInvalidateResult>();
		foreach (string fileName in fileNames)
		{
			if (fileName.EndsWith(".cmsinvalid"))
			{
				list.Add(new HotPlugDetailInvalidateResult
				{
					PrevFileFullName = fileName,
					FileFullName = fileName,
					IsSucceed = true
				});
				continue;
			}
			bool isSucceed = false;
			string errorMsg = null;
			string text = fileName + ".cmsinvalid";
			try
			{
				if (File.Exists(fileName))
				{
					File.Move(fileName, text, overwrite: true);
					isSucceed = true;
				}
			}
			catch (Exception ex)
			{
				isSucceed = false;
				errorMsg = ex.Message;
			}
			list.Add(new HotPlugDetailInvalidateResult
			{
				PrevFileFullName = fileName,
				FileFullName = text,
				IsSucceed = isSucceed,
				ErrorMsg = errorMsg
			});
		}
		return new InvalidateResult
		{
			Results = new List<HotPlugInvalidateResult>
			{
				new HotPlugInvalidateResult((HotPlugInfo)(object)val, val.RegisterStatus, list)
			}
		};
	}

	public DeleteInvalidateResult DeleteInvalidate(InvalidateResult invalidateResult)
	{
		if (invalidateResult.Results == null)
		{
			return new DeleteInvalidateResult();
		}
		List<HotPlugDeleteInvalidateResult> list = new List<HotPlugDeleteInvalidateResult>();
		foreach (HotPlugInvalidateResult result in invalidateResult.Results)
		{
			if (result.ResultDetails == null)
			{
				continue;
			}
			List<HotPlugDetailDeleteInvalidateResult> list2 = new List<HotPlugDetailDeleteInvalidateResult>();
			foreach (HotPlugDetailInvalidateResult resultDetail in result.ResultDetails)
			{
				if (!resultDetail.IsSucceed)
				{
					continue;
				}
				bool isSucceed = false;
				string errorMsg = null;
				string directoryName = Path.GetDirectoryName(resultDetail.FileFullName);
				try
				{
					File.Delete(resultDetail.FileFullName);
					if (IsDirectoryEmpty(directoryName))
					{
						Directory.Delete(directoryName, recursive: false);
					}
				}
				catch (Exception ex)
				{
					isSucceed = false;
					errorMsg = ex.Message;
				}
				list2.Add(new HotPlugDetailDeleteInvalidateResult
				{
					IsSucceed = isSucceed,
					ErrorMsg = errorMsg,
					FileFullName = resultDetail.FileFullName
				});
			}
			list.Add(new HotPlugDeleteInvalidateResult((HotPlugInfo)(object)result, list2));
		}
		return new DeleteInvalidateResult
		{
			Results = list
		};
	}

	public RestoreInvalidateResult RestoreInvalidate(InvalidateResult invalidateResult, InstallResult? installResult = null)
	{
		List<HotPlugDeleteInstallResult> list = new List<HotPlugDeleteInstallResult>();
		if (installResult != null && installResult.CancelInstallation && installResult.Results != null)
		{
			foreach (HotPlugInstallResult result in installResult.Results)
			{
				if (result.ResultDetails == null)
				{
					continue;
				}
				List<HotPlugDetailDeleteInstallResult> list2 = new List<HotPlugDetailDeleteInstallResult>();
				foreach (HotPlugDetailInstallResult resultDetail in result.ResultDetails)
				{
					if (resultDetail.IsSucceed)
					{
						bool flag = false;
						string errorMsg = null;
						try
						{
							File.Delete(resultDetail.FileFullName);
							flag = true;
						}
						catch (Exception ex)
						{
							flag = false;
							errorMsg = ex.Message;
						}
						list2.Add(new HotPlugDetailDeleteInstallResult
						{
							IsSucceed = flag,
							ErrorMsg = errorMsg,
							FileFullName = resultDetail.FileFullName
						});
					}
				}
				list.Add(new HotPlugDeleteInstallResult((HotPlugInfo)(object)result, list2));
			}
		}
		if (invalidateResult.Results == null)
		{
			return new RestoreInvalidateResult
			{
				DeleteResults = list
			};
		}
		List<HotPlugRestoreInvalidateResult> list3 = new List<HotPlugRestoreInvalidateResult>();
		foreach (HotPlugInvalidateResult result2 in invalidateResult.Results)
		{
			if (result2.ResultDetails == null)
			{
				continue;
			}
			List<HotPlugDetailRestoreInvalidateResult> list4 = new List<HotPlugDetailRestoreInvalidateResult>();
			foreach (HotPlugDetailInvalidateResult resultDetail2 in result2.ResultDetails)
			{
				if (!string.IsNullOrWhiteSpace(resultDetail2.FileFullName) && !string.IsNullOrWhiteSpace(resultDetail2.PrevFileFullName))
				{
					bool flag2 = false;
					string errorMsg2 = null;
					try
					{
						File.Move(resultDetail2.FileFullName, resultDetail2.PrevFileFullName);
						flag2 = true;
					}
					catch (Exception ex2)
					{
						flag2 = false;
						errorMsg2 = ex2.Message;
					}
					list4.Add(new HotPlugDetailRestoreInvalidateResult
					{
						IsSucceed = flag2,
						ErrorMsg = errorMsg2,
						FileFullName = resultDetail2.PrevFileFullName,
						PrevFileFullName = resultDetail2.FileFullName
					});
				}
			}
			list3.Add(new HotPlugRestoreInvalidateResult((HotPlugInfo)(object)result2, result2.PrevRegisterStatus, list4));
		}
		return new RestoreInvalidateResult
		{
			Results = list3,
			DeleteResults = list
		};
	}

	public InstallResult Install(IEnumerable<string> hotPlugIds, Action<Progress>? progressChanged, CancellationToken cancellationToken, ref Progress progress)
	{
		List<ZipPackageHotPlugInfo> list = new List<ZipPackageHotPlugInfo>();
		foreach (string hotPlugId in hotPlugIds)
		{
			if (!list.Any((ZipPackageHotPlugInfo o) => hotPlugId.Equals(((HotPlugInfo)o).HotPlugId)))
			{
				ZipPackageHotPlugInfo val = _package.ZipPackageHotPlugInfos.FirstOrDefault((ZipPackageHotPlugInfo o) => hotPlugId.Equals(((HotPlugInfo)o).HotPlugId));
				if (val != null)
				{
					list.Add(val);
				}
			}
		}
		List<HotPlugInstallResult> list2 = new List<HotPlugInstallResult>();
		using (ZipArchive zipArchive = ZipFile.OpenRead(_package.PackagePath))
		{
			List<(ZipPackageHotPlugInfo, IEnumerable<ZipArchiveEntry>)> list3 = new List<(ZipPackageHotPlugInfo, IEnumerable<ZipArchiveEntry>)>();
			foreach (ZipPackageHotPlugInfo hotPlug in list)
			{
				list3.Add((hotPlug, zipArchive.Entries.Where((ZipArchiveEntry e) => e.FullName.StartsWith(hotPlug.CompressionPath))));
			}
			progress.Total = list3.Sum(((ZipPackageHotPlugInfo, IEnumerable<ZipArchiveEntry>) o) => o.Item2.Count());
			progress.Current = 0;
			progress.Description = "开始安装";
			foreach (var item in list3)
			{
				List<HotPlugDetailInstallResult> list4 = new List<HotPlugDetailInstallResult>();
				foreach (ZipArchiveEntry item2 in item.Item2)
				{
					if (cancellationToken.IsCancellationRequested)
					{
						list2.Add(new HotPlugInstallResult((HotPlugInfo)(object)item.Item1, list4));
						return new InstallResult
						{
							Results = list2,
							CancelInstallation = true
						};
					}
					progress.Current++;
					progress.Description = "正在安装【" + ((HotPlugInfo)item.Item1).HotPlugName + "】:" + item2.FullName;
					progressChanged?.Invoke(progress);
					bool flag = false;
					string errorMsg = null;
					string text = Path.Combine(_rootPath, Path.GetRelativePath(item.Item1.CompressionPath, item2.FullName));
					string directoryName = Path.GetDirectoryName(text);
					try
					{
						if (!Directory.Exists(directoryName))
						{
							Directory.CreateDirectory(directoryName);
						}
						item2.ExtractToFile(text, overwrite: true);
						flag = true;
					}
					catch (Exception ex)
					{
						flag = false;
						errorMsg = ex.Message;
					}
					list4.Add(new HotPlugDetailInstallResult
					{
						IsSucceed = flag,
						FileFullName = text,
						ErrorMsg = errorMsg
					});
				}
				list2.Add(new HotPlugInstallResult((HotPlugInfo)(object)item.Item1, list4));
			}
		}
		progress.IsFinished = true;
		return new InstallResult
		{
			Results = list2
		};
	}

	public InstallResult Upgrade(RegistryHotPlugInfo registryHotPlugInfo, Action<Progress>? progressChanged, CancellationToken cancellationToken, ref Progress progress)
	{
		List<HotPlugInstallResult> list = new List<HotPlugInstallResult>();
		using (ZipArchive zipArchive = ZipFile.OpenRead(_package.PackagePath))
		{
			List<ZipArchiveEntry> list2 = zipArchive.Entries.Where((ZipArchiveEntry e) => (e.ExternalAttributes & 0xFF) != FileAttributes.Directory.GetHashCode()).ToList();
			progress.Total = Enumerable.Count(list2);
			progress.Current = 0;
			progress.Description = "开始升级";
			Path.Combine(_rootPath, "temp");
			List<HotPlugDetailInstallResult> list3 = new List<HotPlugDetailInstallResult>();
			foreach (ZipArchiveEntry item in list2)
			{
				if (cancellationToken.IsCancellationRequested)
				{
					list.Add(new HotPlugInstallResult((HotPlugInfo)(object)registryHotPlugInfo, list3));
					return new InstallResult
					{
						Results = list,
						CancelInstallation = true,
						IsUpgrade = true
					};
				}
				progress.Current++;
				progress.Description = "正在升级【" + ((HotPlugInfo)registryHotPlugInfo).HotPlugName + "】:" + item.FullName;
				progressChanged?.Invoke(progress);
				bool flag = false;
				string errorMsg = null;
				string text = Path.Combine(_rootPath, item.FullName);
				string directoryName = Path.GetDirectoryName(text);
				try
				{
					if (!Directory.Exists(directoryName))
					{
						Directory.CreateDirectory(directoryName);
					}
					item.ExtractToFile(text, overwrite: true);
					flag = true;
				}
				catch (Exception ex)
				{
					flag = false;
					errorMsg = ex.Message;
				}
				list3.Add(new HotPlugDetailInstallResult
				{
					IsSucceed = flag,
					FileFullName = text,
					ErrorMsg = errorMsg
				});
			}
			list.Add(new HotPlugInstallResult((HotPlugInfo)(object)registryHotPlugInfo, list3));
		}
		progress.IsFinished = true;
		return new InstallResult
		{
			Results = list,
			IsUpgrade = true
		};
	}

	public UninstallResult Unistall(IEnumerable<string> hotPlugIds)
	{
		if (_package.HotPlugFiles == null || !_package.HotPlugFiles.Any())
		{
			return new UninstallResult();
		}
		List<HotPlugUninstallResult> list = new List<HotPlugUninstallResult>();
		foreach (string hotPlugId in hotPlugIds)
		{
			Registry registry = _package.Registry;
			RegistryHotPlugInfo val = ((registry == null) ? null : registry.RegistryInfos?.FirstOrDefault((RegistryHotPlugInfo o) => hotPlugId.Equals(((HotPlugInfo)o).HotPlugId)));
			if (val == null)
			{
				continue;
			}
			List<HotPlugDetailUninstallResult> list2 = new List<HotPlugDetailUninstallResult>();
			if (_package.HotPlugFiles.ContainsKey(hotPlugId))
			{
				foreach (string item in _package.HotPlugFiles[hotPlugId].OrderByDescending((string s) => s.Length))
				{
					bool flag = false;
					string errorMsg = null;
					try
					{
						if (File.Exists(item))
						{
							File.Delete(item);
						}
						string directoryName = Path.GetDirectoryName(item);
						if (IsDirectoryEmpty(directoryName))
						{
							Directory.Delete(directoryName, recursive: false);
						}
						flag = true;
					}
					catch (Exception ex)
					{
						flag = false;
						errorMsg = ex.Message;
					}
					list2.Add(new HotPlugDetailUninstallResult
					{
						IsSucceed = flag,
						FileFullName = item,
						ErrorMsg = errorMsg
					});
				}
			}
			list.Add(new HotPlugUninstallResult((HotPlugInfo)(object)val, list2));
		}
		return new UninstallResult
		{
			Results = list
		};
	}

	private bool IsDirectoryEmpty(string path)
	{
		if (Directory.Exists(path) && Directory.GetDirectories(path).Length == 0)
		{
			return Directory.GetFiles(path).Length == 0;
		}
		return false;
	}
}
