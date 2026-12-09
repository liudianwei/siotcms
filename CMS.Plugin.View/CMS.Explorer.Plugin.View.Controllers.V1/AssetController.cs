using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.Plugin.View.Models;
using CMS.Plugin.View.Services;
using CMS.Unit.View.Abstractions;
using CMS.Unit.View.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MimeMapping;

namespace CMS.Explorer.Plugin.View.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/view/[controller]")]
[Route("api/v{version:apiVersion}/view/image")]
[ApiVersion("1.0")]
public class AssetController : ControllerBase
{
	private readonly AssetService _assetService;

	private const string AssetEnabledKey = "assetEnabled";

	private static readonly IReadOnlyDictionary<string, string> KeyNameMappings = new Dictionary<string, string>
	{
		{ "1_2 圆.cmsr", "1/2 圆.cmsr" },
		{ "1_2 弧.cmsr", "1/2 弧.cmsr" },
		{ "1_4 切.cmsr", "1/4 切.cmsr" },
		{ "1_4 环.cmsr", "1/4 环.cmsr" }
	};

	public AssetController(AssetService assetService)
	{
		_assetService = assetService;
	}

	/// <summary>
	/// 获取资源树
	/// </summary>
	/// <param name="groupPath">分组路径</param>
	/// <param name="keyword">查询关键字</param>
	/// <param name="type">资源类型</param>
	/// <returns></returns>
	[HttpGet("gallery/tree")]
	[ProducesDefaultResponseType(typeof(ViewAssetTreeDTO))]
	public async Task<IActionResult> List([FromQuery] string? groupPath, [FromQuery] string? keyword, [FromQuery] AssetType? type)
	{
		ViewImageTreeItem[] source = await _assetService.SearchAssetAsync(groupPath, keyword, type);
		IEnumerable<ViewImageTreeGroupDTO> source2 = source.Select((ViewImageTreeItem p) => new ViewImageTreeGroupDTO
		{
			GroupKey = p.Key,
			GroupName = p.Name
		});
		IEnumerable<ViewAssetTreeItemDTO> source3 = source.SelectMany((ViewImageTreeItem g) => g.Items?.Select((ViewImage i) => new ViewAssetTreeItemDTO
		{
			GroupKey = g.Key,
			GroupName = g.Name,
			ImageKey = i.Key,
			ImageName = (KeyNameMappings.TryGetValue(i.Key, out string value) ? value : i.Name),
			IndexJson = ((ViewAsset)i).IndexJson
		}) ?? Array.Empty<ViewAssetTreeItemDTO>());
		return Ok(new ViewAssetTreeDTO
		{
			Groups = source2.ToArray(),
			Values = source3.ToArray()
		});
	}

	/// <summary>
	/// 创建资源组
	/// </summary>
	/// <param name="groupKey">分组类型</param>
	/// <param name="groupName">组名</param>
	/// <returns></returns>
	[HttpPost("gallery")]
	[ProducesDefaultResponseType(typeof(string))]
	public async Task<IActionResult> CreateGroup([FromBody] string groupName, [FromQuery] string? groupKey)
	{
		return Ok(await _assetService.CreateGroupAsync(groupKey, groupName));
	}

	/// <summary>
	/// 从资源库创建资源
	/// </summary>
	/// <param name="galleryImageDTO"></param>
	/// <param name="projectImageService"></param>
	/// <returns></returns>
	[HttpPost("fromgallery")]
	[ProducesDefaultResponseType(typeof(List<string>))]
	public async Task<IActionResult> CreateProjectAssetFromGallery([FromBody] ViewGalleryImageDTO galleryImageDTO, [FromServices] IViewProjectResourceService projectImageService)
	{
		string filePath = _assetService.GetFilePath(galleryImageDTO.GroupKey, galleryImageDTO.ImageKey);
		if (!System.IO.File.Exists(filePath))
		{
			return NotFound(galleryImageDTO.ImageKey);
		}
		List<string> map = new List<string>();
		if (Path.GetExtension(filePath) == ".cmsr")
		{
			string path = filePath.Substring(0, filePath.Length - ".cmsr".Length);
			foreach (string item in Directory.EnumerateFiles(path))
			{
				if (Enumerable.Contains(AssetService.ImageExtensions, Path.GetExtension(item)))
				{
					byte[] contentBytes = await System.IO.File.ReadAllBytesAsync(item);
					string fileName = Path.GetFileName(item);
					map.Add(fileName);
					await projectImageService.CreateResourceAsync(fileName, Path.GetFileName(item), contentBytes, ViewResourceType.Image);
				}
			}
		}
		else
		{
			byte[] array = await System.IO.File.ReadAllBytesAsync(filePath);
			string item = DataHelper.GetDataMD5(array) + Path.GetExtension(galleryImageDTO.ImageKey);
			await projectImageService.CreateResourceAsync(item, Path.GetFileName(galleryImageDTO.ImageKey), array, ViewResourceType.Image);
			map.Add(item);
		}
		return Ok(map);
	}

