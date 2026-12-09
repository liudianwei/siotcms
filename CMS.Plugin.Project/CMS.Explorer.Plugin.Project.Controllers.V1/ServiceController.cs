using System.Linq;
using System.Threading.Tasks;
using CMS.Environment;
using CMS.Explorer.Plugin.Project.Models;
using CMS.Framework.Authorization;
using CMS.Framework.Authorization.Enums;
using CMS.Project;
using CMS.Project.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Explorer.Plugin.Project.Controllers.V1;

/// <summary>
/// 工程服务控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/project/[controller]")]
[ApiVersion("1.0")]
public class ServiceController : ControllerBase
{
	private readonly IProjectAccessor _projectAccessor;

	private readonly IProjectRunner _projectRunner;

	private readonly IProjectServiceRunner _projectServiceRunner;

	private readonly IAuthorizationInfoService _authorizationInfoService;

	private readonly AppEnvironment _appEnvironment;

	/// <summary>
	/// 工程服务控制器
	/// </summary>
	public ServiceController(IProjectAccessor projectAccessor, IProjectRunner projectRunner, IProjectServiceRunner projectServiceRunner, IAuthorizationInfoService authorizationInfoService, AppEnvironment appEnvironment)
	{
		_projectAccessor = projectAccessor;
		_projectRunner = projectRunner;
		_projectServiceRunner = projectServiceRunner;
		_authorizationInfoService = authorizationInfoService;
		_appEnvironment = appEnvironment;
	}

	/// <summary>
	/// 获取服务信息
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	public async Task<IActionResult> GetServiceInfos()
	{
		CMS.Project.Project project = await _projectAccessor.GetProjectAsync();
		if (project == null)
		{
			return NotFound();
		}
		bool isRunning = _projectRunner.Current?.Info.Id == project.Info.Id;
		IOrderedEnumerable<IProjectService> source = _projectServiceRunner.Services.OrderByDescending((IProjectService x) => x.Priority);
		return Ok(source.Select((IProjectService x) => new ServiceInfoDTO
		{
			Key = x.Key,
			Description = x.Description,
			State = (isRunning ? x.State : ProjectServiceState.Stopped),
			IsAuth = ((_authorizationInfoService.Status == AuthorizationStatus.Active) ? Enumerable.Contains(_authorizationInfoService.Services, x.Key) : (!x.AuthRequired))
		}));
	}

	/// <summary>
	/// 获取指定服务信息
	/// </summary>
	/// <returns></returns>
	[HttpGet("{key}")]
	public async Task<IActionResult> GetServiceInfo(string key)
	{
		CMS.Project.Project project = await _projectAccessor.GetProjectAsync();
		if (project == null)
		{
			return NotFound();
		}
		bool flag = _projectRunner.Current?.Info.Id == project.Info.Id;
		IProjectService projectService = _projectServiceRunner.Services.FirstOrDefault((IProjectService x) => x.Key == key);
		if (projectService == null)
		{
			return NotFound();
		}
		return Ok(new ServiceInfoDTO
		{
			Key = projectService.Key,
			Description = projectService.Description,
			State = (flag ? projectService.State : ProjectServiceState.Stopped),
			IsAuth = (_authorizationInfoService.Status == AuthorizationStatus.Active && Enumerable.Contains(_authorizationInfoService.Services, projectService.Key))
		});
	}

	/// <summary>
	/// 启动所有服务
	/// </summary>
	/// <returns></returns>
	[HttpPost("start")]
	public async Task<IActionResult> StartServices()
	{
		CMS.Project.Project project = await _projectAccessor.GetProjectAsync();
		if (project == null)
		{
			return NotFound();
		}
		if (_appEnvironment.RunMode == AppMode.Vision)
		{
			return Ok();
		}
		if (!(_projectRunner.Current?.Info.Id == project.Info.Id))
		{
			await _projectRunner.RunAsync(project, upgrade: false);
		}
		(bool, string) tuple = await _projectServiceRunner.StartServiceAsync();
		if (tuple.Item1)
		{
			return Ok();
		}
		return BadRequest(tuple.Item2);
	}

