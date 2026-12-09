using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Base.Core;
using CMS.Unit.Base.Core.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Variable.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/base/shift")]
[ApiVersion("1.0")]
[Authorize]
public class ShiftsController : ControllerBase
{
	private readonly IShiftService _shiftService;

	private readonly IThisShiftResolver _thisShiftResolver;

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="shiftService">班次服务</param>
	/// <param name="thisShiftResolver">当前班次解析器</param>
	public ShiftsController(IShiftService shiftService, IThisShiftResolver thisShiftResolver)
	{
		_thisShiftResolver = thisShiftResolver;
		_shiftService = shiftService;
	}

	/// <summary>
	/// 获取班次设置
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	[ProducesResponseType(typeof(ShiftConfig), 200)]
	public async Task<IActionResult> GetShift()
	{
		return Ok(await _shiftService.GetShiftConfigAsync());
	}

	/// <summary>
	/// 保存班次设置
	/// </summary>
	/// <returns></returns>
	[HttpPut]
	[ProducesResponseType(200)]
	public async Task<IActionResult> SetShift([FromBody] ShiftConfig shiftConfig)
	{
		return Ok(await _shiftService.UpdateShiftConfigAsync(shiftConfig));
	}

	/// <summary>
	/// 获得当前班次的开始时间和结束时间
	/// </summary>
	/// <returns></returns>
	[HttpGet("this-shift")]
	[ProducesResponseType(typeof(IEnumerable<ShiftTimeDto>), 200)]
	public async Task<IActionResult> GetShiftTime()
	{
		ShiftTimeDto shiftTime = new ShiftTimeDto();
		TimeSpans timeSpans = await _thisShiftResolver.GetThisShiftAsync();
		if (timeSpans == null)
		{
			return Ok(shiftTime);
		}
		shiftTime.StartTime = timeSpans.StartTime.ToString("yyyy-MM-dd HH:mm:ss");
		shiftTime.EndTime = timeSpans.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
		return Ok(shiftTime);
	}

	/// <summary>
	/// 获得当前班次日的开始时间和结束时间
	/// </summary>
	/// <returns></returns>
	[HttpGet("this-shift-date-range")]
	[HttpGet("this-shift-date")]
	[ProducesResponseType(typeof(IEnumerable<ShiftTimeDto>), 200)]
	public async Task<IActionResult> GetShiftDatePeriod()
	{
		ShiftTimeDto shiftTime = new ShiftTimeDto();
		TimeSpans timeSpans = await _thisShiftResolver.GetThisShiftDateAsync();
		if (timeSpans == null)
		{
			return Ok(shiftTime);
		}
		shiftTime.StartTime = timeSpans.StartTime.ToString("yyyy-MM-dd HH:mm:ss");
		shiftTime.EndTime = timeSpans.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
		return Ok(shiftTime);
	}

	/// <summary>
	/// 获得当前班次日的00:00:00到23:59:59
	/// </summary>
	/// <returns></returns>
	[HttpGet("this-shift-date-part")]
	[ProducesResponseType(typeof(IEnumerable<ShiftTimeDto>), 200)]
	public async Task<IActionResult> GetShiftDate()
	{
		ShiftTimeDto shiftTime = new ShiftTimeDto();
		TimeSpans timeSpans = await _thisShiftResolver.GetThisShiftDateAsync();
		if (timeSpans == null)
		{
			return Ok(shiftTime);
		}
		string text = timeSpans.StartTime.ToString("yyyy-MM-dd");
		shiftTime.StartTime = text + " 00:00:00";
		shiftTime.EndTime = text + " 23:59:59";
		return Ok(shiftTime);
	}
}
