using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Abstractions.Services;
using CMS.Unit.Alarm.DTO;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Alarm;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public class AlarmRecordConfigController : ControllerBase
{
	public class UpdateRequest
	{
		public Guid AlarmPointID { get; set; }

		public bool IsCheck { get; set; }
	}

	private IAlarmRecordConfigService _alarmRecordConfigService;

	private readonly IAlarmDataOperator _alarmDataOperator;

	private IAlarmProcessValueConfigService _processValueConfigService;

	public AlarmRecordConfigController(IAlarmRecordConfigService alarmRecordConfigService, IAlarmDataOperator alarmDataOperator, IAlarmProcessValueConfigService processValueConfigService)
	{
		_alarmRecordConfigService = alarmRecordConfigService ?? throw new ArgumentNullException("alarmRecordConfigService");
		_alarmDataOperator = alarmDataOperator ?? throw new ArgumentNullException("alarmDataOperator");
		_processValueConfigService = processValueConfigService;
	}

	/// <summary>
	/// 查询报警记录配置
	/// </summary>
	/// <param name="alarmLevelID">报警级别ID（可选）</param>
	/// <param name="alarmTypeID">报警类别ID（可选）</param>
	/// <param name="keyword">查询关键字（可选）</param>
	/// <returns></returns>
	[HttpGet]
	[Route("[action]")]
	[ProducesResponseType(typeof(List<AlarmRecordConfigDTO>), 200)]
	public async Task<IActionResult> Query([FromQuery] Guid? alarmGroupID, [FromQuery] Guid? alarmLevelID, [FromQuery] Guid? alarmTypeID, [FromQuery] string? keyword)
	{
		return Ok(await _alarmRecordConfigService.GetListAsync(alarmGroupID, alarmLevelID, alarmTypeID, keyword));
	}

	/// <summary>
	/// 更新报警记录配置
	/// </summary>
	/// <param name="alarmPointID">报警点ID</param>
	/// <param name="isCheck">是否勾选</param>
	/// <returns></returns>
	[HttpPut]
	[Route("[action]")]
	[ProducesResponseType(typeof(List<AlarmRecordConfigDTO>), 200)]
	public async Task<IActionResult> Update(List<AlarmRecordConfigDTO> dtos)
	{
		List<AlarmRecordConfigDTO> result = await _alarmRecordConfigService.AddOrUpdateAsync(dtos);
		await _alarmDataOperator.ReloadAlarmRecordConfigCacheAsync();
		return Ok(result);
	}

	/// <summary>
	/// 获得报警过程值配置
	/// </summary>
	/// <returns>报警过程值配置列表</returns>
	[HttpGet("process-values")]
	[ProducesResponseType(typeof(IEnumerable<AlarmProcessValueConfigDTO>), 200)]
	public async Task<IActionResult> GetProcessValueConfigs()
	{
		return Ok(await _processValueConfigService.GetAllAsync());
	}

	/// <summary>
	/// 全量保存所有报警过程值配置，包括增删改操作
	/// </summary>
	/// <param name="dtos">报警过程值配置列表</param>
	/// <returns>报警过程值配置列表</returns>
	[HttpPut("process-values")]
	[ProducesResponseType(typeof(IEnumerable<AlarmProcessValueConfigDTO>), 200)]
	public async Task<IActionResult> SaveProcessValueConfigs(IEnumerable<AlarmProcessValueConfigDTO> dtos)
	{
		return Ok(await _processValueConfigService.SaveAllAsync(dtos));
	}

	/// <summary>
	/// 删除报警过程值配置
	/// </summary>
	/// <param name="ids">ID列表</param>
	/// <returns></returns>
	[HttpDelete("process-values")]
	public async Task<IActionResult> DeleteProcessValueConfigs([FromQuery] IEnumerable<Guid> ids)
	{
		await _processValueConfigService.DeleteManyAsync(ids);
		return Ok();
	}
}