	/// <summary>
	/// 启动服务
	/// </summary>
	/// <returns></returns>
	[HttpPost("{key}/start")]
	public async Task<IActionResult> StartService(string key)
	{
		CMS.Project.Project project = await _projectAccessor.GetProjectAsync();
		if (project == null)
		{
			return NotFound();
		}
		if (_appEnvironment.RunMode == AppMode.Vision)
		{
			return Ok();
		}
		if (!(_projectRunner.Current?.Info.Id == project.Info.Id))
		{
			await _projectRunner.RunAsync(project, upgrade: false);
		}
		if (await _projectServiceRunner.GetServiceState(key) == ProjectServiceState.Stopped)
		{
			(bool, string) tuple = await _projectServiceRunner.StartServiceAsync(key);
			if (tuple.Item1)
			{
				return Ok();
			}
			return BadRequest(tuple.Item2);
		}
		return Ok();
	}

	/// <summary>
	/// 停止所有服务
	/// </summary>
	/// <returns></returns>
	[HttpPost("stop")]
	public async Task<IActionResult> StopServices()
	{
		CMS.Project.Project project = await _projectAccessor.GetProjectAsync();
		if (project == null)
		{
			return NotFound();
		}
		if (_appEnvironment.RunMode == AppMode.Vision)
		{
			return Ok();
		}
		if (!(_projectRunner.Current?.Info.Id == project.Info.Id))
		{
			return Ok();
		}
		(bool, string) tuple = await _projectServiceRunner.StopServiceAsync();
		if (tuple.Item1)
		{
			return Ok();
		}
		return BadRequest(tuple.Item2);
	}

	/// <summary>
	/// 停止服务
	/// </summary>
	/// <returns></returns>
	[HttpPost("{key}/stop")]
	public async Task<IActionResult> StopService(string key)
	{
		CMS.Project.Project project = await _projectAccessor.GetProjectAsync();
		if (project == null)
		{
			return NotFound();
		}
		if (_appEnvironment.RunMode == AppMode.Vision)
		{
			return Ok();
		}
		if (!(_projectRunner.Current?.Info.Id == project.Info.Id))
		{
			return Ok();
		}
		(bool, string) tuple = await _projectServiceRunner.StopServiceAsync(key);
		if (tuple.Item1)
		{
			return Ok();
		}
		return BadRequest(tuple.Item2);
	}

	/// <summary>
	/// 重启所有服务
	/// </summary>
	/// <returns></returns>
	[HttpPost("restart")]
	public async Task<IActionResult> RestartServices()
	{
		CMS.Project.Project project = await _projectAccessor.GetProjectAsync();
		if (project == null)
		{
			return NotFound();
		}
		if (_appEnvironment.RunMode == AppMode.Vision)
		{
			return Ok();
		}
		if (!(_projectRunner.Current?.Info.Id == project.Info.Id))
		{
			return Ok();
		}
		(bool, string) tuple = await _projectServiceRunner.ReloadServiceAsync();
		if (tuple.Item1)
		{
			return Ok();
		}
		return BadRequest(tuple.Item2);
	}

	/// <summary>
	/// 重启服务
	/// </summary>
	/// <returns></returns>
	[HttpPost("{key}/restart")]
	public async Task<IActionResult> RestartService(string key)
	{
		CMS.Project.Project project = await _projectAccessor.GetProjectAsync();
		if (project == null)
		{
			return NotFound();
		}
		if (_appEnvironment.RunMode == AppMode.Vision)
		{
			return Ok();
		}
		if (!(_projectRunner.Current?.Info.Id == project.Info.Id))
		{
			return Ok();
		}
		(bool, string) tuple = await _projectServiceRunner.ReloadServiceAsync(key);
		if (tuple.Item1)
		{
			return Ok();
		}
		return BadRequest(tuple.Item2);
	}
}
