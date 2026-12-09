using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.DeviceStats.Abstractions.Services;
using CMS.Unit.DeviceStats.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.DeviceStats.Controllers.V1;

/// <summary>
/// 状态类别控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/device-stats/state-types")]
[ApiVersion("1.0")]
public class StateTypeController : ControllerBase
{
	private readonly IStateTypeService _stateTypeService;

	/// <summary>
	/// 构造器
	/// </summary>
	/// <param name="stateTypeService">状态类别服务</param>
	public StateTypeController(IStateTypeService stateTypeService)
	{
		_stateTypeService = stateTypeService;
	}

	/// <summary>
	/// 获得所有状态类别
	/// </summary>
	/// <returns>IActionResult</returns>
	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<StateTypeDto>), 200)]
	public async Task<IActionResult> GetAllAsync()
	{
		return Ok(await _stateTypeService.GetAllAsync());
	}

	/// <summary>
	/// 全量保存状态类别，包含新增、更新和删除
	/// </summary>
	/// <param name="dtos">状态类别DTO列表</param>
	/// <returns>IActionResult</returns>
	[HttpPut]
	[ProducesResponseType(typeof(IEnumerable<StateTypeDto>), 200)]
	public async Task<IActionResult> SaveAllAsync([FromBody] IEnumerable<StateTypeDto> dtos)
	{
		return Ok(await _stateTypeService.SaveAllAsync(dtos));
	}

	/// <summary>
	/// 创建状态类别
	/// </summary>
	/// <param name="name">名称</param>
	/// <returns>IActionResult</returns>
	[HttpPost]
	[ProducesResponseType(typeof(StateTypeDto), 200)]
	public async Task<IActionResult> CreateAsync([FromBody] string name)
	{
		return Ok(await _stateTypeService.CreateAsync(name));
	}

	/// <summary>
	/// 根据ID更新状态类别
	/// </summary>
	/// <param name="id">状态类别ID</param>
	/// <param name="dto">状态类别DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPut("{id}")]
	[ProducesResponseType(typeof(StateTypeDto), 200)]
	public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] StateTypeDto dto)
	{
		dto.Id = id;
		return Ok(await _stateTypeService.UpdateAsync(dto));
	}

	/// <summary>
	/// 根据ID删除状态类别
	/// </summary>
	/// <param name="id">状态类别ID</param>
	/// <returns>IActionResult</returns>
	[HttpDelete("{id}")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> DeleteAsync(Guid id)
	{
		await _stateTypeService.DeleteAsync(id);
		return Ok();
	}
}
