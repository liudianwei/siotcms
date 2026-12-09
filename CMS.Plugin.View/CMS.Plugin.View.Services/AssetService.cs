using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Framework.Exceptions;
using CMS.Plugin.View.Models;
using Microsoft.AspNetCore.Http;

namespace CMS.Plugin.View.Services;

/// <summary>
/// 资源服务
/// </summary>
public class AssetService
{
	private const string AssetsFolder = "assets";

	private const string MyFolder = "我的";

	public const string OfficialFolder = "官方";

	public const string KitExtension = ".cmsr";

	public static readonly string[] ImageExtensions;

	public static readonly string[] KitExtensions;

	private static readonly List<string> orderList;

	private static readonly List<string> groupList;

	private static string AssetsPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "assets");

	private static string AssetOrderFile => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "assets-order", "官方.json");

	static AssetService()
	{
		ImageExtensions = new string[9] { ".jpg", ".png", ".gif", ".bmp", ".jpeg", ".webp", ".svg", ".tiff", ".tif" };
		KitExtensions = new string[1] { ".cmsr" };
		orderList = new List<string>();
		groupList = new List<string>();
		if (!File.Exists(AssetOrderFile))
		{
			return;
		}
		using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(AssetOrderFile));
		JsonElement.ObjectEnumerator folder = jsonDocument.RootElement.EnumerateObject();
		while (folder.MoveNext())
		{
			if (folder.Current.Value.ValueKind == JsonValueKind.Array)
			{
				string text = string.Join(Path.DirectorySeparatorChar, "官方", folder.Current.Name);
				groupList.Add(text);
				AddOrderArray(folder, text);
			}
			else
			{
				string text2 = string.Join(Path.DirectorySeparatorChar, "官方", folder.Current.Name);
				groupList.Add(text2);
				AddOrderObject(folder, text2);
			}
		}
	}

	private static void AddOrderArray(JsonElement.ObjectEnumerator folder, string parentKey)
	{
		JsonElement.ArrayEnumerator arrayEnumerator = folder.Current.Value.EnumerateArray();
		while (arrayEnumerator.MoveNext())
		{
			string item = string.Join(Path.DirectorySeparatorChar, parentKey, arrayEnumerator.Current);
			orderList.Add(item);
		}
	}

	private static void AddOrderObject(JsonElement.ObjectEnumerator folder, string parentKey)
	{
		JsonElement.ObjectEnumerator folder2 = folder.Current.Value.EnumerateObject();
		while (folder2.MoveNext())
		{
			string text = string.Join(Path.DirectorySeparatorChar, parentKey, folder2.Current.Name);
			groupList.Add(text);
			if (folder2.Current.Value.ValueKind == JsonValueKind.Array)
			{
				AddOrderArray(folder2, text);
			}
			else
			{
				AddOrderObject(folder2, text);
			}
		}
	}

	private static string EnsureCreated(string? groupPath)
	{
		string text = (string.IsNullOrEmpty(groupPath) ? AssetsPath : Path.Combine(AssetsPath, groupPath));
		DirectoryInfo directoryInfo = new DirectoryInfo(text);
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create();
		}
		return text;
	}

	public Task DeleteGroupFileAsync(string group, string file)
	{
		string path = EnsureCreated(group);
		string path2 = Path.Combine(path, file);
		if (MatchType(file, AssetType.Kit))
		{
			string path3 = Path.Combine(path, Path.GetFileNameWithoutExtension(file));
			if (Directory.Exists(path3))
			{
				Directory.Delete(path3, recursive: true);
			}
		}
		if (File.Exists(path2))
		{
			File.Delete(path2);
		}
		return Task.CompletedTask;
	}

	public Task DeleteGroupAsync(string group)
	{
		new DirectoryInfo(EnsureCreated(group)).Delete(recursive: true);
		return Task.CompletedTask;
	}

	public string GetFilePath(string? groupKey, string fn)
	{
		return Path.Combine(EnsureCreated(groupKey), fn);
	}

	public async Task<List<ViewAssetTreeItemDTO>> UploadAsync(string? groupKey, IFormFileCollection? formFiles)
	{
		if (formFiles == null || formFiles.Count == 0)
		{
			throw new CMSArgumentException("未上传文件");
		}
		if (string.IsNullOrEmpty(groupKey))
		{
			throw new CMSArgumentException("上传分组不能为空");
		}
		string[] array = groupKey.Split(Path.DirectorySeparatorChar);
		if (array.Length != 2 || array[0] != "我的")
		{
			throw new CMSArgumentException("仅支持在“我的”文件夹下上传文件");
		}
		foreach (IFormFile formFile in formFiles)
		{
			if (!MatchType(formFile.FileName, AssetType.Image) && !MatchType(formFile.FileName, AssetType.Kit))
			{
				throw new CMSArgumentException("仅支持上传图片及套件");
			}
		}
		string path = EnsureCreated(groupKey);
		List<ViewAssetTreeItemDTO> result = new List<ViewAssetTreeItemDTO>();
		foreach (IFormFile formFile2 in formFiles)
		{
			if (MatchType(formFile2.FileName, AssetType.Kit))
			{
				List<ViewAssetTreeItemDTO> list = result;
				list.Add(await UploadKit(path, formFile2));
			}
			else
			{
				List<ViewAssetTreeItemDTO> list = result;
				list.Add(await UploadImage(path, formFile2));
			}
		}
		return result;
	}

	private async Task<ViewAssetTreeItemDTO> UploadImage(string path, IFormFile formFile)
	{
		string fileName = Path.GetFileName(formFile.FileName);
		string path2 = Path.Combine(path, fileName);
		using (FileStream fs = File.Open(path2, FileMode.Create))
		{
			await formFile.CopyToAsync(fs);
		}
		return new ViewAssetTreeItemDTO
		{
			GroupKey = Path.GetRelativePath(AssetsPath, path),
			GroupName = Path.GetFileName(path),
			ImageKey = fileName,
			ImageName = fileName
		};
	}

	private async Task<ViewAssetTreeItemDTO> UploadKit(string path, IFormFile formFile)
	{
		string fileName = Path.GetFileName(formFile.FileName);
		string targetFile = Path.Combine(path, fileName);
		using (FileStream fs = File.Open(targetFile, FileMode.Create))
		{
			await formFile.CopyToAsync(fs);
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(targetFile);
		string text = Path.Combine(path, fileNameWithoutExtension);
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		using (FileStream stream = File.Open(targetFile, FileMode.Open))
		{
			using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Read);
			foreach (ZipArchiveEntry entry in zipArchive.Entries)
			{
				string text2 = Path.Combine(text, entry.FullName);
				if (File.Exists(text2))
				{
					entry.ExtractToFile(text2, overwrite: true);
				}
				else
				{
					entry.ExtractToFile(text2);
				}
			}
		}
		string path2 = Path.Combine(text, "index.json");
		ViewAssetTreeItemDTO viewAssetTreeItemDTO = new ViewAssetTreeItemDTO
		{
			GroupKey = Path.GetRelativePath(AssetsPath, path),
			GroupName = Path.GetFileName(path),
			ImageKey = fileName,
			ImageName = fileName
		};
		ViewAssetTreeItemDTO viewAssetTreeItemDTO2 = viewAssetTreeItemDTO;
		string indexJson = ((!File.Exists(path2)) ? null : (await File.ReadAllTextAsync(path2)));
		viewAssetTreeItemDTO2.IndexJson = indexJson;
		return viewAssetTreeItemDTO;
	}

	public Task<ViewImageTreeGroupDTO> CreateGroupAsync(string? groupKey, string groupPath)
	{
		if (string.IsNullOrEmpty(groupKey))
		{
			EnsureCreated(null);
			return Task.FromResult<ViewImageTreeGroupDTO>(null);
		}
		if (groupKey != "我的")
		{
			throw new CMSArgumentException("仅支持在“我的”文件夹下创建分组");
		}
		string directoryNamePath = ViewImageGalleryService.GetDirectoryNamePath(Path.Combine(AssetsPath, groupKey), groupPath);
		string path = EnsureCreated(directoryNamePath);
		return Task.FromResult(new ViewImageTreeGroupDTO
		{
			GroupKey = Path.GetRelativePath(AssetsPath, path),
			GroupName = Path.GetFileName(directoryNamePath)
		});
	}

	public ViewStructInfo GetStruct(string? group, string? keyword)
	{
		string path = EnsureCreated(group);
		ViewStructInfo viewStructInfo = new ViewStructInfo
		{
			Key = group,
			Name = group
		};
		Add(viewStructInfo, path, group, IsSystem(group), keyword);
		if (IsSystem(group))
		{
			viewStructInfo = SortStruct(viewStructInfo);
		}
		return viewStructInfo;
	}

	private ViewStructInfo SortStruct(ViewStructInfo info)
	{
		if (info.Nexts != null)
		{
			foreach (ViewStructInfo next in info.Nexts)
			{
				SortStruct(next);
			}
			info.Nexts = info.Nexts.OrderBy((ViewStructInfo x) =>
			{
				string text = groupList.Where((string y) => y == x.Key).FirstOrDefault();
				return (text != null) ? groupList.IndexOf(text) : int.MaxValue;
			}).ToList();
		}
		return info;
	}

	private void Add(ViewStructInfo info, string path, string key, bool system, string? keyword)
	{
		foreach (string item in Directory.EnumerateDirectories(path))
		{
			if (!IsGroup(item))
			{
				continue;
			}
			int num = key.Split(Path.DirectorySeparatorChar).Length;
			string fileName = Path.GetFileName(item);
			if (num == 2 && !string.IsNullOrEmpty(keyword) && !fileName.Contains(keyword))
			{
				continue;
			}
			ViewStructInfo viewStructInfo = new ViewStructInfo
			{
				Name = fileName,
				Key = (string.IsNullOrEmpty(key) ? fileName : (key + Path.DirectorySeparatorChar + fileName)),
				CreateTime = Directory.GetCreationTime(item),
				Nexts = new List<ViewStructInfo>()
			};
			Add(viewStructInfo, item, viewStructInfo.Key, system, keyword);
			if (info.Nexts == null)
			{
				info.Nexts = new List<ViewStructInfo>();
			}
			else if (!system)
			{
				info.Nexts = (from x in info.Nexts
					orderby (!(x.Name == "Default")) ? 1 : 0, x.CreateTime
					select x).ToList();
			}
			info.Nexts.Add(viewStructInfo);
		}
	}

	public Task<ViewImageTreeGroupDTO> RenameGroupAsync(string group, string newName)
	{
		string text = EnsureCreated(group);
		string directoryNamePath = ViewImageGalleryService.GetDirectoryNamePath(Path.GetDirectoryName(text), newName);
		Directory.Move(text, directoryNamePath);
		return Task.FromResult(new ViewImageTreeGroupDTO
		{
			GroupKey = Path.GetRelativePath(AssetsPath, directoryNamePath),
			GroupName = Path.GetFileName(directoryNamePath)
		});
	}

	public Task<ViewAssetTreeItemDTO?> RenameAssetAsync(string group, string file, string newName)
	{
		string path = EnsureCreated(group);
		string text = Path.Combine(path, file);
		if (!File.Exists(text))
		{
			return Task.FromResult<ViewAssetTreeItemDTO>(null);
		}
		string text2 = Path.Combine(path, newName);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(newName);
		string path2 = Path.Combine(path, fileNameWithoutExtension, "index.json");
		if (file == newName)
		{
			return Task.FromResult(new ViewAssetTreeItemDTO
			{
				GroupKey = group,
				GroupName = Path.GetFileName(group),
				ImageKey = newName,
				ImageName = newName,
				IndexJson = (File.Exists(path2) ? File.ReadAllText(path2) : null)
			});
		}
		if (File.Exists(text2))
		{
			throw new CMSArgumentException("文件 " + newName + " 已存在");
		}
		if (MatchType(file, AssetType.Kit))
		{
			string fileNameWithoutExtension2 = Path.GetFileNameWithoutExtension(file);
			string fileNameWithoutExtension3 = Path.GetFileNameWithoutExtension(newName);
			Directory.Move(Path.Combine(path, fileNameWithoutExtension2), Path.Combine(path, fileNameWithoutExtension3));
		}
		File.Move(text, text2);
		return Task.FromResult(new ViewAssetTreeItemDTO
		{
			GroupKey = group,
			GroupName = Path.GetFileName(group),
			ImageKey = newName,
			ImageName = newName,
			IndexJson = (File.Exists(path2) ? File.ReadAllText(path2) : null)
		});
	}

	public Task<ViewAssetTreeItemDTO?> MoveAssetAsync(string group, string file, string newGroup)
	{
		string path = EnsureCreated(group);
		string text = Path.Combine(path, file);
		if (!File.Exists(text))
		{
			return Task.FromResult<ViewAssetTreeItemDTO>(null);
		}
		string text2 = EnsureCreated(newGroup);
		if (group == newGroup)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
			string path2 = Path.Combine(text2, fileNameWithoutExtension, "index.json");
			return Task.FromResult(new ViewAssetTreeItemDTO
			{
				GroupKey = newGroup,
				GroupName = Path.GetFileName(newGroup),
				ImageKey = file,
				ImageName = file,
				IndexJson = (File.Exists(path2) ? File.ReadAllText(path2) : null)
			});
		}
		file = GetMoveNewFilename(file, text2);
		if (MatchType(file, AssetType.Kit))
		{
			string fileNameWithoutExtension2 = Path.GetFileNameWithoutExtension(file);
			Directory.Move(Path.Combine(path, fileNameWithoutExtension2), Path.Combine(text2, fileNameWithoutExtension2));
		}
		string text3 = Path.Combine(text2, file);
		File.Move(text, text3);
		string fileNameWithoutExtension3 = Path.GetFileNameWithoutExtension(text3);
		string path3 = Path.Combine(text2, fileNameWithoutExtension3, "index.json");
		return Task.FromResult(new ViewAssetTreeItemDTO
		{
			GroupKey = newGroup,
			GroupName = Path.GetFileName(newGroup),
			ImageKey = file,
			ImageName = file,
			IndexJson = (File.Exists(path3) ? File.ReadAllText(path3) : null)
		});
	}

	private string GetMoveNewFilename(string file, string newDirPath)
	{
		string path = Path.Combine(newDirPath, file);
		if (!File.Exists(path))
		{
			return file;
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file);
		string extension = Path.GetExtension(file);
		int num = 0;
		bool flag = true;
		do
		{
			num++;
			string path2 = $"{fileNameWithoutExtension}({num}){extension}";
			path = Path.Combine(newDirPath, path2);
		}
		while (File.Exists(path));
		return Path.GetFileName(path);
	}

	public Task<ViewImageTreeItem[]> SearchAssetAsync(string? groupPath, string? keyword, AssetType? type)
	{
		EnsureCreated(null);
		List<ViewImageTreeItem> list = new List<ViewImageTreeItem>();
		string path = EnsureCreated(groupPath);
		if (!Directory.Exists(path))
		{
			return Task.FromResult(Array.Empty<ViewImageTreeItem>());
		}
		List<ViewImage> list2 = new List<ViewImage>();
		foreach (string item3 in Directory.EnumerateFiles(path, string.IsNullOrEmpty(keyword) ? "*" : ("*" + keyword + "*"), SearchOption.AllDirectories))
		{
			string directoryName = Path.GetDirectoryName(item3);
			string relativePath = Path.GetRelativePath(AssetsPath, item3);
			string fileName = Path.GetFileName(relativePath);
			if ((string.IsNullOrEmpty(keyword) || fileName.Contains(keyword)) && !File.Exists(directoryName + ".cmsr") && (!type.HasValue || MatchType(item3, type.Value)))
			{
				string key = Path.GetDirectoryName(relativePath);
				if (!list.Any((ViewImageTreeItem x) => x.Key == key))
				{
					ViewImageTreeItem item = new ViewImageTreeItem
					{
						CreateTime = Directory.GetCreationTime(directoryName),
						UpdateTime = Directory.GetLastWriteTime(directoryName),
						Key = key,
						Name = Path.GetFileName(key)
					};
					list.Add(item);
				}
				if (fileName.EndsWith(".cmsr", StringComparison.OrdinalIgnoreCase))
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
					string path2 = Path.Combine(AssetsPath, key, fileNameWithoutExtension, "index.json");
					list2.Add(new ViewAsset
					{
						CreateTime = File.GetCreationTime(item3),
						Group = key,
						Key = fileName,
						Name = fileName,
						UpdateTime = Directory.GetLastWriteTime(directoryName),
						IndexJson = (File.Exists(path2) ? File.ReadAllText(path2) : null)
					});
				}
				else
				{
					list2.Add(new ViewAsset
					{
						CreateTime = File.GetCreationTime(item3),
						Group = key,
						Key = fileName,
						Name = fileName,
						UpdateTime = Directory.GetLastWriteTime(directoryName)
					});
				}
			}
		}
		foreach (IGrouping<string, ViewImage> item2 in from x in list2
			group x by x.Group)
		{
			list.First((ViewImageTreeItem x) => x.Key == item2.Key).Items = item2.ToArray();
		}
		foreach (string item4 in Directory.EnumerateDirectories(path))
		{
			string key2 = Path.GetRelativePath(AssetsPath, item4);
			if (!list.Any((ViewImageTreeItem x) => x.Key == key2))
			{
				list.Add(new ViewImageTreeItem
				{
					CreateTime = Directory.GetCreationTime(item4),
					UpdateTime = Directory.GetLastWriteTime(item4),
					Key = key2,
					Name = Path.GetFileName(key2)
				});
			}
		}
		if (IsSystem(groupPath))
		{
			list.Sort((ViewImageTreeItem x, ViewImageTreeItem y) => groupList.IndexOf(x.Key) - groupList.IndexOf(y.Key));
			foreach (ViewImageTreeItem item5 in list)
			{
				if (item5.Items != null)
				{
					item5.Items = item5.Items.OrderBy((ViewImage x) =>
					{
						int num = orderList.IndexOf(x.Group + Path.DirectorySeparatorChar + x.Name);
						return (num != -1) ? num : int.MaxValue;
					}).ToArray();
				}
			}
			return Task.FromResult(list.OrderBy((ViewImageTreeItem x) => orderList.IndexOf(x.Key)).ToArray());
		}
		list = list.OrderBy((ViewImageTreeItem x) => x.CreateTime).ToList();
		MyAssetComparer comparer = new MyAssetComparer();
		foreach (ViewImageTreeItem item6 in list)
		{
			if (item6.Items != null && item6.Items.Length != 0)
			{
				List<ViewImage> list3 = item6.Items.ToList();
				list3.Sort(comparer);
				item6.Items = list3.ToArray();
			}
		}
		return Task.FromResult(list.ToArray());
	}

	private static bool IsSystem(string? name)
	{
		return name?.StartsWith("官方") ?? false;
	}

	public Task<string> ExportGroupFileAsync(string? group)
	{
		string sourceDirectoryName = EnsureCreated(group);
		string text = Path.Combine(path2: Guid.NewGuid().ToString("N"), path1: Path.GetTempPath());
		ZipFile.CreateFromDirectory(sourceDirectoryName, text);
		return Task.FromResult(text);
	}

	public Task<int> ImportGroupFileAsync(string? group, string zipFilePath)
	{
		string destinationPath = EnsureCreated(group);
		string path = Guid.NewGuid().ToString();
		string text = Path.Combine(Path.GetTempPath(), path);
		Directory.CreateDirectory(text);
		ZipFile.ExtractToDirectory(zipFilePath, text);
		int count = 0;
		PrestFile(text, destinationPath, ref count);
		return Task.FromResult(count);
	}

	private void PrestFile(string sourcePath, string destinationPath, ref int count)
	{
		foreach (string item in Directory.EnumerateDirectories(sourcePath))
		{
			string text = EnsureCreated(Path.Combine(Path.GetRelativePath(AssetsPath, destinationPath), Path.GetFileName(sourcePath)));
			PrestFile(item, text, ref count);
			foreach (string item2 in Directory.EnumerateFiles(item))
			{
				string destFileName = Path.Combine(text, ViewImageGalleryService.GetFileNamePath(text, Path.GetFileName(item2)));
				File.Copy(item2, destFileName);
				count++;
			}
		}
	}

	/// <summary>
	/// 判断一个目录是否分组
	/// 如果同级目录下有同名的.cmsr文件，则不是分组
	/// </summary>
	/// <param name="dirPath">完整目录路径</param>
	/// <returns>如果是分组则返回true</returns>
	private bool IsGroup(string dirPath)
	{
		return !File.Exists(dirPath + ".cmsr");
	}

	public static void Decompression(string? group)
	{
		foreach (string item in Directory.EnumerateFiles(EnsureCreated(group), "*.cmsr", SearchOption.AllDirectories))
		{
			string directoryName = Path.GetDirectoryName(item);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item);
			if (Directory.EnumerateFiles(directoryName, fileNameWithoutExtension).Any())
			{
				continue;
			}
			string text = Path.Combine(directoryName, fileNameWithoutExtension);
			Directory.CreateDirectory(text);
			using FileStream stream = File.Open(item, FileMode.Open);
			using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Read);
			foreach (ZipArchiveEntry entry in zipArchive.Entries)
			{
				entry.ExtractToFile(Path.Combine(text, entry.FullName), overwrite: true);
			}
		}
	}

	private static string[] GetExtendNames(AssetType type)
	{
		return type switch
		{
			AssetType.Image => ImageExtensions, 
			AssetType.Kit => KitExtensions, 
			_ => Array.Empty<string>(), 
		};
	}

	private static bool MatchType(string filePath, AssetType type)
	{
		return GetExtendNames(type).Any((string x) => filePath.EndsWith(x, StringComparison.OrdinalIgnoreCase));
	}
}