	/// <summary>
	/// 获取图片
	/// </summary>
	/// <param name="file">图片Key</param>
	/// <param name="projectImageService"></param>
	/// <returns></returns>
	[HttpGet("file/{file}")]
	public async Task<IActionResult> GetResource([FromRoute] string file, [FromServices] IViewProjectResourceService projectImageService)
	{
		byte[] fileContents = await projectImageService.GetResourceAsync(file);
		string mimeMapping = MimeUtility.GetMimeMapping(file);
		return File(fileContents, mimeMapping);
	}

	/// <summary>
	/// 上传资源至资源组路径
	/// </summary>
	/// <param name="group">组名称</param>
	/// <param name="formFiles"></param>
	/// <returns></returns>
	[HttpPost("gallery")]
	[ProducesDefaultResponseType(typeof(List<string>))]
	public async Task<IActionResult> UploadAssets([FromQuery] string group, IFormFileCollection? formFiles)
	{
		return Ok(await _assetService.UploadAsync(group, formFiles));
	}

	/// <summary>
	/// 获取资源组下资源文件
	/// </summary>
	/// <param name="group">组</param>
	/// <param name="file">资源文件</param>
	/// <returns></returns>
	[HttpGet("gallery/{file}")]
	public IActionResult GetGroupFile([FromQuery] string group, [FromRoute] string file)
	{
		string filePath = _assetService.GetFilePath(group, file);
		if (!System.IO.File.Exists(filePath))
		{
			return NotFound(file);
		}
		string mimeMapping = MimeUtility.GetMimeMapping(filePath);
		return PhysicalFile(filePath, mimeMapping);
	}

	/// <summary>
	/// 删除资源组和组下所有资源
	/// </summary>
	/// <param name="group">组名</param>
	/// <returns></returns>
	[HttpDelete("gallery")]
	public async Task<IActionResult> DeleteGroup([FromQuery] string group)
	{
		await _assetService.DeleteGroupAsync(group);
		return Ok();
	}

	/// <summary>
	/// 删除资源组下指定资源文件
	/// </summary>
	/// <param name="group">组名</param>
	/// <param name="file">资源文件名称</param>
	/// <returns></returns>
	[HttpDelete("gallery/{file}")]
	public async Task<IActionResult> DeleteGroupFile([FromQuery] string group, [FromRoute] string file)
	{
		await _assetService.DeleteGroupFileAsync(group, file);
		return Ok();
	}

	/// <summary>
	/// 重命名资源组
	/// </summary>
	/// <param name="group">组名</param>
	/// <param name="newName">新组名</param>
	/// <returns></returns>
	[HttpPut("gallery/rename")]
	[ProducesDefaultResponseType(typeof(bool))]
	public async Task<IActionResult> RenameGroup([FromQuery] string group, [FromBody] string newName)
	{
		if (string.IsNullOrEmpty(newName))
		{
			return BadRequest();
		}
		return Ok(await _assetService.RenameGroupAsync(group, newName));
	}

	/// <summary>
	/// 重命名资源组下资源文件
	/// </summary>
	/// <param name="group">组名</param>
	/// <param name="file">资源文件名称</param>
	/// <param name="newName">新显示名称</param>
	/// <returns></returns>
	[HttpPut("gallery/{file}/rename")]
	[ProducesDefaultResponseType(typeof(bool))]
	public async Task<IActionResult> RenameAsset([FromQuery] string group, [FromRoute] string file, [FromBody] string newName)
	{
		if (string.IsNullOrEmpty(newName))
		{
			return BadRequest();
		}
		return Ok(await _assetService.RenameAssetAsync(group, file, newName));
	}

