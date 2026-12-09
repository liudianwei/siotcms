using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using CMS.Plugin.View.Models;
using CMS.Plugin.View.Services;
using CMS.Unit.View.Abstractions;
using CMS.Unit.View.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MimeMapping;

namespace CMS.Explorer.Plugin.View.Controllers.V1;

/// <summary>
/// 图片控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/view/[controller]")]
[Route("api/v{version:apiVersion}/view/image")]
[ApiVersion("1.0")]
public class ResourceController : ControllerBase
{
	private readonly IViewImageGalleryService _imageService;

	public ResourceController(IViewImageGalleryService imageService)
	{
		_imageService = imageService;
	}

	/// <summary>
	/// 从key获取名字
	/// </summary>
	/// <param name="key"></param>
	/// <param name="projectImageService"></param>
	/// <returns></returns>
	[HttpGet("name/{key}")]
	public async Task<IActionResult> GetName([FromRoute] string key, [FromServices] IViewProjectResourceService projectImageService)
	{
		return Ok((await projectImageService.GetNameAsync(key)) ?? key);
	}

	/// <summary>
	/// 创建图片源从body
	/// </summary>
	/// <param name="fn">文件名</param>
	/// <param name="type">类型 0=图片 1=音频,2=视频配置</param>
	/// <returns>图片Key</returns>
	[HttpPost("frombody")]
	[ProducesDefaultResponseType(typeof(string))]
	public async Task<IActionResult> CreateProjectResourceFromBody([FromBody] string data, [FromServices] IViewProjectResourceService projectImageService, [FromQuery] string? fn = null, [FromQuery] ViewResourceType type = ViewResourceType.Image)
	{
		if (string.IsNullOrEmpty(fn))
		{
			fn = Guid.NewGuid().ToString();
		}
		byte[] bytes = Encoding.UTF8.GetBytes(data);
		string imageKey = $"{Guid.NewGuid()}.json";
		await projectImageService.CreateResourceAsync(imageKey, fn, bytes, type);
		if (Request.Path.ToString().Contains("/view/image"))
		{
			return Ok(imageKey);
		}
		return Ok(new { imageKey, fn });
	}

	/// <summary>
	/// 创建图片源
	/// </summary>
	/// <param name="fn">文件名</param>
	/// <param name="type">类型 0=图片 1=音频,2=视频配置</param>
	/// <returns>图片Key</returns>
	[HttpPost]
	[ProducesDefaultResponseType(typeof(string))]
	public async Task<IActionResult> CreateProjectResource(IFormFile formFile, [FromServices] IViewProjectResourceService projectImageService, [FromQuery] string? fn = null, [FromQuery] ViewResourceType type = ViewResourceType.Image)
	{
		if (string.IsNullOrEmpty(fn))
		{
			fn = Guid.NewGuid().ToString();
		}
		byte[] imageBytes = new byte[formFile.Length];
		using (Stream fs = formFile.OpenReadStream())
		{
			await fs.ReadAsync(imageBytes);
		}
		string imageKey = $"{Guid.NewGuid()}{Path.GetExtension(formFile.FileName)}";
		await projectImageService.CreateResourceAsync(imageKey, fn, imageBytes, type);
		if (Request.Path.ToString().Contains("/view/image"))
		{
			return Ok(imageKey);
		}
		return Ok(new { imageKey, fn });
	}

	/// <summary>
	/// 从图库创建图片源
	/// </summary>
	/// <returns>图片Key</returns>
	[HttpPost("fromgallery")]
	[ProducesDefaultResponseType(typeof(string))]
	public async Task<IActionResult> CreateProjecResourceFromGallery([FromBody] ViewGalleryImageDTO galleryImageDTO, [FromServices] IViewProjectResourceService projectImageService)
	{
		string groupFile = _imageService.GetGroupFile(galleryImageDTO.GroupKey, galleryImageDTO.ImageKey);
		if (!System.IO.File.Exists(groupFile))
		{
			return NotFound(galleryImageDTO.ImageKey);
		}
		byte[] array = await System.IO.File.ReadAllBytesAsync(groupFile);
		string imageKey = DataHelper.GetDataMD5(array) + Path.GetExtension(galleryImageDTO.ImageKey);
		await projectImageService.CreateResourceAsync(imageKey, Path.GetFileName(galleryImageDTO.ImageKey), array, ViewResourceType.Image);
		if (Request.Path.ToString().Contains("/view/image"))
		{
			return Ok(imageKey);
		}
		return Ok(new
		{
			imageKey = imageKey,
			fn = Path.GetFileName(galleryImageDTO.ImageKey)
		});
	}

	/// <summary>
	/// 删除图片源
	/// </summary>
	/// <param name="file">图片Key</param>
	/// <param name="projectImageService"></param>
	/// <returns></returns>
	[HttpDelete("{file}")]
	public async Task<IActionResult> DeleteResource([FromRoute] string file, [FromServices] IViewProjectResourceService projectImageService)
	{
		await projectImageService.DeleteResourceAsync(file);
		return Ok();
	}

	/// <summary>
	/// 更新资源
	/// </summary>
	/// <param name="file"></param>
	/// <param name="projectImageService"></param>
	/// <returns></returns>
	[HttpPost("update")]
	public async Task<IActionResult> UpdateResource([FromQuery] string key, [FromBody] string content, [FromServices] IViewProjectResourceService projectImageService)
	{
		return Ok(await projectImageService.UpdateResourceAsync(key, Encoding.UTF8.GetBytes(content)));
	}

	/// <summary>
	/// 更新名字
	/// </summary>
	/// <param name="key"></param>
	/// <param name="name"></param>
	/// <param name="projectImageService"></param>
	/// <returns></returns>
	[HttpPost("updatename")]
	public async Task<IActionResult> UpdateName([FromQuery] string key, [FromBody] string name, [FromServices] IViewProjectResourceService projectImageService)
	{
		return Ok(await projectImageService.UpdateNameAsync(key, name));
	}

	/// <summary>
	/// 获取图片
	/// </summary>
	/// <param name="file">图片Key</param>
	/// <param name="projectImageService"></param>
	/// <returns></returns>
	[HttpGet("{file}")]
	public async Task<IActionResult> GetResource([FromRoute] string file, [FromServices] IViewProjectResourceService projectImageService)
	{
		byte[] fileContents = await projectImageService.GetResourceAsync(file);
		string mimeMapping = MimeUtility.GetMimeMapping(file);
		return File(fileContents, mimeMapping);
	}

	/// <summary>
	/// 获取图片
	/// </summary>
	/// <param name="file">图片Key</param>
	/// <param name="projectImageService"></param>
	/// <returns></returns>
	[HttpGet("string/{file}")]
	public async Task<IActionResult> GetResourceAsString([FromRoute] string file, [FromServices] IViewProjectResourceService projectImageService)
	{
		byte[] bytes = await projectImageService.GetResourceAsync(file);
		return Content(Encoding.UTF8.GetString(bytes));
	}

	/// <summary>
	/// 获取资源列表
	/// </summary>
	/// <param name="file">图片Key</param>
	/// <param name="projectImageService"></param>
	/// <returns></returns>
	[HttpGet("list")]
	public async Task<IActionResult> ListResource([FromServices] IViewProjectResourceService projectImageService, [FromQuery] ViewResourceType resourceType = ViewResourceType.All, [FromQuery] string? fn = null)
	{
		return Ok(await projectImageService.SearchResourceListAsync(fn, resourceType));
	}
}
