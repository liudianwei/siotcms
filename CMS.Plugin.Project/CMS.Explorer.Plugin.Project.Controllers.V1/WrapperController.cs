using System;
using System.IO;
using System.Threading.Tasks;
using CMS.Explorer.Plugin.Project.Models;
using CMS.Explorer.Plugin.Project.Repositories;
using CMS.Project;
using CMS.Project.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MimeMapping;

namespace CMS.Explorer.Plugin.Project.Controllers.V1;

/// <summary>
/// 工程包装控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/project")]
[ApiVersion("1.0")]
public class WrapperController : ControllerBase
{
	private readonly IProjectInfoRepository _infoRepository;

	private readonly IProjectFile _projectFile;

	public WrapperController(IProjectInfoRepository infoRepository, IProjectFile projectFile)
	{
		_infoRepository = infoRepository;
		_projectFile = projectFile;
	}

	/// <summary>
	/// 导出工程
	/// </summary>
	/// <param name="id">工程id</param>
	/// <param name="withData">是否携带数据</param>
	/// <returns></returns>
	/// <exception cref="T:System.IO.InvalidDataException"></exception>
	[HttpGet("{id}/export")]
	public async Task<IActionResult> ExportProject([FromRoute] long id, [FromServices] IProjectPacker packer)
	{
		CMS.Explorer.Plugin.Project.Models.ProjectInfo projectInfo = await _infoRepository.FindAsync(id);
		if (projectInfo == null)
		{
			return BadRequest();
		}
		CMS.Project.Project project = await _projectFile.GetProjectAsync(projectInfo.Path);
		if (project == null)
		{
			return BadRequest("工程无效");
		}
		string text = Path.Combine(AppContext.BaseDirectory, "temp", Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(text);
		packer.UseProject(project);
		string text2 = await packer.PackAsync(text);
		string mimeMapping = MimeUtility.GetMimeMapping(text2);
		return PhysicalFile(text2, mimeMapping, Path.GetFileName(text2));
	}

	/// <summary>
	/// 还原工程
	/// </summary>
	/// <param name="id">工程id</param>
	/// <param name="formFile"></param>
	/// <returns></returns>
	/// <exception cref="T:System.IO.InvalidDataException"></exception>
	[HttpPost("{id}/import")]
	public async Task<IActionResult> ImportProject([FromRoute] long id, IFormFile formFile, [FromServices] IProjectUnpacker unpacker, [FromServices] IProjectRunner runner, [FromServices] IProjectUpgradedCache upgradedCache)
	{
		if (Path.GetExtension(formFile.FileName) != ".cmsbak")
		{
			return BadRequest("文件后缀" + Path.GetExtension(formFile.FileName) + "无效");
		}
		CMS.Explorer.Plugin.Project.Models.ProjectInfo projectInfo = await _infoRepository.FindAsync(id);
		if (projectInfo == null)
		{
			return BadRequest();
		}
		CMS.Project.Project project = await _projectFile.GetProjectAsync(projectInfo.Path);
		if (project == null)
		{
			return BadRequest("工程无效");
		}
		string text = Path.Combine(AppContext.BaseDirectory, "temp", Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(text);
		string pkgFileName = Path.Combine(text, formFile.FileName);
		using (FileStream fs = System.IO.File.Create(pkgFileName))
		{
			await formFile.CopyToAsync(fs);
		}
		try
		{
			unpacker.UseProject(project);
			await unpacker.UnpackAsync(pkgFileName);
			upgradedCache.Remote(project.Info.Id);
			upgradedCache.SaveCache();
		}
		catch (InvalidDataException ex)
		{
			return BadRequest("无效还原文件: " + ex.Message);
		}
		catch (Exception ex2)
		{
			return BadRequest(ex2.Message);
		}
		return Ok();
	}

	/// <summary>
	/// 校验还原文件id是否匹配
	/// </summary>
	/// <param name="id"></param>
	/// <param name="formFile"></param>
	/// <param name="unpacker"></param>
	/// <returns></returns>
	[HttpPost("{id}/checkprojectidmatch")]
	[ProducesDefaultResponseType(typeof(bool))]
	public async Task<IActionResult> CheckProjectIDMatch([FromRoute] long id, IFormFile formFile, [FromServices] IProjectUnpacker unpacker)
	{
		if (Path.GetExtension(formFile.FileName) != ".cmsbak")
		{
			return BadRequest("文件后缀" + Path.GetExtension(formFile.FileName) + "无效");
		}
		CMS.Explorer.Plugin.Project.Models.ProjectInfo projectInfo = await _infoRepository.FindAsync(id);
		if (projectInfo == null)
		{
			return BadRequest();
		}
		CMS.Project.Project project = await _projectFile.GetProjectAsync(projectInfo.Path);
		if (project == null)
		{
			return BadRequest("工程无效");
		}
		string text = Path.Combine(AppContext.BaseDirectory, "temp", Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(text);
		string pkgFileName = Path.Combine(text, formFile.FileName);
		using (FileStream fs = System.IO.File.Create(pkgFileName))
		{
			await formFile.CopyToAsync(fs);
		}
		bool flag;
		try
		{
			unpacker.UseProject(project);
			flag = await unpacker.CheckFileMatch(pkgFileName);
		}
		catch (InvalidDataException ex)
		{
			return BadRequest("无效还原文件: " + ex.Message);
		}
		catch (Exception ex2)
		{
			return BadRequest(ex2.Message);
		}
		return Ok(flag);
	}
}
