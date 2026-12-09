using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CMS.Unit.DeviceStats.Abstractions.Services;
using CMS.Unit.DeviceStats.Models.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.DeviceStats.Controllers.V1;

/// <summary>
/// 设备统计配置信息控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/device-stats/devices")]
[ApiVersion("1.0")]
public class DeviceStatsInfoController : ControllerBase
{
	private readonly IDeviceStatsInfoService _deviceStatsInfoService;

	/// <summary>
	/// 构造器
	/// </summary>
	/// <param name="deviceStatsInfoService">设备统计配置信息服务</param>
	public DeviceStatsInfoController(IDeviceStatsInfoService deviceStatsInfoService)
	{
		_deviceStatsInfoService = deviceStatsInfoService;
	}

	/// <summary>
	/// 获得全部设备统计配置信息
	/// </summary>
	/// <returns>IActionResult</returns>
	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<DeviceStatsInfoDto>), 200)]
	public async Task<IActionResult> GetAllAsync()
	{
		return Ok(await _deviceStatsInfoService.GetAllAsync());
	}

	/// <summary>
	/// 全量保存设备统计配置信息，包括新增、更新、删除
	/// </summary>
	/// <param name="dtos">设备统计配置信息DTO列表</param>
	/// <returns>IActionResult</returns>
	[HttpPut]
	[ProducesResponseType(typeof(IEnumerable<DeviceStatsInfoDto>), 200)]
	public async Task<IActionResult> SaveAllAsync(IEnumerable<DeviceStatsInfoDto> dtos)
	{
		return Ok(await _deviceStatsInfoService.SaveAllAsync(dtos));
	}

	/// <summary>
	/// 删除指定ID的设备统计配置信息
	/// </summary>
	/// <param name="id">ID</param>
	/// <returns>IActionResult</returns>
	[HttpDelete("{id}")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> DeleteAsync(Guid id)
	{
		await _deviceStatsInfoService.DeleteAsync(id);
		return Ok();
	}

	/// <summary>
	/// 导出设备统计配置信息
	/// </summary>
	/// <returns>IActionResult</returns>
	[HttpGet("export")]
	public async Task<IActionResult> ExportAsync()
	{
		Stream stream = await _deviceStatsInfoService.ExportAsync();
		HttpContext.Response.RegisterForDispose(stream);
		return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"device-stats.{DateTime.Now:yyyy-MM-dd HH:mm:ss}.xlsx");
	}

	/// <summary>
	/// 导入设备统计配置信息
	/// </summary>
	/// <param name="file">文件</param>
	/// <returns>IActionResult</returns>
	[HttpPost("import")]
	[ProducesResponseType(typeof(IEnumerable<DeviceStatsInfoDto>), 200)]
	public async Task<IActionResult> ImportAsync(IFormFile file)
	{
		using Stream stream = file.OpenReadStream();
		return Ok(await _deviceStatsInfoService.ImportAsync(stream));
	}
}
