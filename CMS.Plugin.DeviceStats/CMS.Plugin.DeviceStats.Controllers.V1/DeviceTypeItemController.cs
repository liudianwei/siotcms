using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.DeviceStats.Abstractions.Services;
using CMS.Unit.DeviceStats.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.DeviceStats.Controllers.V1;

/// <summary>
/// 设备分类项控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/device-stats/type-items")]
[ApiVersion("1.0")]
public class DeviceTypeItemController : ControllerBase
{
	private readonly IDeviceTypeItemService _deviceTypeItemService;

	/// <summary>
	/// 构造器
	/// </summary>
	/// <param name="deviceTypeItemService"></param>
	public DeviceTypeItemController(IDeviceTypeItemService deviceTypeItemService)
	{
		_deviceTypeItemService = deviceTypeItemService;
	}

	/// <summary>
	/// 获得所有类别项
	/// </summary>
	/// <returns>IActionResult</returns>
	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<DeviceTypeItemDto>), 200)]
	public async Task<IActionResult> GetAllAsync()
	{
		return Ok(await _deviceTypeItemService.GetAllAsync());
	}

	/// <summary>
	/// 根据类别ID获得类别项列表
	/// </summary>
	/// <param name="typeId">类别ID</param>
	/// <returns>IActionResult</returns>
	[HttpGet("{typeId}")]
	[ProducesResponseType(typeof(IEnumerable<DeviceTypeItemDto>), 200)]
	public async Task<IActionResult> GetListByTypeAsync(Guid typeId)
	{
		return Ok(await _deviceTypeItemService.GetListByTypeAsync(typeId));
	}

	/// <summary>
	/// 全量保存，包含新增、更新、删除
	/// </summary>
	/// <param name="dtos">类别项DTO列表</param>
	/// <returns>IActionResult</returns>
	[HttpPut]
	[ProducesResponseType(typeof(IEnumerable<DeviceTypeItemDto>), 200)]
	public async Task<IActionResult> SaveAllAsync([FromBody] IEnumerable<DeviceTypeItemDto> dtos)
	{
		return Ok(await _deviceTypeItemService.SaveAllAsync(dtos));
	}

	/// <summary>
	/// 删除指定ID的类别项
	/// </summary>
	/// <param name="id">ID</param>
	/// <returns>IActionResult</returns>
	[HttpDelete("{id}")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> DeleteAsync(Guid id)
	{
		await _deviceTypeItemService.DeleteAsync(id);
		return Ok();
	}
}
