using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Project.Abstractions;
using CMS.Unit.Alarm.Abstractions.Services;
using CMS.Unit.Alarm.DTO;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Alarm;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public class AlarmConfigController : ControllerBase
{
	private readonly IAlarmConfigService _alarmConfigService;

	private readonly IProjectServiceRunner _runner;

	public AlarmConfigController(IAlarmConfigService alarmConfigService, IProjectServiceRunner runner)
	{
		_alarmConfigService = alarmConfigService;
		_runner = runner;
	}

	/// <summary>
	/// 获得报警配置
	/// </summary>
	/// <returns>报警配置DTO</returns>
	[HttpGet]
	[ProducesResponseType(typeof(List<AlarmConfigDTO>), 200)]
	public async Task<IActionResult> GetConfig()
	{
		return Ok(await _alarmConfigService.GetConfigAsync());
	}

	/// <summary>
	/// 更新报警配置
	/// </summary>
	/// <param name="dto">报警配置DTO</param>
	/// <returns>报警配置DTO</returns>
	[HttpPut]
	public async Task<IActionResult> UpdateConfig(AlarmConfigDTO dto)
	{
		AlarmConfigDTO config = await _alarmConfigService.UpdateConfigAsync(dto);
		await _runner.ReloadServiceAsync("alarm");
		return Ok(config);
	}
}
