using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CMS.Plugin.LogManagement.Controllers.Base;
using CMS.Unit.Log.Models;
using CMS.Unit.Log.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.LogManagement.Controllers;

[Route("api/v{version:apiVersion}/[controller]")]
public class LogController : LogControllerBase
{
	private IQueryLogService _queryLogService;

	private IExportLogService _exportLogService;

	public LogController(IQueryLogService queryLogService, IExportLogService exportLogService)
	{
		_queryLogService = queryLogService;
		_exportLogService = exportLogService;
	}

	/// <summary>
	/// 获取登录日志
	/// </summary>
	/// <param name="startTime"></param>
	/// <param name="stopTime"></param>
	/// <param name="keyWord"></param>
	/// <param name="first"></param>
	/// <returns></returns>
	[HttpGet]
	[Route("loginlog")]
	public async Task<IActionResult> GetLoginLogs([FromQuery] DateTime startTime, [FromQuery] DateTime stopTime, [FromQuery] string? keyWord, [FromQuery] bool first)
	{
		return Ok(await _queryLogService.GetLoginLogsLazy(startTime, stopTime, keyWord, first));
	}

	/// <summary>
	/// 导出登录日志
	/// </summary>
	/// <param name="startTime"></param>
	/// <param name="stopTime"></param>
	/// <param name="keyWord"></param>
	/// <returns></returns>
	[HttpGet]
	[Route("loginlog/file")]
	public async Task<IActionResult> ExportLoginLogs([FromQuery] DateTime startTime, [FromQuery] DateTime stopTime, [FromQuery] string? keyWord)
	{
		IEnumerable<LoginLogGetDTO> logs = await _queryLogService.GetLoginLogs(startTime, stopTime, keyWord);
		Stream stream = await _exportLogService.ExportLoginLogs(logs);
		HttpContext.Response.RegisterForDisposeAsync(stream);
		return File(stream, "application/octet-stream", "logs.xlsx");
	}

	/// <summary>
	/// 获取设备日志
	/// </summary>
	/// <param name="dto">查询参数</param>
	/// <param name="first"></param>
	/// <returns></returns>
	[HttpGet]
	[Route("devicelog")]
	public async Task<IActionResult> GetDeviceLogs([FromQuery] DeviceLogQueryDTO dto, [FromQuery] bool first)
	{
		return Ok(await _queryLogService.GetDeviceLogsLazy(dto, first));
	}

	/// <summary>
	/// 导出设备日志
	/// </summary>
	/// <param name="dto">查询参数</param>
	/// <returns></returns>
	[HttpGet]
	[Route("devicelog/file")]
	public async Task<IActionResult> ExportDeviceLogs([FromQuery] DeviceLogQueryDTO dto)
	{
		IEnumerable<DeviceLogGetDTO> logs = await _queryLogService.GetDeviceLogs(dto);
		Stream stream = await _exportLogService.ExportDeviceLogs(logs);
		HttpContext.Response.RegisterForDisposeAsync(stream);
		return File(stream, "application/octet-stream", "logs.xlsx");
	}

	/// <summary>
	/// 获取模块日志
	/// </summary>
	/// <param name="moduleKey"></param>
	/// <param name="startTime"></param>
	/// <param name="stopTime"></param>
	/// <param name="keyWord"></param>
	/// <param name="first"></param>
	/// <returns></returns>
	[HttpGet]
	[Route("modulelog")]
	public async Task<IActionResult> GetModuleLogs([FromQuery] string moduleKey, [FromQuery] DateTime startTime, [FromQuery] DateTime stopTime, [FromQuery] string? keyWord, [FromQuery] bool first)
	{
		return Ok(await _queryLogService.GetModuleLogsLazy(startTime, stopTime, moduleKey, keyWord, first));
	}

	/// <summary>
	/// 导出模块日志
	/// </summary>
	/// <param name="moduleKey"></param>
	/// <param name="startTime"></param>
	/// <param name="stopTime"></param>
	/// <param name="keyWord"></param>
	/// <returns></returns>
	[HttpGet]
	[Route("modulelog/file")]
	public async Task<IActionResult> ExportModuleLogs([FromQuery] string moduleKey, [FromQuery] DateTime startTime, [FromQuery] DateTime stopTime, [FromQuery] string? keyWord)
	{
		IEnumerable<ModuleLogGetDTO> logs = await _queryLogService.GetModuleLogs(startTime, stopTime, moduleKey, keyWord);
		Stream stream = await _exportLogService.ExportModuleLogs(logs);
		HttpContext.Response.RegisterForDisposeAsync(stream);
		return File(stream, "application/octet-stream", "logs.xlsx");
	}
}
