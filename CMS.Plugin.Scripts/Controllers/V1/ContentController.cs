using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using CMS.Plugin.Scripts.Models;
using CMS.Unit.Scripts.Abstractions;
using CMS.Unit.Scripts.Models;
using CMS.Unit.Scripts.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Scripts.Controllers.V1;

/// <summary>
/// 脚本节点控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/scripts/[controller]")]
[ApiVersion("1.0")]
public class ContentController : ControllerBase
{
	private class CopyRequest
	{
		public readonly Func<Stream> BufferGetter;

		public readonly string Name;

		public CopyRequest(Func<Stream> bufferGetter, string name)
		{
			BufferGetter = bufferGetter;
			Name = name;
		}
	}

	private class NodeWithView
	{
		public ScriptsNode? Node { get; set; }

		public ScriptsFullInfo? ViewFullInfo { get; set; }
	}

	private readonly IScriptsNodeService _nodeService;

	private readonly IScriptsInfoService _infoService;

	private readonly IScriptsProjectResourceService _viewProjectImageService;

	private static readonly SemaphoreSlim _contentSaveLock = new SemaphoreSlim(1);

	private static readonly Regex imgRgx = new Regex("[^/\\\\()'\"`.,\\s]+?(\\.jpg|\\.jpeg|\\.png|\\.gif|\\.svg|\\.mp3|\\.wav)", RegexOptions.IgnoreCase | RegexOptions.Multiline);

	public ContentController(IScriptsNodeService nodeService, IScriptsInfoService infoService, IScriptsProjectResourceService viewProjectImageService)
	{
		_nodeService = nodeService;
		_infoService = infoService;
		_viewProjectImageService = viewProjectImageService;
	}

	/// <summary>
	/// 获取脚本
	/// </summary>
	/// <returns></returns>
	[HttpGet("{id}")]
	public async Task<IActionResult> GetView(long id)
	{
		if (await _nodeService.FindNodeAsync(id) == null)
		{
			return NotFound(new
			{
				code = 404,
				msg = "脚本不存在"
			});
		}
		return Ok(await _infoService.FindViewAsync(id));
	}

