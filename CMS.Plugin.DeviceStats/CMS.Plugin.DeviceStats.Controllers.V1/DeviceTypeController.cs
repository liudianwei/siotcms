using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.DeviceStats.Abstractions.Services;
using CMS.Unit.DeviceStats.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.DeviceStats.Controllers.V1;

/// <summary>
/// 设备分类控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/device-stats/types")]
[ApiVersion("1.0")]
public class DeviceTypeController : ControllerBase
{
	private readonly IDeviceTypeService _deviceTypeService;

	/// <summary>
	/// 构造器
	/// </summary>
	/// <param name="deviceTypeService">设备分类服务</param>
	public DeviceTypeController(IDeviceTypeService deviceTypeService)
	{
		_deviceTypeService = deviceTypeService;
	}

	/// <summary>
	/// 获得所有设备分类
	/// </summary>
	/// <returns>IActionResult</returns>
	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<DeviceTypeDto>), 200)]
	public async Task<IActionResult> GetAllAsync()
	{
		return Ok(await _deviceTypeService.GetAllAsync());
	}

	/// <summary>
	/// 全量保存设备分类，包含新增、更新和删除
	/// </summary>
	/// <param name="dtos">设备分类DTO列表</param>
	/// <returns>IActionResult</returns>
	[HttpPut]
	[ProducesResponseType(typeof(IEnumerable<DeviceTypeDto>), 200)]
	public async Task<IActionResult> SaveAllAsync([FromBody] IEnumerable<DeviceTypeDto> dtos)
	{
		return Ok(await _deviceTypeService.SaveAllAsync(dtos));
	}

	/// <summary>
	/// 创建设备分类
	/// </summary>
	/// <param name="name">名称</param>
	/// <returns>IActionResult</returns>
	[HttpPost]
	[ProducesResponseType(typeof(DeviceTypeDto), 200)]
	public async Task<IActionResult> CreateAsync([FromBody] string name)
	{
		return Ok(await _deviceTypeService.CreateAsync(name));
	}

	/// <summary>
	/// 根据ID更新设备分类
	/// </summary>
	/// <param name="id">设备分类ID</param>
	/// <param name="dto">设备分类DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPut("{id}")]
	[ProducesResponseType(typeof(DeviceTypeDto), 200)]
	public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] DeviceTypeDto dto)
	{
		dto.Id = id;
		return Ok(await _deviceTypeService.UpdateAsync(dto));
	}

	/// <summary>
	/// 根据ID删除设备分类
	/// </summary>
	/// <param name="id">设备分类ID</param>
	/// <returns>IActionResult</returns>
	[HttpDelete("{id}")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> DeleteAsync(Guid id)
	{
		await _deviceTypeService.DeleteAsync(id);
		return Ok();
	}
}
