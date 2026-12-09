using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.DeviceStats.Abstractions.Services;
using CMS.Unit.DeviceStats.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.DeviceStats.Controllers.V1;

/// <summary>
/// 状态记录控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/device-stats/records")]
[ApiVersion("1.0")]
public class StateController : ControllerBase
{
	private readonly IDataService _dataService;

	/// <summary>
	/// 构造器
	/// </summary>
	/// <param name="dataService">数据服务</param>
	public StateController(IDataService dataService)
	{
		_dataService = dataService;
	}

	/// <summary>
	/// 获取待录入的状态记录
	/// </summary>
	/// <returns></returns>
	[HttpGet("pending")]
	[ProducesResponseType(typeof(IEnumerable<IDictionary<string, object>>), 200)]
	public async Task<IActionResult> GetPendingAsync()
	{
		return Ok(await _dataService.GetPendingAsync());
	}

	/// <summary>
	/// 获得最近100条状态记录中前5种状态原因的统计数据
	/// </summary>
	/// <returns>IActionResult</returns>
	[HttpGet("recent-stats")]
	[ProducesResponseType(typeof(IEnumerable<StateReasonStatsDto>), 200)]
	public async Task<IActionResult> GetRecentStatsAsync(string state)
	{
		return Ok(await _dataService.GetRecentStatsAsync(state));
	}

	/// <summary>
	/// 更新指定状态记录的类别及原因
	/// </summary>
	/// <param name="dto">DTO</param>
	/// <returns></returns>
	[HttpPut("reason")]
	public async Task<IActionResult> UpdateReasonAsync([FromBody] StateUpdateReasonDto dto)
	{
		await _dataService.UpdateReasonAsync(dto);
		return Ok();
	}
}
