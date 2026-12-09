using System;
using System.Threading.Tasks;
using CMS.Unit.Debugs.Abstractions;
using CMS.Unit.Debugs.Abstractions.Dtos.DataDebug;
using CMS.Unit.Debugs.Abstractions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Debugs.Controller;

/// <summary>
/// 数据调试.
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public class DataDebugController : ControllerBase
{
	private readonly IDataDebugService _dataDebugService;

	/// <summary>
	///
	/// </summary>
	/// <param name="dataDebugService"></param>
	public DataDebugController(IDataDebugService dataDebugService)
	{
		_dataDebugService = dataDebugService;
	}

	/// <summary>
	/// 根据条件获取
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpGet]
	[Authorize]
	public async Task<IActionResult> GetListAsync([FromQuery] DataDebugInput request)
	{
		return Ok(await _dataDebugService.GetListAsync(request));
	}

	/// <summary>
	/// 根据条件导出
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpGet("export")]
	public async Task<IActionResult> ExportAsync([FromQuery] DataDebugExportInput request)
	{
		return File(await _dataDebugService.ExportAsync(request), "text/plain", $"DataDebug_{DateTime.Now:yyyyMMddHHmmss}.txt");
	}

	/// <summary>
	/// 统计条数.
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpGet("count")]
	public async Task<IActionResult> GetCountAsync([FromQuery] DataDebugExportInput request)
	{
		return Ok(await _dataDebugService.GetCountAsync(request));
	}

	/// <summary>
	/// 获取数据调试是否开启.
	/// </summary>
	/// <returns></returns>
	[HttpGet("enabled")]
	[Authorize]
	public IActionResult IsEnabled()
	{
		return Ok(DataDebugAddListRequest.Enabled);
	}
}
