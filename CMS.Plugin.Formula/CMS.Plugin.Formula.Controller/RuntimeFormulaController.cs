using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CMS.Unit.Formula.Abstractions.IServices;
using CMS.Unit.Formula.Models.Dtos.Runtimes;
using CMS.Unit.Formula.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Formula.Controller;

/// <summary>
/// 运行时配方
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class RuntimeFormulaController : ControllerBase
{
	private readonly IRuntimeFormulaService _runtimeFormulaService;

	/// <summary>
	///
	/// </summary>
	public RuntimeFormulaController(IRuntimeFormulaService runtimeFormulaService)
	{
		_runtimeFormulaService = runtimeFormulaService;
	}

	/// <summary>
	///
	/// </summary>
	/// <param name="inDto"></param>
	/// <returns></returns>
	[HttpPost("create")]
	public async Task<IActionResult> Create(RuntimeFormulaCreateDto inDto)
	{
		await _runtimeFormulaService.Create(inDto);
		return Ok();
	}

	/// <summary>
	/// 保存配方成分
	/// </summary>
	/// <param name="inDto"></param>
	/// <returns></returns>
	[HttpPost("ingredient/save")]
	public async Task<IActionResult> Save(RuntimeFormulaIngredientSaveDto inDto)
	{
		await _runtimeFormulaService.Save(inDto);
		return Ok();
	}

	/// <summary>
	/// 更新配方名称
	/// </summary>
	/// <param name="inDto"></param>
	/// <returns></returns>
	[HttpPost("name/update")]
	public async Task<IActionResult> Update(RuntimeFormulaNameDto inDto)
	{
		await _runtimeFormulaService.Update(inDto);
		return Ok();
	}

	/// <summary>
	///  创建副本
	/// </summary>
	/// <param name="id">配方id</param>
	/// <param name="name">配方名称</param>
	/// <returns></returns>
	[HttpPost("{id}/copy")]
	public async Task<IActionResult> Copy(long id, string name)
	{
		await _runtimeFormulaService.Copy(id, name);
		return Ok();
	}

	/// <summary>
	/// 配方应用
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpPost("{id}/apply")]
	public async Task<IActionResult> Apply(long id)
	{
		await _runtimeFormulaService.Apply(id);
		return Ok();
	}

	/// <summary>
	/// 配方动作执行校验
	/// </summary>
	/// <returns></returns>
	[HttpPost("action/execut/switch-varify")]
	[ProducesResponseType(typeof(bool), 200)]
	public async Task<IActionResult> ActionExecutSwitchVarify()
	{
		return Ok(await _runtimeFormulaService.ActionExecutSwitchVarify());
	}

	/// <summary>
	/// 配方动作执行
	/// </summary>
	/// <param name="actionType">动作类型:1-切换到第一个配方,2-切换到上一个配方,3-切换到下一个配方,4-切换到最后一个配方,,5-根据配方集名称切换配方,6-根据配方名称切换配方,
	/// 10-新增配方, 11-保存配方,12-读取配方变量值,13-应用配方，14-创建副本，15-删除</param>
	/// <param name="param">动作:根据配方集名称切换配方、根据配方名称切换配方、新增配方 需要传该参数</param>
	/// <returns></returns>
	[HttpPost("action/execut")]
	[ProducesResponseType(typeof(string), 200)]
	public async Task<IActionResult> ActionExecut(FormulaActionType actionType, string? param = "")
	{
		return Ok(await _runtimeFormulaService.ActionExecut(actionType, param));
	}

	/// <summary>
	/// 导出当前配方集的配方
	/// </summary>
	/// <returns>IActionResult</returns>
	[HttpGet("action/export")]
	public async Task<IActionResult> ExportAsync()
	{
		Stream stream = await _runtimeFormulaService.ExportCurrentSetAsync();
		HttpContext.Response.RegisterForDispose(stream);
		return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"formula.{DateTime.Now:yyyy-MM-dd HH:mm:ss}.xlsx");
	}

	/// <summary>
	/// 导入当前配方集的配方
	/// </summary>
	/// <param name="file">文件</param>
	/// <returns>IActionResult</returns>
	[HttpPost("action/import")]
	public async Task<IActionResult> ImportAsync(IFormFile file)
	{
		using Stream stream = file.OpenReadStream();
		await _runtimeFormulaService.ImportToCurrentSetAsync(stream);
		return Ok();
	}

	/// <summary>
	/// 导出指定配方集的配方
	/// </summary>
	/// <returns>IActionResult</returns>
	[HttpGet("export/{formulaSetId}")]
	public async Task<IActionResult> ExportAsync(string formulaSetId)
	{
		Stream stream = await _runtimeFormulaService.ExportAsync(formulaSetId);
		HttpContext.Response.RegisterForDispose(stream);
		return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"formula.{DateTime.Now:yyyy-MM-dd HH:mm:ss}.xlsx");
	}

	/// <summary>
	/// 导入配方到指定配方集
	/// </summary>
	/// <param name="file">文件</param>
	/// <param name="formulaSetId">配方集ID</param>
	/// <returns>IActionResult</returns>
	[HttpPost("import/{formulaSetId}")]
	public async Task<IActionResult> ImportAsync(IFormFile file, string formulaSetId)
	{
		using Stream stream = file.OpenReadStream();
		await _runtimeFormulaService.ImportAsync(stream, formulaSetId);
		return Ok();
	}

	/// <summary>
	/// 删除
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpDelete("{id}/delete")]
	public async Task<IActionResult> Delete(long id)
	{
		await _runtimeFormulaService.Delete(id);
		return Ok();
	}

	/// <summary>
	/// 根据id获取配方成分
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpGet("{id}/ingredient/get")]
	[ProducesResponseType(typeof(RuntimeFormulaIngredientDto), 200)]
	public async Task<IActionResult> Get(long id)
	{
		return Ok(await _runtimeFormulaService.Get(id));
	}

	/// <summary>
	/// 根据条件获取全部配方名称
	/// </summary>
	/// <param name="formulaSetId">配方集id</param>
	/// <param name="filter">搜索过滤器，支持配方名称</param>
	/// <returns></returns>
	[HttpGet("name/get-all")]
	[ProducesResponseType(typeof(List<RuntimeFormulaNameDto>), 200)]
	public async Task<IActionResult> GetAllFormulaName(string formulaSetId, string? filter)
	{
		return Ok(await _runtimeFormulaService.GetAllFormulaName(formulaSetId, filter));
	}
}
