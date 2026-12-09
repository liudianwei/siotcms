using System.Threading.Tasks;
using CMS.Unit.DeviceStats.Abstractions.Services;
using CMS.Unit.DeviceStats.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.DeviceStats.Controllers.V1;

/// <summary>
/// 设备运行时长设置控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/device-stats/setting")]
[ApiVersion("1.0")]
public class DeviceStatsSettingController : ControllerBase
{
	private readonly IDeviceStatsSettingService _deviceStatsSettingService;

	/// <summary>
	/// 构造器
	/// </summary>
	/// <param name="deviceStatsSettingService">设备运行时长服务</param>
	public DeviceStatsSettingController(IDeviceStatsSettingService deviceStatsSettingService)
	{
		_deviceStatsSettingService = deviceStatsSettingService;
	}

	/// <summary>
	/// 获得设置
	/// </summary>
	/// <returns>IActionResult</returns>
	[HttpGet]
	[ProducesResponseType(typeof(DeviceStatsSettingDto), 200)]
	public async Task<IActionResult> GetSetting()
	{
		return Ok(await _deviceStatsSettingService.GetSettingAsync());
	}

	/// <summary>
	/// 保存设置
	/// </summary>
	/// <returns>IActionResult</returns>
	[HttpPut]
	[ProducesResponseType(typeof(DeviceStatsSettingDto), 200)]
	public async Task<IActionResult> SaveSetting(DeviceStatsSettingDto dto)
	{
		return Ok(await _deviceStatsSettingService.SaveSettingAsync(dto));
	}
}
