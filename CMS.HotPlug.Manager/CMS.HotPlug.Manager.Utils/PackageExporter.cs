using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.HotPlug.Core;
using CMS.HotPlug.Core.Models;
using CMS.HotPlug.Manager.Models;

namespace CMS.HotPlug.Manager.Utils;

internal class PackageExporter
{
	private readonly Package _package;

	public PackageExporter(Package package)
	{
		_package = package;
	}

	public ExportResult Export(IEnumerable<string> hotPlugIds, string path)
	{
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Expected Obj, but got Unknown
		if (!hotPlugIds.Any() || string.IsNullOrWhiteSpace(path))
		{
			return new ExportResult();
		}
		Registry registry = _package.Registry;
		IEnumerable<RegistryHotPlugInfo> enumerable = ((registry == null) ? null : registry.RegistryInfos?.Where((RegistryHotPlugInfo o) => hotPlugIds.Contains(((HotPlugInfo)o).HotPlugId)));
		Dictionary<string, IEnumerable<string>> dictionary = _package.HotPlugFiles?.Where((KeyValuePair<string, IEnumerable<string>> o) => hotPlugIds.Contains(o.Key))?.ToDictionary((KeyValuePair<string, IEnumerable<string>> k) => k.Key, (KeyValuePair<string, IEnumerable<string>> v) => v.Value);
		if (enumerable == null || !enumerable.Any() || dictionary == null || !dictionary.Any())
		{
			return new ExportResult();
		}
		List<HotPlugExportResult> list = new List<HotPlugExportResult>();
		string path2 = PackageBuilder.CompressionFileName;
		if (hotPlugIds.Count() == 1)
		{
			RegistryHotPlugInfo val = enumerable.First();
			path2 = $"{((HotPlugInfo)val).HotPlugName}_{((HotPlugInfo)val).Version}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.cmsplugs";
		}
		string text = Path.Combine(path, path2);
		using (FileStream stream = new FileStream(text, FileMode.Create, FileAccess.ReadWrite))
		{
			using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Update);
			foreach (RegistryHotPlugInfo item in enumerable)
			{
				if (string.IsNullOrWhiteSpace(((HotPlugInfo)item).HotPlugId) || !dictionary.ContainsKey(((HotPlugInfo)item).HotPlugId) || !dictionary[((HotPlugInfo)item).HotPlugId].Any() || string.IsNullOrWhiteSpace(((HotPlugInfo)item).HotPlugName))
				{
					continue;
				}
				List<HotPlugDetailExportResult> list2 = new List<HotPlugDetailExportResult>();
				foreach (string item2 in dictionary[((HotPlugInfo)item).HotPlugId])
				{
					bool flag = false;
					string errorMsg = null;
					string text2 = null;
					try
					{
						text2 = Path.Combine(((HotPlugInfo)item).HotPlugName, Path.GetRelativePath(_package.RegistryPath, item2));
						zipArchive.CreateEntryFromFile(item2, text2);
						flag = true;
					}
					catch (Exception ex)
					{
						flag = false;
						errorMsg = ex.Message;
					}
					list2.Add(new HotPlugDetailExportResult
					{
						IsSucceed = flag,
						ErrorMsg = errorMsg,
						FileFullName = item2,
						FileRelativeName = text2
					});
				}
				list.Add(new HotPlugExportResult((HotPlugInfo)(object)item, list2));
			}
			using StreamWriter streamWriter = new StreamWriter(zipArchive.CreateEntry("hotplugsprofile.json").Open());
			Profile val2 = new Profile();
			HotPlugInfo[] hotPlugs = (HotPlugInfo[])(object)list.ToArray();
			val2.HotPlugs = hotPlugs;
			string value = JsonSerializer.Serialize<Profile>(val2, PackageBuilder.writtenJsonSerializerOptions);
			streamWriter.Write(value);
		}
		return new ExportResult
		{
			PackageFullName = text,
			Results = list
		};
	}

	public async Task<ExportResult> ExportAsync(IEnumerable<string> hotPlugIds, string path)
	{
		if (!hotPlugIds.Any() || string.IsNullOrWhiteSpace(path))
		{
			return new ExportResult();
		}
		Registry registry = _package.Registry;
		IEnumerable<RegistryHotPlugInfo> enumerable = ((registry == null) ? null : registry.RegistryInfos?.Where((RegistryHotPlugInfo o) => hotPlugIds.Contains(((HotPlugInfo)o).HotPlugId)));
		Dictionary<string, IEnumerable<string>> dictionary = _package.HotPlugFiles?.Where((KeyValuePair<string, IEnumerable<string>> o) => hotPlugIds.Contains(o.Key))?.ToDictionary((KeyValuePair<string, IEnumerable<string>> k) => k.Key, (KeyValuePair<string, IEnumerable<string>> v) => v.Value);
		if (enumerable == null || !enumerable.Any() || dictionary == null || !dictionary.Any())
		{
			return new ExportResult();
		}
		List<HotPlugExportResult> results = new List<HotPlugExportResult>();
		string compressionFileFullName = Path.Combine(path, PackageBuilder.CompressionFileName);
		using (FileStream fileStream = new FileStream(compressionFileFullName, FileMode.Create, FileAccess.ReadWrite))
		{
			using ZipArchive archive = new ZipArchive(fileStream, ZipArchiveMode.Update);
			foreach (RegistryHotPlugInfo item in enumerable)
			{
				if (string.IsNullOrWhiteSpace(((HotPlugInfo)item).HotPlugId) || !dictionary.ContainsKey(((HotPlugInfo)item).HotPlugId) || !dictionary[((HotPlugInfo)item).HotPlugId].Any() || string.IsNullOrWhiteSpace(((HotPlugInfo)item).HotPlugName))
				{
					continue;
				}
				List<HotPlugDetailExportResult> list = new List<HotPlugDetailExportResult>();
				foreach (string item2 in dictionary[((HotPlugInfo)item).HotPlugId])
				{
					string errorMsg = null;
					string text = null;
					bool isSucceed;
					try
					{
						text = Path.Combine(((HotPlugInfo)item).HotPlugName, Path.GetRelativePath(_package.RegistryPath, item2));
						archive.CreateEntryFromFile(item2, text);
						isSucceed = true;
					}
					catch (Exception ex)
					{
						isSucceed = false;
						errorMsg = ex.Message;
					}
					list.Add(new HotPlugDetailExportResult
					{
						IsSucceed = isSucceed,
						ErrorMsg = errorMsg,
						FileFullName = item2,
						FileRelativeName = text
					});
				}
				results.Add(new HotPlugExportResult((HotPlugInfo)(object)item, list));
			}
			ZipArchiveEntry zipArchiveEntry = archive.CreateEntry("hotplugsprofile.json");
			using StreamWriter writer = new StreamWriter(zipArchiveEntry.Open());
			Profile val = new Profile();
			HotPlugInfo[] hotPlugs = (HotPlugInfo[])(object)results.ToArray();
			val.HotPlugs = hotPlugs;
			string value = JsonSerializer.Serialize<Profile>(val, PackageBuilder.writtenJsonSerializerOptions);
			await writer.WriteAsync(value);
		}
		return new ExportResult
		{
			PackageFullName = compressionFileFullName,
			Results = results
		};
	}
}
