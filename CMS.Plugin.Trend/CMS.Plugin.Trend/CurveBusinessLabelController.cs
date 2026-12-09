using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Trend.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Trend;

/// <summary>
/// 曲线业务标签
/// </summary>
public class CurveBusinessLabelController : AdvControllerBase
{
	private readonly ICurveBusinessLabelService _service;

	/// <summary>
	///
	/// </summary>
	/// <param name="service"></param>
	/// <exception cref="T:System.ArgumentNullException"></exception>
	public CurveBusinessLabelController(ICurveBusinessLabelService service)
	{
		_service = service ?? throw new ArgumentNullException("service");
	}

	/// <summary>
	/// 查询曲线组下的业务标签
	/// </summary>
	/// <param name="id">查询的曲线组Id</param>
	/// <returns></returns>
	[HttpGet("{id}")]
	[ProducesResponseType(typeof(CurveBusinessLabelDto), 200)]
	public async Task<IActionResult> Query(int id)
	{
		return Ok(await _service.GetByGroupIdAsync(id));
	}

	/// <summary>
	/// 查询曲线组下的业务标签
	/// </summary>
	/// <param name="ids">查询的曲线组Id数组</param>
	/// <returns></returns>
	[HttpGet]
	[ProducesResponseType(typeof(CurveBusinessLabelDto), 200)]
	public async Task<IActionResult> QueryMore([FromQuery] IEnumerable<int> ids)
	{
		return Ok(await _service.GetByGroupIdsAsync(ids));
	}
}
