using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Unit.Trend.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Trend;

/// <summary>
/// 曲线组
/// </summary>
public class CurveGroupController : AdvControllerBase
{
	private readonly ICurveGroupService _service;

	private readonly ICurveBusinessLabelDataService _curveDataService;

	/// <summary>
	///
	/// </summary>
	/// <param name="service"></param>
	/// <param name="curveDataService"></param>
	/// <exception cref="T:System.ArgumentNullException"></exception>
	public CurveGroupController(ICurveGroupService service, ICurveBusinessLabelDataService curveDataService)
	{
		_service = service ?? throw new ArgumentNullException("service");
		_curveDataService = curveDataService ?? throw new ArgumentNullException("service");
	}

	/// <summary>
	/// 查询曲线组
	/// </summary>
	/// <param name="keyword">曲线组名或者曲线名</param>
	/// <returns></returns>
	[HttpGet]
	[ProducesResponseType(typeof(List<CurveGroupDto>), 200)]
	public async Task<IActionResult> Query(string? keyword)
	{
		return Ok(await _service.GetListAsync(keyword));
	}

	/// <summary>
	/// 查询曲线组
	/// </summary>
	/// <param name="id">曲线组Id</param>
	/// <returns></returns>
	[HttpGet("{id}")]
	[ProducesResponseType(typeof(CurveGroupDto), 200)]
	public async Task<IActionResult> Query(int id)
	{
		return Ok(await _service.GetByIdAsync(id));
	}

	/// <summary>
	/// 添加曲线组
	/// </summary>
	/// <param name="dto">待添加的结构</param>
	/// <returns></returns>
	[HttpPost]
	[ProducesResponseType(typeof(List<CurveGroupDto>), 200)]
	public async Task<IActionResult> Save(CurveGroupCompleteDto dto)
	{
		await _service.SaveAsync(dto);
		return Ok();
	}

	/// <summary>
	/// 删除曲线组
	/// </summary>
	/// <param name="id">曲线组Id</param>
	/// <returns></returns>
	[HttpDelete]
	public async Task<IActionResult> Delete(int id)
	{
		await _service.DeleteAsync(new int[1] { id });
		return Ok();
	}

	/// <summary>
	/// 复制曲线组
	/// </summary>
	/// <param name="id">曲线组Id</param>
	/// <returns></returns>
	[HttpPost("{id}/copy")]
	[ProducesResponseType(typeof(CurveGroupDto), 200)]
	public async Task<IActionResult> Copy(int id)
	{
		return Ok(await _service.CopyAsync(id));
	}

	/// <summary>
	/// 同步业务标签
	/// </summary>
	/// <param name="dto">同步的配置</param>
	/// <returns></returns>
	[HttpPost("sync")]
	public async Task<IActionResult> Sync(CurveSyncDto dto)
	{
		await _service.SyncAsync(dto);
		return Ok();
	}

	/// <summary>
	/// 调序曲线组
	/// </summary>
	/// <param name="dto">调序的配置</param>
	/// <returns></returns>
	[HttpPost("sort")]
	public async Task<IActionResult> Sort(CurveGroupSortDto dto)
	{
		await _service.SortAsync(dto);
		return Ok();
	}

	/// <summary>
	/// 历史模式-查询趋势曲线数据
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpPost("history")]
	public async Task History(QueryHistoryRequest request)
	{
		Utf8JsonWriter writer = new Utf8JsonWriter(Response.BodyWriter, new JsonWriterOptions
		{
			SkipValidation = true
		});
		Response.RegisterForDispose(writer);
		Response.Headers.ContentType = "application/json";
		(await _curveDataService.QueryHistoryAsync(request)).ToWriter(writer);
		await writer.FlushAsync();
		await Response.BodyWriter.FlushAsync();
		await Response.CompleteAsync();
	}

	/// <summary>
	/// 实时模式-查询趋势曲线数据
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpPost("live")]
	public async Task RealTime(QueryRealTimeRequest request)
	{
		Utf8JsonWriter writer = new Utf8JsonWriter(Response.BodyWriter, new JsonWriterOptions
		{
			SkipValidation = true
		});
		Response.RegisterForDispose(writer);
		Response.Headers.ContentType = "application/json";
		(await _curveDataService.QueryRealTimeAsync(request)).ToWriter(writer);
		await writer.FlushAsync();
		await Response.BodyWriter.FlushAsync();
		await Response.CompleteAsync();
	}

	/// <summary>
	/// 获取曲线组对应的业务标签的数据列表
	/// </summary>
	/// <param name="curveGroupId">曲线组Id</param>
	/// <param name="fieldName">业务标签名</param>
	/// <param name="limit">最大数据量</param>
	/// <returns></returns>
	[HttpGet("columndatas")]
	[ProducesResponseType(typeof(QueryColumnResult), 200)]
	public async Task<IActionResult> GetColumnData(int curveGroupId, string fieldName, int limit)
	{
		return Ok(await _curveDataService.QueryColumnAsync(curveGroupId, fieldName, limit));
	}
}
