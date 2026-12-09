using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Variable.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/variable/reftype")]
[ApiVersion("1.0")]
public class VarRefTypeController : ControllerBase
{
	private readonly IVariableQueryService _variableQueryService;

	private readonly IVariableConfigService _variableConfigService;

	public VarRefTypeController(IVariableQueryService variableQueryService, IVariableConfigService variableConfigService)
	{
		_variableQueryService = variableQueryService;
		_variableConfigService = variableConfigService;
	}

	/// <summary>
	/// 获取变量类型树
	/// </summary>
	/// <returns></returns>
	[HttpGet("tree")]
	public async Task<IActionResult> GetTree([FromQuery] bool full = false)
	{
		return Ok(await _variableQueryService.GetVarRefTypeTreeAsync(full));
	}

	/// <summary>
	/// 添加变量类型
	/// </summary>
	/// <param name="type"></param>
	/// <param name="copyFrom"></param>
	/// <returns></returns>
	[HttpPost]
	public async Task<IActionResult> AddType([FromBody] VarRefTypeDto type, [FromQuery] int? copyFrom = null)
	{
		VarRefType varRefType = await _variableConfigService.AddVarRefTypeAsync(new VarRefType
		{
			Name = type.Name,
			Type = type.Type,
			ParentId = type.ParentId
		}, copyFrom);
		return Ok(new VarRefTypeRspDto
		{
			Id = varRefType.Id,
			Name = varRefType.Name,
			ParentId = varRefType.ParentId,
			Type = varRefType.Type,
			Sort = varRefType.Sort
		});
	}

	/// <summary>
	/// 更新变量类型
	/// </summary>
	/// <param name="id"></param>
	/// <param name="type"></param>
	/// <returns></returns>
	[HttpPut("{id}")]
	public async Task<IActionResult> UpdateType([FromRoute] int id, [FromBody] VarRefTypeDto type)
	{
		VarRefType varRefType = await _variableConfigService.UpdateVarRefTypeAsync(new VarRefType
		{
			Id = id,
			Name = type.Name,
			ParentId = type.ParentId
		});
		return Ok(new VarRefTypeRspDto
		{
			Id = varRefType.Id,
			Name = varRefType.Name,
			ParentId = varRefType.ParentId,
			Type = varRefType.Type,
			Sort = varRefType.Sort
		});
	}

	/// <summary>
	/// 删除变量类型
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteType([FromRoute] int id)
	{
		await _variableConfigService.DeleteVarRefTypeAsync(id);
		return Ok();
	}

	/// <summary>
	/// 获取变量类型内容
	/// </summary>
	/// <returns></returns>
	[HttpGet("{id}/content")]
	public async Task<IActionResult> GetContent([FromRoute] int id)
	{
		return Ok(await _variableQueryService.GetVarRefTypeContentAsync(id));
	}

	/// <summary>
	/// 更新变量类型内容
	/// </summary>
	/// <returns></returns>
	[HttpPut("{id}/content")]
	public async Task<IActionResult> SaveContent([FromRoute] int id, [FromBody] VariableRefTypeContent content)
	{
		await _variableConfigService.SaveVarRefTypeContentAsync(id, content);
		return Ok();
	}
}