	/// <summary>
	/// 导入脚本
	/// </summary>
	/// <param name="id"></param>
	/// <param name="collection"></param>
	/// <returns></returns>
	[HttpPost("import")]
	public async Task<IActionResult> Import(IFormFileCollection collection)
	{
		if (collection.Count == 0)
		{
			return BadRequest(new
			{
				code = 404,
				msg = "不存在内容"
			});
		}
		ScriptsNodeTreeItem[] array = await _nodeService.GetTreeAsync(null);
		int lastIndex = 0;
		if (array.Length != 0)
		{
			lastIndex = array.Max((ScriptsNodeTreeItem x) => x.Sort) + 1;
		}
		List<IFormFile> list = collection.Where((IFormFile x) => x.FileName.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)).ToList();
		foreach (IFormFile item in list)
		{
			using Stream s = item.OpenReadStream();
			using ZipArchive zip = new ZipArchive(s, ZipArchiveMode.Read, leaveOpen: false, Encoding.UTF8);
			ZipArchiveEntry zipArchiveEntry = zip.Entries.FirstOrDefault((ZipArchiveEntry x) => x.Name == "[Content-Type].order");
			IEnumerable<ZipArchiveEntry> enumerable = zip.Entries.Where((ZipArchiveEntry x) => x.Name.EndsWith(".zip"));
			if (zipArchiveEntry != null)
			{
				using StreamReader streamReader = new StreamReader(zipArchiveEntry.Open());
				string[] strs = streamReader.ReadToEnd().Split(System.Environment.NewLine);
				enumerable = enumerable.OrderBy((ZipArchiveEntry x) =>
				{
					int num = Array.IndexOf(strs, x);
					return (num == -1) ? int.MaxValue : num;
				});
			}
			if (enumerable.Any())
			{
				foreach (ZipArchiveEntry item2 in enumerable)
				{
					using ZipArchive archive = new ZipArchive(item2.Open(), ZipArchiveMode.Read);
					await CopyViewAsync(archive, item2.Name, lastIndex, item2.LastWriteTime.DateTime);
					lastIndex++;
				}
				continue;
			}
			string text = Path.GetFileNameWithoutExtension(item.FileName) + ".csx";
			NodeWithView nwv = null;
			using (Stream utf8Json = (from x in zip.Entries
				group x by x.FullName.Replace('/', '\\')).ToDictionary((IGrouping<string, ZipArchiveEntry> x) => x.Key, (IGrouping<string, ZipArchiveEntry> x) => x.First())[item.FileName + "\\" + text].Open())
			{
				nwv = JsonSerializer.Deserialize<NodeWithView>(utf8Json);
			}
			List<CopyRequest> images = (from x in zip.Entries
				where Path.GetExtension(x.Name) != ".csx"
				select new CopyRequest(() => x.Open(), x.Name)).ToList();
			await CopyViewAsync(nwv, images, item.Name, lastIndex, zip.Entries[0].LastWriteTime.DateTime);
			lastIndex++;
		}
		return Ok();
	}

	private ScriptsResourceType GetViewResourceType(string name)
	{
		string extension = Path.GetExtension(name);
		if (extension.Equals(".mp3", StringComparison.OrdinalIgnoreCase) || extension.Equals(".wav", StringComparison.OrdinalIgnoreCase))
		{
			return ScriptsResourceType.Audio;
		}
		return ScriptsResourceType.Image;
	}

	private async Task CopyViewAsync(NodeWithView nwv, List<CopyRequest> images, string viewName, int lastIndex, DateTime createTime)
	{
		foreach (CopyRequest image in images)
		{
			using Stream val = image.BufferGetter();
			using MemoryStream mem = new MemoryStream();
			val.CopyTo(mem);
			mem.Position = 0L;
			string name = image.Name;
			string key = image.Name;
			if (image.Name.Contains('@'))
			{
				string[] array = image.Name.Split('@');
				key = array[0];
				name = array[1];
			}
			await _viewProjectImageService.CreateResourceAsync(key, name, mem.ToArray(), GetViewResourceType(name));
		}
		ScriptsFullInfo content = nwv.ViewFullInfo;
		nwv.Node.Id = 0L;
		nwv.Node.ParentId = null;
		string name2 = nwv.Node.Name;
		List<string> startWithNames = _nodeService.GetStartWithNames(name2);
		if (startWithNames.Any((string x) => x == name2))
		{
			throw new Exception("本次导入失败，" + name2 + "已存在，请检查！");
		}
		for (; startWithNames.Contains(name2); name2 += "-1")
		{
		}
		nwv.Node.Name = name2;
		nwv.Node.Sort = lastIndex++;
		ScriptsNode? node = nwv.Node;
		DateTime createTime2 = (nwv.Node.UpdateTime = createTime);
		node.CreateTime = createTime2;
		long newId = await _nodeService.CreateNodeAsync(nwv.Node);
		await _contentSaveLock.WaitAsync();
		try
		{
			ScriptsInfo viewInfo = new ScriptsInfo
			{
				Id = newId,
				Content = content.Content,
				Permissions = content.Permissions,
				Statistics = content.Statistics,
				HasEvent = content.HasEvent
			};
			await _infoService.UpdateViewAsync(viewInfo);
		}
		finally
		{
			_contentSaveLock.Release();
		}
	}

	private async Task CopyViewAsync(ZipArchive archive, string viewName, int lastIndex, DateTime createTime)
	{
		string text = Path.GetFileNameWithoutExtension(viewName) + ".csx";
		NodeWithView nwv = null;
		Dictionary<string, ZipArchiveEntry> dictionary = (from x in archive.Entries
			group x by x.FullName.Replace('/', '\\')).ToDictionary((IGrouping<string, ZipArchiveEntry> x) => x.Key, (IGrouping<string, ZipArchiveEntry> x) => x.First());
		string key = viewName + "\\" + text;
		if (!dictionary.ContainsKey(key))
		{
			return;
		}
		using (Stream stream = dictionary[viewName + "\\" + text].Open())
		{
			nwv = JsonSerializer.Deserialize<NodeWithView>(new StreamReader(stream).ReadToEnd());
		}
		await CopyViewAsync(nwv, (from x in archive.Entries
			where Path.GetExtension(x.Name) != ".csx"
			select new CopyRequest(() => x.Open(), x.Name)).ToList(), viewName, lastIndex, createTime);
	}

	private void ParseImgIds(HashSet<string> container, string json)
	{
		foreach (Match item in imgRgx.Matches(json))
		{
			container.Add(item.Value);
		}
	}

	/// <summary>
	/// 导出脚本
	/// </summary>
	/// <param name="ids"></param>
	/// <returns></returns>
	[HttpPost("export")]
	public async Task<IActionResult> Export([FromBody] long[] ids)
	{
		using MemoryStream mem = new MemoryStream();
		using (ZipArchive zip = new ZipArchive(mem, ZipArchiveMode.Create, leaveOpen: true, Encoding.UTF8))
		{
			StringBuilder sb = new StringBuilder();
			foreach (long id in ids)
			{
				if (await _nodeService.FindNodeAsync(id) == null)
				{
					return NotFound(new
					{
						code = 404,
						msg = $"脚本不存在{id}"
					});
				}
				using MemoryStream submem = new MemoryStream();
				HashSet<string> images = new HashSet<string>();
				ScriptsFullInfo viewInfo = await _infoService.FindViewAsync(id);
				string name = viewInfo.Name.ToString() + ".zip";
				using (ZipArchive subZip = new ZipArchive(submem, ZipArchiveMode.Create, leaveOpen: true, Encoding.UTF8))
				{
					ParseImgIds(images, viewInfo.Content);
					ScriptsNode node = await _nodeService.FindNodeAsync(id);
					byte[] array = JsonSerializer.SerializeToUtf8Bytes(new NodeWithView
					{
						ViewFullInfo = viewInfo,
						Node = node
					});
					using (Stream stream = subZip.CreateEntry(Path.Combine(name, viewInfo.Name.ToString() + ".csx")).Open())
					{
						stream.Write(array, 0, array.Length);
					}
					sb.AppendLine(name);
					foreach (string item in images)
					{
						ScriptsResource scriptsResource = await _viewProjectImageService.GetResourceRawAsync(item);
						if (scriptsResource != null)
						{
							string path = scriptsResource.Key + "@" + scriptsResource.Name;
							using Stream stream2 = subZip.CreateEntry(Path.Combine(name, path)).Open();
							stream2.Write(scriptsResource.Content, 0, scriptsResource.Content.Length);
						}
					}
				}
				submem.Flush();
				using Stream destination = zip.CreateEntry(name).Open();
				submem.Position = 0L;
				submem.CopyTo(destination);
			}
			using Stream stream3 = zip.CreateEntry("[Content-Type].order").Open();
			using StreamWriter streamWriter = new StreamWriter(stream3);
			streamWriter.Write(sb.ToString());
		}
		mem.Flush();
		return File(mem.ToArray(), "application/zip", "backup.zip");
	}

	/// <summary>
	/// 保存脚本
	/// </summary>
	/// <returns></returns>
	[HttpPut("{id}")]
	public async Task<IActionResult> UpdateNode(long id, ScriptsContentDTO? content)
	{
		if (content == null)
		{
			return BadRequest();
		}
		await _contentSaveLock.WaitAsync();
		try
		{
			ScriptsInfo viewInfo = new ScriptsInfo
			{
				Id = id,
				Content = content.Content,
				Permissions = content.Permissions,
				Statistics = content.Statistics,
				HasEvent = content.HasEvent
			};
			await _infoService.UpdateViewAsync(viewInfo);
		}
		finally
		{
			_contentSaveLock.Release();
		}
		return Ok(id);
	}
}
