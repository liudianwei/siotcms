using System.IO;
using System.Threading.Tasks;
using CMS.Explorer.Plugin.Project.Models;
using CMS.Explorer.Plugin.Project.Repositories;
using CMS.Project;
using CMS.Project.Abstractions;
using Microsoft.AspNetCore.Mvc;
using MimeMapping;

namespace CMS.Explorer.Plugin.Project.Controllers.V1;

/// <summary>
/// 工程识别码控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/project")]
[ApiVersion("1.0")]
public class InfoController : ControllerBase
{
	private readonly IProjectInfoRepository _infoRepository;

	private readonly IProjectRunner _projectRunner;

	private readonly IProjectStorage _projectStorage;

	private readonly IProjectFile _projectFile;

	public InfoController(IProjectInfoRepository infoRepository, IProjectRunner projectRunner, IProjectStorage projectStorage, IProjectFile projectFile)
	{
		_infoRepository = infoRepository;
		_projectRunner = projectRunner;
		_projectStorage = projectStorage;
		_projectFile = projectFile;
	}

	/// <summary>
	/// 获取工程唯一标识
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpGet("{id}/identity")]
	public async Task<IActionResult> GetProjectIdentity([FromRoute] long id)
	{
		return Ok((await _infoRepository.FindAsync(id))?.Identifier);
	}

	/// <summary>
	/// 获取工程信息
	/// </summary>
	/// <returns></returns>
	[HttpGet("{id}/info")]
	[ProducesResponseType(typeof(CMS.Explorer.Plugin.Project.Models.ProjectInfo), 200)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> GetInfo([FromRoute] long id)
	{
		CMS.Explorer.Plugin.Project.Models.ProjectInfo info;
		if (id == 0L)
		{
			CMS.Project.Project current = _projectRunner.Current;
			if (current == null)
			{
				return NotFound(new
				{
					Code = 404,
					Msg = "工程不存在"
				});
			}
			info = new CMS.Explorer.Plugin.Project.Models.ProjectInfo
			{
				Id = id,
				Name = current.Name,
				Path = current.FilePath,
				Identifier = current.Info.Id
			};
		}
		else
		{
			info = await _infoRepository.FindAsync(id);
			if (info == null || !System.IO.File.Exists(info.Path))
			{
				return NotFound(new
				{
					Code = 404,
					Msg = "工程不存在"
				});
			}
		}
		CMS.Project.Project project = await _projectStorage.GetProjectAsync(info.Identifier);
		if (project == null)
		{
			project = await _projectFile.GetProjectAsync(info.Path);
			if (project == null)
			{
				return NotFound(new
				{
					Code = 404,
					Msg = "工程不存在"
				});
			}
			await _projectStorage.SaveProjectAsync(project.Info.Id, project);
		}
		await _projectRunner.RunAsync(project);
		return Ok(info);
	}

	/// <summary>
	/// 获取工程文件
	/// </summary>
	/// <returns></returns>
	[HttpGet("{id}/file")]
	[ProducesResponseType(200)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> GetFile([FromRoute] long id)
	{
		CMS.Explorer.Plugin.Project.Models.ProjectInfo projectInfo = await _infoRepository.FindAsync(id);
		if (projectInfo == null || !System.IO.File.Exists(projectInfo.Path))
		{
			return NotFound(new
			{
				Code = 404,
				Msg = "工程不存在"
			});
		}
		string mimeMapping = MimeUtility.GetMimeMapping(projectInfo.Path);
		return PhysicalFile(projectInfo.Path, mimeMapping, Path.GetFileName(projectInfo.Path));
	}

	/// <summary>
	/// 获取密码
	/// </summary>
	/// <returns></returns>
	[HttpGet("{id}/password")]
	[ProducesResponseType(200)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> GetPassword([FromRoute] long id)
	{
		CMS.Explorer.Plugin.Project.Models.ProjectInfo projectInfo;
		if (id == 0L)
		{
			CMS.Project.Project current = _projectRunner.Current;
			if (current == null)
			{
				return NotFound(new
				{
					Code = 404,
					Msg = "工程不存在"
				});
			}
			projectInfo = new CMS.Explorer.Plugin.Project.Models.ProjectInfo
			{
				Id = id,
				Name = current.Name,
				Path = current.FilePath,
				Identifier = current.Info.Id
			};
		}
		else
		{
			projectInfo = await _infoRepository.FindAsync(id);
			if (projectInfo == null || !System.IO.File.Exists(projectInfo.Path))
			{
				return NotFound(new
				{
					Code = 404,
					Msg = "工程不存在"
				});
			}
		}
		return Ok(await _projectFile.GetPasswordAsync(projectInfo.Path));
	}

	/// <summary>
	/// 密码
	/// </summary>
	/// <returns></returns>
	[HttpPost("{id}/checkpassword")]
	[ProducesResponseType(200)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> CheckPassword([FromRoute] long id, [FromBody] string password)
	{
		CMS.Explorer.Plugin.Project.Models.ProjectInfo projectInfo;
		if (id == 0L)
		{
			CMS.Project.Project current = _projectRunner.Current;
			if (current == null)
			{
				return NotFound(new
				{
					Code = 404,
					Msg = "工程不存在"
				});
			}
			projectInfo = new CMS.Explorer.Plugin.Project.Models.ProjectInfo
			{
				Id = id,
				Name = current.Name,
				Path = current.FilePath,
				Identifier = current.Info.Id
			};
		}
		else
		{
			projectInfo = await _infoRepository.FindAsync(id);
			if (projectInfo == null || !System.IO.File.Exists(projectInfo.Path))
			{
				return NotFound(new
				{
					Code = 404,
					Msg = "工程不存在"
				});
			}
		}
		return Ok(await _projectFile.CheckPasswordAsync(projectInfo.Path, password));
	}

	/// <summary>
	/// 设置密码
	/// </summary>
	/// <returns></returns>
	[HttpPost("{id}/password")]
	[ProducesResponseType(200)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> SetPassword([FromRoute] long id, [FromBody] string password)
	{
		CMS.Explorer.Plugin.Project.Models.ProjectInfo projectInfo;
		if (id == 0L)
		{
			CMS.Project.Project current = _projectRunner.Current;
			if (current == null)
			{
				return NotFound(new
				{
					Code = 404,
					Msg = "工程不存在"
				});
			}
			projectInfo = new CMS.Explorer.Plugin.Project.Models.ProjectInfo
			{
				Id = id,
				Name = current.Name,
				Path = current.FilePath,
				Identifier = current.Info.Id
			};
		}
		else
		{
			projectInfo = await _infoRepository.FindAsync(id);
			if (projectInfo == null || !System.IO.File.Exists(projectInfo.Path))
			{
				return NotFound(new
				{
					Code = 404,
					Msg = "工程不存在"
				});
			}
		}
		await _projectFile.SetPasswordAsync(projectInfo.Path, password);
		return Ok();
	}
}
