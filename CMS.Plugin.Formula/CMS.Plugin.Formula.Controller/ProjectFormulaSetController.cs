using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Formula.Abstractions.IServices;
using CMS.Unit.Formula.Models.Dtos.Projects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Formula.Controller;

/// <summary>
/// 工程配方
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class ProjectFormulaSetController : ControllerBase
{
	private readonly IProjectFormulaSetService _projectFormulaSetService;

	/// <summary>
	///
	/// </summary>
	/// <param name="projectFormulaSetService"></param>
	public ProjectFormulaSetController(IProjectFormulaSetService projectFormulaSetService)
	{
		_projectFormulaSetService = projectFormulaSetService;
	}

	/// <summary>
	/// 添加配方集
	/// </summary>
	/// <param name="inDto"></param>
	[HttpPost("create")]
	public async Task<IActionResult> Create(FormulaSetCreateDto inDto)
	{
		await _projectFormulaSetService.Create(inDto);
		return Ok();
	}

	/// <summary>
	///  创建副本
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpPost("copy")]
	public async Task<IActionResult> Copy(string id)
	{
		await _projectFormulaSetService.Copy(id);
		return Ok();
	}

	/// <summary>
	/// 删除
	/// </summary>
	/// <param name="id"></param>
	[HttpDelete("{id}/delete")]
	public async Task<IActionResult> Delete(string id)
	{
		await _projectFormulaSetService.Delete(id);
		return Ok();
	}

	/// <summary>
	/// 更新配方集
	/// </summary>
	/// <param name="inDto"></param>
	[HttpPost("update")]
	public async Task<IActionResult> Update(FormulaSetUpdateDto inDto)
	{
		await _projectFormulaSetService.Update(inDto);
		await Task.CompletedTask;
		return Ok();
	}

	/// <summary>
	///  配方成分保存
	/// </summary>
	/// <param name="id">配方的id</param>
	/// <param name="inDto"></param>
	/// <returns></returns>
	[HttpPost("{id}/ingredient/save")]
	public async Task<IActionResult> FormulaIngredientSave(string id, [FromBody] List<FormulaIngredientDto> inDto)
	{
		await _projectFormulaSetService.FormulaIngredientSave(id, inDto);
		await Task.CompletedTask;
		return Ok();
	}

	/// <summary>
	/// 配方保存
	/// </summary>
	/// <param name="inDto"></param>
	[HttpPost("formula/save")]
	public async Task<IActionResult> FormulaSave(FormulaSaveDto inDto)
	{
		await _projectFormulaSetService.FormulaSave(inDto);
		return Ok();
	}

	/// <summary>
	/// 创建参数表设置：true-是；false-否
	/// </summary>
	/// <param name="id">配方集id</param>
	/// <param name="isCreateParameterTable">是否创建参数表: true-是；false-否</param>
	/// <returns></returns>
	[HttpPost("create-parameter-table/set")]
	public async Task<IActionResult> CreateParameterTableSet(string id, bool isCreateParameterTable)
	{
		await _projectFormulaSetService.CreateParameterTableSet(id, isCreateParameterTable);
		return Ok();
	}

	/// <summary>
	/// 根据条件获取全部配方集信息
	/// </summary>
	/// <param name="filter">搜索过滤器：支持配方集名称</param>
	/// <returns></returns>
	[HttpGet("get-all")]
	[ProducesResponseType(typeof(List<FormulaSetDto>), 200)]
	public async Task<IActionResult> GetAll(string? filter)
	{
		return Ok(await _projectFormulaSetService.GetAll(filter));
	}

	/// <summary>
	/// 获取全部配方成分
	/// </summary>
	/// <param name="id">配方集id</param>
	[HttpGet("{id}/ingredient/get-all")]
	[ProducesResponseType(typeof(List<FormulaIngredientDto>), 200)]
	public async Task<IActionResult> GetAllFormulaIngredient(string id)
	{
		return Ok(await _projectFormulaSetService.GetAllFormulaIngredient(id));
	}

	/// <summary>
	/// 获取全部配方
	/// </summary>
	/// <param name="id">配方集id</param>
	[HttpGet("{id}/formula/get-all")]
	[ProducesResponseType(typeof(FormulaDto), 200)]
	public async Task<IActionResult> GetAllFormula(string id)
	{
		return Ok(await _projectFormulaSetService.GetAllFormula(id));
	}
}
