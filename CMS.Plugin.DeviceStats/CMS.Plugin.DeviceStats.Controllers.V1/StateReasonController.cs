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
/// 状态原因控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/device-stats/state-reasons")]
[ApiVersion("1.0")]
public class StateReasonController : ControllerBase
{
	private readonly IStateReasonService _stateReasonService;

	/// <summary>
	/// 构造器
	/// </summary>
	/// <param name="stateReasonService">状态原因服务</param>
	public StateReasonController(IStateReasonService stateReasonService)
	{
		_stateReasonService = stateReasonService;
	}

	/// <summary>
	/// 获得所有状态原因
	/// </summary>
	/// <returns>IActionResult</returns>
	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<StateReasonDto>), 200)]
	public async Task<IActionResult> GetAllAsync()
	{
		return Ok(await _stateReasonService.GetAllAsync());
	}

	/// <summary>
	/// 全量保存状态原因，包含新增、更新和删除
	/// </summary>
	/// <param name="dtos">状态原因DTO列表</param>
	/// <returns>IActionResult</returns>
	[HttpPut]
	[ProducesResponseType(typeof(IEnumerable<StateReasonDto>), 200)]
	public async Task<IActionResult> SaveAllAsync([FromBody] IEnumerable<StateReasonDto> dtos)
	{
		return Ok(await _stateReasonService.SaveAllAsync(dtos));
	}

	/// <summary>
	/// 创建状态原因
	/// </summary>
	/// <param name="dto">DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPost]
	[ProducesResponseType(typeof(StateReasonDto), 200)]
	public async Task<IActionResult> CreateAsync(StateReasonDto dto)
	{
		return Ok(await _stateReasonService.CreateAsync(dto));
	}

	/// <summary>
	/// 调整状态原因
	/// </summary>
	/// <param name="dto">调整DTO</param>
	/// <returns></returns>
	[HttpPut("adjust")]
	[ProducesResponseType(typeof(IEnumerable<StateReasonDto>), 200)]
	public async Task<IActionResult> AdjustAsync(StateReasonAdjustDto dto)
	{
		return Ok(await _stateReasonService.AdjustAsync(dto));
	}

	/// <summary>
	/// 导出状态原因
	/// </summary>
	/// <returns>IActionResult</returns>
	[HttpGet("export")]
	public async Task<IActionResult> ExportAsync()
	{
		Stream stream = await _stateReasonService.ExportAsync();
		HttpContext.Response.RegisterForDispose(stream);
		return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"shutdown-reasons.{DateTime.Now:yyyy-MM-dd HH:mm:ss}.xlsx");
	}

	/// <summary>
	/// 导入状态原因
	/// </summary>
	/// <param name="file">文件</param>
	/// <returns>IActionResult</returns>
	[HttpPut("import")]
	[ProducesResponseType(typeof(IEnumerable<StateReasonDto>), 200)]
	public async Task<IActionResult> ImportAsync(IFormFile file)
	{
		using Stream stream = file.OpenReadStream();
		return Ok(await _stateReasonService.ImportAsync(stream));
	}
}
