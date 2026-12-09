using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.DeviceStats.Abstractions.Services;
using CMS.Unit.DeviceStats.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.DeviceStats.Controllers.V1;

/// <summary>
/// 设备状态设置控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/device-stats/states")]
[ApiVersion("1.0")]
public class DeviceStateController : ControllerBase
{
	private readonly IDeviceStateService _deviceStateService;

	/// <summary>
	/// 构造器
	/// </summary>
	/// <param name="deviceStateService">设备状态服务</param>
	public DeviceStateController(IDeviceStateService deviceStateService)
	{
		_deviceStateService = deviceStateService;
	}

	/// <summary>
	/// 获得所有设备状态
	/// </summary>
	/// <returns>IActionResult</returns>
	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<DeviceStateDto>), 200)]
	public async Task<IActionResult> GetAllAsync()
	{
		return Ok(await _deviceStateService.GetAllAsync());
	}

	/// <summary>
	/// 保存所有设备状态
	/// </summary>
	/// <param name="dtos">设备状态DTO列表</param>
	/// <returns>IActionResult</returns>
	[HttpPut]
	[ProducesResponseType(typeof(IEnumerable<DeviceStateDto>), 200)]
	public async Task<IActionResult> SaveAllAsync(IEnumerable<DeviceStateDto> dtos)
	{
		return Ok(await _deviceStateService.SaveAllAsync(dtos));
	}

	/// <summary>
	/// 删除指定ID的设备状态
	/// </summary>
	/// <param name="id">ID</param>
	/// <returns>IActionResult</returns>
	[HttpDelete("{id}")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> DeleteAsync(Guid id)
	{
		await _deviceStateService.DeleteAsync(id);
		return Ok();
	}
}
