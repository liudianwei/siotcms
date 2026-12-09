using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Plugin.View.Models;

namespace CMS.Plugin.View.Services;

public class ViewImageGalleryService : IViewImageGalleryService
{
	public static readonly string OfficalGroupName;

	public static readonly string MeGroupName;

	public static readonly string DefaultName;

	public static readonly string OfficalDefaultGroupName;

	public static readonly string MeDefaultGroupNameName;

	private static readonly string ImageFolder;

	private static readonly List<string> orderList;

	private static readonly List<string> groupList;

	private static string ImagePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", ImageFolder);

	private static string ImageOrderFile => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "images-order", "官方.json");

	static ViewImageGalleryService()
	{
		OfficalGroupName = "官方";
		MeGroupName = "我的";
		DefaultName = "Default";
		OfficalDefaultGroupName = OfficalGroupName + "/" + DefaultName;
		MeDefaultGroupNameName = MeGroupName + "/" + DefaultName;
		ImageFolder = "images";
		orderList = new List<string>();
		groupList = new List<string>();
		if (!File.Exists(ImageOrderFile))
		{
			return;
		}
		using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(ImageOrderFile));
		JsonElement.ObjectEnumerator objectEnumerator = jsonDocument.RootElement.EnumerateObject();
		while (objectEnumerator.MoveNext())
		{
			JsonElement.ObjectEnumerator objectEnumerator2 = objectEnumerator.Current.Value.EnumerateObject();
			while (objectEnumerator2.MoveNext())
			{
				groupList.Add(string.Join("/", OfficalGroupName, objectEnumerator.Current.Name, objectEnumerator2.Current.Name));
				groupList.Add(string.Join("\\", OfficalGroupName, objectEnumerator.Current.Name, objectEnumerator2.Current.Name));
				JsonElement.ArrayEnumerator arrayEnumerator = objectEnumerator2.Current.Value.EnumerateArray();
				while (arrayEnumerator.MoveNext())
				{
					string item = string.Join("/", OfficalGroupName, objectEnumerator.Current.Name, objectEnumerator2.Current.Name, arrayEnumerator.Current);
					string item2 = string.Join("\\", OfficalGroupName, objectEnumerator.Current.Name, objectEnumerator2.Current.Name, arrayEnumerator.Current);
					orderList.Add(item);
					orderList.Add(item2);
				}
			}
		}
	}

	private static string EnsureCreated(string? groupPath)
	{
		string text = (string.IsNullOrEmpty(groupPath) ? ImagePath : Path.Combine(ImagePath, groupPath));
		DirectoryInfo directoryInfo = new DirectoryInfo(text);
		if (!directoryInfo.Exists)
		{
			if (groupPath != null && groupPath.StartsWith(OfficalGroupName))
			{
				return text;
			}
			directoryInfo.Create();
		}
		return text;
	}

	public Task<ViewImageTreeItem[]> SearchImageAsync(string? groupPath, string? keyword)
	{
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
			string relativePath = Path.GetRelativePath(ImagePath, item3);
			string fileName = Path.GetFileName(relativePath);
			if (string.IsNullOrEmpty(keyword) || fileName.Contains(keyword))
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
				list2.Add(new ViewImage
				{
					CreateTime = File.GetCreationTime(item3),
					Group = key,
					Key = fileName,
					Name = fileName,
					UpdateTime = Directory.GetLastWriteTime(directoryName)
				});
			}
		}
		foreach (IGrouping<string, ViewImage> item2 in from x in list2
			group x by x.Group)
		{
			list.First((ViewImageTreeItem x) => x.Key == item2.Key).Items = item2.ToArray();
		}
		foreach (string item4 in Directory.EnumerateDirectories(path))
		{
			string key2 = Path.GetRelativePath(ImagePath, item4);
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
		if (groupPath != null && groupPath.StartsWith("官方"))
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
		return Task.FromResult(list.OrderBy((ViewImageTreeItem x) => x.CreateTime).ToArray());
	}

	public Task<ViewImageTreeGroupDTO> CreateGroupAsync(string? groupKey, string groupPath)
	{
		if (string.IsNullOrEmpty(groupKey))
		{
			EnsureCreated(null);
			return Task.FromResult(new ViewImageTreeGroupDTO
			{
				GroupKey = string.Empty,
				GroupName = groupPath
			});
		}
		string directoryNamePath = GetDirectoryNamePath(Path.Combine(ImagePath, groupKey), groupPath);
		string path = EnsureCreated(directoryNamePath);
		return Task.FromResult(new ViewImageTreeGroupDTO
		{
			GroupKey = Path.GetRelativePath(ImagePath, path),
			GroupName = Path.GetFileName(directoryNamePath)
		});
	}

	public Task<ViewImageTreeItemDTO> CreateImageAsync(string group, string sourceFilePath)
	{
		string path = EnsureCreated(group);
		string fileName = Path.GetFileName(sourceFilePath);
		fileName = GetFileNamePath(path, fileName);
		File.Copy(sourceFilePath, fileName);
		return Task.FromResult(new ViewImageTreeItemDTO
		{
			GroupKey = Path.GetRelativePath(ImagePath, path),
			GroupName = Path.GetFileName(path),
			ImageKey = Path.GetFileName(fileName),
			ImageName = Path.GetFileName(fileName)
		});
	}

	internal static string GetDirectoryNamePath(string path, string fn)
	{
		int num = 1;
		string path2 = fn;
		string text = Path.Combine(path, path2);
		while (Directory.Exists(text))
		{
			path2 = fn + " (" + num + ")";
			text = Path.Combine(path, path2);
			num++;
		}
		return text;
	}

	internal static string GetFileNamePath(string path, string fn)
	{
		string extension = Path.GetExtension(fn);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fn);
		int num = 1;
		string path2 = fn;
		string text = Path.Combine(path, path2);
		while (File.Exists(text))
		{
			path2 = fileNameWithoutExtension + " (" + num + ")" + extension;
			text = Path.Combine(path, path2);
			num++;
		}
		return text;
	}

	public string GetGroupFile(string group, string file)
	{
		return Path.Combine(EnsureCreated(group), file);
	}

	public Task DeleteGroupAsync(string group)
	{
		new DirectoryInfo(EnsureCreated(group)).Delete(recursive: true);
		return Task.CompletedTask;
	}

	public Task DeleteGroupFileAsync(string group, string file)
	{
		string path = Path.Combine(EnsureCreated(group), file);
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		return Task.CompletedTask;
	}

	public Task<ViewImageTreeGroupDTO> RenameGroupAsync(string group, string newName)
	{
		string text = EnsureCreated(group);
		string directoryNamePath = GetDirectoryNamePath(Path.GetDirectoryName(text), newName);
		Directory.Move(text, directoryNamePath);
		return Task.FromResult(new ViewImageTreeGroupDTO
		{
			GroupKey = Path.GetRelativePath(ImagePath, directoryNamePath),
			GroupName = Path.GetFileName(directoryNamePath)
		});
	}

	public Task<ViewImageTreeItemDTO?> RenameGroupFileAsync(string group, string file, string newName)
	{
		string text = EnsureCreated(group);
		string text2 = Path.Combine(text, file);
		if (!File.Exists(text2))
		{
			return Task.FromResult<ViewImageTreeItemDTO>(null);
		}
		string fileNamePath = GetFileNamePath(text, newName);
		File.Move(text2, fileNamePath);
		string fileName = Path.GetFileName(fileNamePath);
		string directoryName = Path.GetDirectoryName(Path.GetRelativePath(ImagePath, fileNamePath));
		return Task.FromResult(new ViewImageTreeItemDTO
		{
			GroupKey = directoryName,
			GroupName = Path.GetFileName(directoryName),
			ImageKey = fileName,
			ImageName = fileName
		});
	}

	public Task<Stream> ExportGroupFileAsync(string? group)
	{
		string path = EnsureCreated(group);
		MemoryStream memoryStream = new MemoryStream();
		using (ZipArchive destination = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
		{
			foreach (string item in Directory.EnumerateFiles(path))
			{
				string fileName = Path.GetFileName(item);
				destination.CreateEntryFromFile(item, fileName);
			}
		}
		return Task.FromResult((Stream)memoryStream);
	}

	public Task<int> ImportGroupFileAsync(string? group, Stream stream)
	{
		string path = EnsureCreated(group);
		using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
		foreach (ZipArchiveEntry entry in zipArchive.Entries)
		{
			string fileNamePath = GetFileNamePath(path, entry.FullName);
			entry.ExtractToFile(fileNamePath, overwrite: true);
		}
		return Task.FromResult(zipArchive.Entries.Count);
	}

	public ViewStructInfo GetStruct(string? group, string? keyword)
	{
		bool offical = group?.StartsWith(OfficalGroupName) ?? false;
		string path = EnsureCreated(group);
		ViewStructInfo viewStructInfo = new ViewStructInfo
		{
			Key = group,
			Name = group
		};
		Add(viewStructInfo, path, group, offical, keyword);
		return viewStructInfo;
	}

	private bool Add(ViewStructInfo info, string path, string key, bool offical, string? keyword)
	{
		foreach (string item in Directory.EnumerateDirectories(path))
		{
			string fileName = Path.GetFileName(item);
			ViewStructInfo viewStructInfo = new ViewStructInfo
			{
				Name = fileName,
				Key = key + "/" + fileName,
				CreateTime = File.GetCreationTime(item)
			};
			if (Add(viewStructInfo, item, viewStructInfo.Key, offical, keyword))
			{
				if (info.Nexts == null)
				{
					info.Nexts = new List<ViewStructInfo>();
				}
				info.Nexts.Add(viewStructInfo);
			}
		}
		if ((info.Nexts == null || info.Nexts.Count == 0) && !string.IsNullOrEmpty(keyword) && !Directory.EnumerateFiles(EnsureCreated(info.Key), "*" + keyword + "*").Any())
		{
			return false;
		}
		if (info.Nexts != null)
		{
			if (offical)
			{
				info.Nexts = info.Nexts.OrderBy((ViewStructInfo x) =>
				{
					string text = orderList.Where((string y) => y.StartsWith(x.Key)).FirstOrDefault();
					return (text != null) ? orderList.IndexOf(text) : int.MaxValue;
				}).ToList();
			}
			else
			{
				info.Nexts = info.Nexts.OrderBy((ViewStructInfo x) => x.CreateTime).ToList();
			}
		}
		return true;
	}
}
