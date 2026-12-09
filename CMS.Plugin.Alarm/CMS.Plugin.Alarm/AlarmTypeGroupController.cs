using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.DTO;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Alarm;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]/[action]")]
public class AlarmTypeGroupController : ControllerBase
{
	private readonly IAlarmTypeGroupService _service;

	public AlarmTypeGroupController(IAlarmTypeGroupService service)
	{
		_service = service ?? throw new ArgumentNullException("service");
	}

	/// <summary>
	/// 查询报警类别组
	/// </summary>
	/// <param name="keyword">查询关键字（可选）</param>
	/// <returns></returns>
	[HttpGet]
	[ProducesResponseType(typeof(List<AlarmTypeGroupDTO>), 200)]
	public async Task<IActionResult> Query([FromQuery] string? keyword)
	{
		return Ok(await _service.GetListAsync(keyword));
	}

	/// <summary>
	/// 新增报警类别组
	/// </summary>
	/// <param name="dto"></param>
	/// <returns></returns>
	[HttpPost]
	[ProducesResponseType(typeof(List<AlarmTypeGroupDTO>), 200)]
	public async Task<IActionResult> Add(List<AlarmTypeGroupDTO> dtos)
	{
		return Ok(await _service.AddAsync(dtos));
	}

	/// <summary>
	/// 更新报警类别组
	/// </summary>
	/// <param name="dto"></param>
	/// <returns></returns>
	[HttpPut]
	[ProducesResponseType(typeof(List<AlarmTypeGroupDTO>), 200)]
	public async Task<IActionResult> Update(List<AlarmTypeGroupDTO> dtos)
	{
		return Ok(await _service.UpdateAsync(dtos));
	}

	/// <summary>
	/// 删除报警类别组
	/// </summary>
	/// <param name="id">报警组ID</param>
	/// <returns></returns>
	[HttpDelete]
	[ProducesResponseType(typeof(string), 200)]
	public async Task<IActionResult> Delete(List<Guid> ids)
	{
		await _service.DeleteAsync(ids);
		return Ok("Delete Success");
	}

	/// <summary>
	/// 拖拽移动报警类别组
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpPut]
	[ProducesResponseType(typeof(List<AlarmTypeGroupDTO>), 200)]
	public async Task<IActionResult> DragAndMove(DragAndMoveRequest<AlarmTypeGroupDTO> request)
	{
		return Ok(await _service.DragAndMoveAsync(request.DragItem.Id, request.DestinationHigherSort));
	}
}
