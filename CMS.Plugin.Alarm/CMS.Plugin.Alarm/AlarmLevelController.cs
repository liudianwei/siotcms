using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.DTO;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Alarm;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]/[action]")]
public class AlarmLevelController : ControllerBase
{
	private readonly IAlarmLevelService _service;

	public AlarmLevelController(IAlarmLevelService service)
	{
		_service = service ?? throw new ArgumentNullException("service");
	}

	/// <summary>
	/// 查询报警等级
	/// </summary>
	/// <param name="keyword">查询关键字（可选）</param>
	/// <returns></returns>
	[HttpGet]
	[ProducesResponseType(typeof(List<AlarmLevelDTO>), 200)]
	public async Task<IActionResult> Query([FromQuery] string? keyword)
	{
		return Ok(await _service.GetListAsync(keyword));
	}

	/// <summary>
	/// 新增报警等级
	/// </summary>
	/// <param name="dto"></param>
	/// <returns></returns>
	[HttpPost]
	[ProducesResponseType(typeof(List<AlarmLevelDTO>), 200)]
	public async Task<IActionResult> Add(List<AlarmLevelDTO> dtos)
	{
		return Ok(await _service.AddAsync(dtos));
	}

	/// <summary>
	/// 更新报警等级
	/// </summary>
	/// <param name="dto"></param>
	/// <returns></returns>
	[HttpPut]
	[ProducesResponseType(typeof(List<AlarmLevelDTO>), 200)]
	public async Task<IActionResult> Update(List<AlarmLevelDTO> dtos)
	{
		return Ok(await _service.UpdateAsync(dtos));
	}

	/// <summary>
	/// 删除报警等级
	/// </summary>
	/// <param name="id">报警等级ID</param>
	/// <returns></returns>
	[HttpDelete]
	[ProducesResponseType(typeof(string), 200)]
	public async Task<IActionResult> Delete(List<Guid> ids)
	{
		await _service.DeleteAsync(ids);
		return Ok("Delete Success");
	}
}