	/// <summary>
	/// 移动资源文件到另一资源组
	/// </summary>
	/// <param name="group">原组名</param>
	/// <param name="file">资源文件名称</param>
	/// <param name="newGroup">新显示名称</param>
	/// <returns></returns>
	[HttpPut("gallery/{file}/move")]
	[ProducesDefaultResponseType(typeof(bool))]
	public async Task<IActionResult> MoveAsset([FromQuery] string group, [FromRoute] string file, [FromBody] string newGroup)
	{
		if (string.IsNullOrEmpty(newGroup))
		{
			return BadRequest();
		}
		return Ok(await _assetService.MoveAssetAsync(group, file, newGroup));
	}

	/// <summary>
	/// 移动资源文件到另一资源组
	/// </summary>
	/// <param name="group">原组名</param>
	/// <param name="file">资源文件名称</param>
	/// <param name="newGroup">新显示名称</param>
	/// <returns></returns>
	[HttpPut("gallery/move")]
	[ProducesDefaultResponseType(typeof(bool))]
	public async Task<IActionResult> MoveAssets([FromQuery] string newGroup, [FromBody] List<ViewGalleryImageDTO> assets)
	{
		if (string.IsNullOrEmpty(newGroup))
		{
			return BadRequest();
		}
		List<ViewAssetTreeItemDTO> result = new List<ViewAssetTreeItemDTO>();
		foreach (ViewGalleryImageDTO asset in assets)
		{
			result.Add(await _assetService.MoveAssetAsync(asset.GroupKey, asset.ImageKey, newGroup));
		}
		return Ok(result);
	}

	/// <summary>
	/// 导出分组
	/// </summary>
	/// <param name="group">分组Id</param>
	/// <returns></returns>
	[HttpGet("gallery/export")]
	public async Task<IActionResult> Export([FromQuery] string? group)
	{
		return PhysicalFile(await _assetService.ExportGroupFileAsync(group), "application/zip", group + ".cmsr");
	}

	/// <summary>
	/// 导入分组
	/// </summary>
	/// <param name="group">分组id</param>
	/// <param name="formFiles"></param>
	/// <returns></returns>
	[HttpGet("gallery/import")]
	[RequestSizeLimit(1073741824L)]
	public async Task<IActionResult> Import([FromQuery] string? group, IFormFileCollection? formFiles)
	{
		if (formFiles == null || formFiles.Count == 0)
		{
			return BadRequest();
		}
		string path = Guid.NewGuid().ToString("N");
		string tmp = Path.Combine(Path.GetTempPath(), path);
		using (FileStream fs = System.IO.File.Create(tmp))
		{
			using Stream tfs = formFiles[0].OpenReadStream();
			await tfs.CopyToAsync(fs);
		}
		return Ok(await _assetService.ImportGroupFileAsync(group, tmp));
	}

	/// <summary>
	/// 获取分组的结构
	/// </summary>
	/// <param name="group">分组key</param>
	/// <param name="keyword">搜索关键词</param>
	/// <returns></returns>
	[HttpGet("gallery/struct")]
	public IActionResult Struct([FromQuery] string? group, [FromQuery] string? keyword, [FromServices] IServiceScopeFactory serviceScopeFactory)
	{
		ViewStructInfo viewStructInfo = _assetService.GetStruct(group, keyword);
		if (string.IsNullOrEmpty(group) || !group.StartsWith("官方"))
		{
			return Ok(viewStructInfo);
		}
		List<string> result = GetEnabledAssets(serviceScopeFactory).Result;
		if (result.Count == 0)
		{
			return Ok(viewStructInfo);
		}
		SetEnables(viewStructInfo, result);
		return Ok(viewStructInfo);
	}

	private void SetEnables(ViewStructInfo group, List<string> enableGroups)
	{
		if (!enableGroups.Contains(group.Key))
		{
			group.Enable = false;
		}
		foreach (ViewStructInfo next in group.Nexts)
		{
			SetEnables(next, enableGroups);
		}
	}

	private async Task<List<string>> GetEnabledAssets(IServiceScopeFactory serviceScopeFactory)
	{
		List<string> enabledAssets = new List<string>();
		using (IServiceScope scope = serviceScopeFactory.CreateScope())
		{
			ViewSettings viewSettings = await (from x in scope.ServiceProvider.GetRequiredService<ConfigDbContext>().Set<ViewSettings>()
				where x.Key == "assetEnabled"
				select x).FirstOrDefaultAsync();
			if (viewSettings == null)
			{
				return enabledAssets;
			}
			List<string> collection = JsonSerializer.Deserialize<List<string>>(viewSettings.Value);
			enabledAssets.AddRange(collection);
		}
		return enabledAssets;
	}
}
