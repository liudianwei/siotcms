using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Unit.Trend.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Trend;

/// <summary>
/// 曲线
/// </summary>
public class CurveController : AdvControllerBase
{
	private readonly ICurveService _service;

	/// <summary>
	///
	/// </summary>
	/// <param name="service"></param>
	/// <exception cref="T:System.ArgumentNullException"></exception>
	public CurveController(ICurveService service)
	{
		_service = service ?? throw new ArgumentNullException("service");
	}

	/// <summary>
	/// 查询曲线组下的曲线
	/// </summary>
	/// <param name="id">查询的曲线组Id</param>
	/// <param name="keyword">查询关键字（匹配名称）</param>
	/// <returns></returns>
	[HttpGet("{id}")]
	[ProducesResponseType(typeof(CurveDto), 200)]
	public async Task<IActionResult> Query(int id, string? keyword)
	{
		return Ok((await _service.GetByGroupIdAsync(id)).Where((CurveDto e) => string.IsNullOrWhiteSpace(keyword) || e.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)));
	}

	/// <summary>
	/// 查询多个曲线组下的曲线
	/// </summary>
	/// <param name="ids">曲线组ID列表</param>
	/// <param name="keyword">查询关键字（匹配名称）</param>
	/// <returns></returns>
	[HttpGet]
	[ProducesResponseType(typeof(CurveDto), 200)]
	public async Task<IActionResult> QueryMore([FromQuery] IEnumerable<int> ids, string? keyword)
	{
		return Ok((await _service.GetByGroupIdsAsync(ids)).Where((CurveDto e) => string.IsNullOrWhiteSpace(keyword) || e.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)));
	}

	/// <summary>
	/// 添加曲线
	/// </summary>
	/// <param name="dtos">待添加的列表</param>
	/// <returns></returns>
	[HttpPost]
	[ProducesResponseType(typeof(List<CurveDto>), 200)]
	public async Task<IActionResult> Add(List<CurveCreateDto> dtos)
	{
		return Ok(await _service.AddAsync(dtos));
	}

	/// <summary>
	/// 更新曲线
	/// </summary>
	/// <param name="dtos">待更新的列表</param>
	/// <returns></returns>
	[HttpPut]
	[ProducesResponseType(typeof(List<CurveDto>), 200)]
	public async Task<IActionResult> Update(List<CurveUpdateDto> dtos)
	{
		return Ok(await _service.UpdateAsync(dtos));
	}

	/// <summary>
	/// 删除曲线
	/// </summary>
	/// <param name="ids">待删除的曲线Id列表</param>
	/// <returns></returns>
	[HttpDelete]
	public async Task<IActionResult> Delete(IEnumerable<int> ids)
	{
		await _service.DeleteAsync(ids);
		return Ok();
	}

	/// <summary>
	/// 移动曲线
	/// </summary>
	/// <param name="dto">移动的配置</param>
	/// <returns></returns>
	[HttpPost("move")]
	public async Task<IActionResult> Move(CurveMoveDto dto)
	{
		await _service.MoveAsync(dto);
		return Ok();
	}
}
