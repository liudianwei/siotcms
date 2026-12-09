using System;
using System.Threading.Tasks;
using CMS.Unit.Debugs.Abstractions;
using CMS.Unit.Debugs.Abstractions.Dtos.EventDebug;
using CMS.Unit.Debugs.Abstractions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Debugs.Controller;

/// <summary>
/// 事件调试.
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public class EventDebugController : ControllerBase
{
	private readonly IEventDebugService _eventDebugService;

	/// <summary>
	///
	/// </summary>
	/// <param name="eventDebugService"></param>
	public EventDebugController(IEventDebugService eventDebugService)
	{
		_eventDebugService = eventDebugService;
	}

	/// <summary>
	/// 根据条件获取
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpGet]
	[Authorize]
	public async Task<IActionResult> GetListAsync([FromQuery] EventDebugInput request)
	{
		return Ok(await _eventDebugService.GetListAsync(request));
	}

	/// <summary>
	/// 根据条件导出
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpGet("export")]
	public async Task<IActionResult> ExportAsync([FromQuery] EventDebugExportInput request)
	{
		return File(await _eventDebugService.ExportAsync(request), "text/plain", $"EventDebug_{DateTime.Now:yyyyMMddHHmmss}.txt");
	}

	/// <summary>
	/// 统计条数.
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpGet("count")]
	public async Task<IActionResult> GetCountAsync([FromQuery] EventDebugExportInput request)
	{
		return Ok(await _eventDebugService.GetCountAsync(request));
	}

	/// <summary>
	/// 获取事件调试是否开启.
	/// </summary>
	/// <returns></returns>
	[HttpGet("enabled")]
	[Authorize]
	public IActionResult IsEnabled()
	{
		return Ok(EventDebugAddListRequest.Enabled);
	}
}
