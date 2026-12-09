using System.Threading.Tasks;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models;
using CMS.Unit.Variable.Models.Filter;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Variable.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/variable/tunnel/tree")]
[ApiVersion("1.0")]
public class VarTreeController : ControllerBase
{
	private readonly IVariableConfigService _configService;

	private readonly IVariableQueryService _queryService;

	public VarTreeController(IVariableConfigService configService, IVariableQueryService queryService)
	{
		_configService = configService;
		_queryService = queryService;
	}

	/// <summary>
	/// 获取变量管理树
	/// </summary>
	/// <returns></returns>
	[HttpPost]
	public async Task<IActionResult> GetTree([FromBody] VarFilterTreeQuery query)
	{
		return Ok(await _queryService.GetTunnelTreeAsync(query));
	}

	/// <summary>
	/// 更新变量树排序
	/// </summary>
	/// <returns></returns>
	[HttpPost("sort")]
	public async Task<IActionResult> UpdateSort(VarTunnelSortItem[] sortItems)
	{
		await _configService.UpdateTreeSort(sortItems);
		return Ok();
	}
}
