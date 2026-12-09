using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Trend.Abstractions.Abstractions;
using CMS.Unit.Trend.Abstractions.CurveAnalysis;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Trend;

/// <summary>
/// 曲线分析
/// </summary>
public class CurveAnalysisController : AdvControllerBase
{
	private readonly ICurveAnalysisService _service;

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="service">曲线分析服务</param>
	public CurveAnalysisController(ICurveAnalysisService service)
	{
		_service = service ?? throw new ArgumentNullException("service");
	}

	/// <summary>
	/// 获得曲线的分析列表
	/// </summary>
	/// <param name="curveId">曲线ID</param>
	/// <returns>IActionResult</returns>
	[HttpGet("by-curve/{curveId}")]
	[ProducesResponseType(typeof(IEnumerable<CurveAnalysisDto>), 200)]
	public async Task<IActionResult> GetListByCurve(int curveId)
	{
		return Ok(await _service.GetListByCurveAsync(curveId));
	}

	/// <summary>
	/// 创建曲线分析
	/// </summary>
	/// <param name="dto">创建DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPost]
	[ProducesResponseType(typeof(CurveAnalysisDto), 200)]
	public async Task<IActionResult> CreateAsync(CurveAnalysisCreateDto dto)
	{
		return Ok(await _service.AddAsync(dto));
	}

	/// <summary>
	/// 修改曲线分析
	/// </summary>
	/// <param name="dto">修改DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPut]
	public async Task<IActionResult> UpdateAsync(CurveAnalysisUpdateDto dto)
	{
		return Ok(await _service.UpdateAsync(dto));
	}

	/// <summary>
	/// 同步曲线分析
	/// </summary>
	/// <param name="dto">同步DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPost("copy")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> CopyAsync(CurveAnalysisCopyDto dto)
	{
		await _service.CopyAsync(dto);
		return Ok();
	}

	/// <summary>
	/// 删除曲线分析
	/// </summary>
	/// <param name="ids">曲线分析ID列表</param>
	/// <returns>IActionResult</returns>
	[HttpDelete]
	public async Task<IActionResult> DeleteAsync([FromQuery] IEnumerable<int> ids)
	{
		await _service.DeleteAsync(ids);
		return Ok();
	}
}
