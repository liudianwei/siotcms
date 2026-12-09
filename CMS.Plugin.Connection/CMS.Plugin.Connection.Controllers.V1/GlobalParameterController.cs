using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Connection.Controllers.V1;

/// <summary>
/// 全局参数配置控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/globalparameter")]
[ApiVersion("1.0")]
public class GlobalParameterController : ControllerBase
{
	private readonly IGlobalParameterService _globalParameterService;

	/// <summary>
	/// 构造器
	/// </summary>
	/// <param name="globalParameterService">全局参数服务</param>
	public GlobalParameterController(IGlobalParameterService globalParameterService)
	{
		_globalParameterService = globalParameterService;
	}

	/// <summary>
	/// 查询全局参数列表
	/// </summary>
	/// <param name="dto">查询参数</param>
	/// <returns>IActionResult</returns>
	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<GlobalParameterDto>), 200)]
	public async Task<IActionResult> GetListAsync([FromQuery] GlobalParameterQueryDto dto)
	{
		return Ok(await _globalParameterService.GetListAsync(dto));
	}

	/// <summary>
	/// 获得全局参数
	/// </summary>
	/// <param name="id">ID</param>
	/// <returns>IActionResult</returns>
	[HttpGet("{id}")]
	[ProducesResponseType(typeof(GlobalParameterDto), 200)]
	public async Task<IActionResult> GetAsync(Guid id)
	{
		return Ok(await _globalParameterService.GetOneAsync(id));
	}

	/// <summary>
	/// 创建全局参数
	/// </summary>
	/// <param name="dto">创建DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPost]
	[ProducesResponseType(typeof(GlobalParameterDto), 200)]
	public async Task<IActionResult> CreateAsync(GlobalParameterCreateDto dto)
	{
		return Ok(await _globalParameterService.CreateAsync(dto));
	}

	/// <summary>
	/// 更新全局参数
	/// </summary>
	/// <param name="id">ID</param>
	/// <param name="dto">更新DTO</param>
	/// <returns></returns>
	[HttpPut("{id}")]
	[ProducesResponseType(typeof(GlobalParameterDto), 200)]
	public async Task<IActionResult> UpdateAsync(Guid id, GlobalParameterUpdateDto dto)
	{
		dto.Id = id;
		return Ok(await _globalParameterService.UpdateAsync(dto));
	}

	/// <summary>
	/// 启用指定的全局参数
	/// </summary>
	/// <param name="id">ID</param>
	/// <returns>全局参数DTO</returns>
	[HttpPut("{id}/enable")]
	[ProducesResponseType(typeof(GlobalParameterDto), 200)]
	public async Task<IActionResult> EnableAsync(Guid id)
	{
		return Ok(await _globalParameterService.SaveEnabledAsync(id, enabled: true));
	}

	/// <summary>
	/// 停用指定的全局参数
	/// </summary>
	/// <param name="id">ID</param>
	/// <returns>全局参数DTO</returns>
	[HttpPut("{id}/disable")]
	[ProducesResponseType(typeof(GlobalParameterDto), 200)]
	public async Task<IActionResult> DisableAsync(Guid id)
	{
		return Ok(await _globalParameterService.SaveEnabledAsync(id, enabled: false));
	}

	/// <summary>
	/// 全量更新全局参数
	/// </summary>
	/// <param name="dto">批量更新DTO</param>
	/// <returns>全局参数列表</returns>
	[HttpPut("batch")]
	[ProducesResponseType(typeof(IEnumerable<GlobalParameterDto>), 200)]
	public async Task<IActionResult> SaveListAsync(GlobalParameterBatchSaveDto dto)
	{
		return Ok(await _globalParameterService.SaveListAsync(dto));
	}

	/// <summary>
	/// 移动指定的全局参数
	/// </summary>
	/// <param name="id">被移动的全局参数</param>
	/// <param name="dto">移动参数</param>
	/// <returns>IActionResult</returns>
	[HttpPut("{id}/move")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> MoveAsync(Guid id, [FromBody] UpdateSortDto dto)
	{
		if (!dto.Upper)
		{
			await _globalParameterService.MoveToLower(id, dto.ReferenceId);
		}
		else
		{
			await _globalParameterService.MoveToUpper(id, dto.ReferenceId);
		}
		return Ok();
	}

	/// <summary>
	/// 删除全局参数
	/// </summary>
	/// <param name="id">ID</param>
	/// <returns>IActionResult</returns>
	[HttpDelete("{id}")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> DeleteAsync(Guid id)
	{
		await _globalParameterService.DeleteAsync(id);
		return Ok();
	}

	/// <summary>
	/// 删除多个全局参数
	/// </summary>
	/// <param name="ids">ID列表</param>
	/// <returns>IActionResult</returns>
	[HttpDelete]
	[ProducesResponseType(200)]
	public async Task<IActionResult> DeleteManyAsync([FromQuery] IEnumerable<Guid> ids)
	{
		await _globalParameterService.DeleteManyAsync(ids);
		return Ok();
	}
}
