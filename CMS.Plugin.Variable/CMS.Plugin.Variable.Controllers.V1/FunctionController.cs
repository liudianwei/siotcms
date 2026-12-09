using System.Linq;
using CMS.Framework.Expression;
using CMS.Framework.Expression.Abstractions;
using CMS.Unit.Variable.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Variable.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/variable/tunnel/expression/[controller]")]
[ApiVersion("1.0")]
public class FunctionController : ControllerBase
{
	private readonly IVariableConfigService _configService;

	private readonly IVariableQueryService _queryService;

	public FunctionController(IVariableConfigService configService, IVariableQueryService queryService)
	{
		_configService = configService;
		_queryService = queryService;
	}

	/// <summary>
	/// 获取表达式函数
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	[ProducesDefaultResponseType(typeof(FunctionDescription[]))]
	public IActionResult GetFunctions([FromServices] IExpressionInterpreter interpreter)
	{
		return Ok(interpreter.Functions.Where((FunctionDescription x) => !x.Hidden));
	}
}
