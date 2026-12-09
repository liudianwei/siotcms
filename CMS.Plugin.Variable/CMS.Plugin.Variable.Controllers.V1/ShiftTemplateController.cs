using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Base.Core;
using CMS.Unit.Base.Core.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Variable.Controllers.V1;

/// <summary>
/// 班次模板控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/base/shift-template")]
[ApiVersion("1.0")]
[Authorize]
public class ShiftTemplateController : ControllerBase
{
	private readonly IShiftTemplateService _shiftTemplateService;

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="shiftTemplateService"></param>
	public ShiftTemplateController(IShiftTemplateService shiftTemplateService)
	{
		_shiftTemplateService = shiftTemplateService;
	}

	/// <summary>
	/// 获取班次设置
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<ShiftTemplateConfig>), 200)]
	public async Task<IActionResult> List()
	{
		return Ok(await _shiftTemplateService.GetListAsync());
	}

	/// <summary>
	/// 新建班次模板
	/// </summary>
	/// <param name="input">班次模板配置</param>
	/// <returns></returns>
	[HttpPost]
	[ProducesResponseType(typeof(ShiftTemplateConfig), 200)]
	public async Task<IActionResult> Create([FromBody] ShiftTemplateConfig input)
	{
		return Ok(await _shiftTemplateService.CreateAsync(input));
	}

	/// <summary>
	/// 修改班次模板
	/// </summary>
	/// <param name="id">班次模板ID</param>
	/// <param name="input">班次模板配置</param>
	/// <returns></returns>
	[HttpPut("{id}")]
	[ProducesResponseType(typeof(ShiftTemplateConfig), 200)]
	public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] ShiftTemplateConfig input)
	{
		input.Id = id;
		return Ok(await _shiftTemplateService.UpdateAsync(input));
	}

	/// <summary>
	/// 删除班次模板
	/// </summary>
	/// <param name="id">班次模板ID</param>
	/// <returns></returns>
	[HttpDelete("{id}")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> Delete([FromRoute] Guid id)
	{
		await _shiftTemplateService.DeleteAsync(id);
		return Ok();
	}

	/// <summary>
	/// 应用班次模板
	/// </summary>
	/// <param name="id">模板ID</param>
	/// <returns></returns>
	[HttpPut("{id}/apply")]
	[ProducesResponseType(typeof(ShiftConfig), 200)]
	public async Task<IActionResult> Apply([FromRoute] Guid id)
	{
		return Ok(await _shiftTemplateService.ApplyAsync(id));
	}
}
