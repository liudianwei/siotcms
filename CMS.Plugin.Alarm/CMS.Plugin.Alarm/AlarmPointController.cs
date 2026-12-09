using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Alarm;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]/[action]")]
public class AlarmPointController : ControllerBase
{
	private readonly IAlarmPointService _service;

	public AlarmPointController(IAlarmPointService service)
	{
		_service = service ?? throw new ArgumentNullException("service");
	}

	/// <summary>
	/// 查询报警点
	/// </summary>
	/// <param name="alarmGroupID">报警组ID（可选）</param>
	/// <param name="alarmLevelID">报警等级ID（可选）</param>
	/// <param name="alarmTypeID">报警类别ID（可选）</param>
	/// <param name="keyword">查询关键字（可选）</param>
	/// <returns></returns>
	[HttpGet]
	[ProducesResponseType(typeof(List<AlarmPointDTO>), 200)]
	public async Task<IActionResult> Query([FromQuery] Guid? alarmGroupID, [FromQuery] Guid? alarmLevelID, [FromQuery] Guid? alarmTypeID, [FromQuery] string? keyword)
	{
		return Ok(await _service.GetListAsync(alarmGroupID, alarmLevelID, alarmTypeID, keyword));
	}

	/// <summary>
	/// 新增报警点
	/// </summary>
	/// <param name="dtos"></param>
	/// <returns></returns>
	[HttpPost]
	[ProducesResponseType(typeof(List<AlarmPointDTO>), 200)]
	public async Task<IActionResult> Add(List<AlarmPointDTO> dtos)
	{
		return Ok(await _service.AddAsync(dtos));
	}

	/// <summary>
	/// 修改报警点
	/// </summary>
	/// <param name="dtos"></param>
	/// <returns></returns>
	[HttpPut]
	[ProducesResponseType(typeof(List<AlarmPointDTO>), 200)]
	public async Task<IActionResult> Update(List<AlarmPointDTO> dtos)
	{
		return Ok(await _service.UpdateAsync(dtos));
	}

	/// <summary>
	/// 删除报警点
	/// </summary>
	/// <param name="ids">报警点ID</param>
	/// <returns></returns>
	[HttpDelete]
	[ProducesResponseType(typeof(string), 200)]
	public async Task<IActionResult> Delete(List<Guid> ids)
	{
		await _service.DeleteAsync(ids);
		return Ok("Delete Success");
	}

	/// <summary>
	/// 导入报警点
	/// </summary>
	/// <param name="files"></param>
	/// <param name="alarmGroupID">报警组ID</param>
	/// <returns></returns>
	[HttpPost]
	[ProducesResponseType(typeof(IEnumerable<Guid>), 200)]
	public async Task<IActionResult> Import([FromForm] Guid alarmGroupID, [FromForm] List<IFormFile> files)
	{
		Tuple<IEnumerable<Guid>, string> tuple = await _service.ImportAsync(files, alarmGroupID);
		if (string.IsNullOrEmpty(tuple.Item2))
		{
			return Ok(tuple.Item1);
		}
		return BadRequest(tuple.Item2);
	}

	/// <summary>
	/// 导出报警点
	/// </summary>
	/// <param name="alarmGroupID">报警组ID（可选）</param>
	/// <param name="alarmLevelID">报警等级ID（可选）</param>
	/// <param name="alarmTypeID">报警类别ID（可选）</param>
	/// <param name="keyword">查询关键字（可选）</param>
	/// <returns></returns>
	[HttpPost]
	[ProducesResponseType(typeof(FileStream), 200)]
	public async Task<IActionResult> Export([FromQuery] Guid alarmGroupID, [FromQuery] Guid? alarmLevelID, [FromQuery] Guid? alarmTypeID, [FromQuery] string? keyword)
	{
		Stream stream = await _service.ExportAsync(alarmGroupID, alarmLevelID, alarmTypeID, keyword);
		HttpContext.Response.RegisterForDisposeAsync(stream);
		return File(stream, "application/octet-stream", "AlarmPoint.xlsx");
	}

	[HttpPost]
	[ProducesResponseType(typeof(IEnumerable<AlarmPointDTO>), 200)]
	public async Task<IActionResult> CheckLinkRealtimeRecord(List<Guid> ids)
	{
		if (ids.Count == 0)
		{
			return Ok(Array.Empty<AlarmPointDTO>());
		}
		return Ok(await _service.CheckLinkRealtimeRecordAsync(ids));
	}
}
