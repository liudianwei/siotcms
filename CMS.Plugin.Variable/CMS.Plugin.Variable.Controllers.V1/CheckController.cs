using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Plugin.Variable.Models;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Variable.Controllers.V1;

/// <summary>
/// 变量检查
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/variable/[controller]")]
[ApiVersion("1.0")]
public class CheckController : ControllerBase
{
	private readonly IVariableQueryService _queryService;

	public CheckController(IVariableQueryService queryService)
	{
		_queryService = queryService;
	}

	/// <summary>
	/// 校验变量值
	/// </summary>
	/// <returns></returns>
	[HttpPost]
	[ProducesResponseType(typeof(CheckResult[]), 200)]
	public async Task<IActionResult> Check([FromBody] VariableCheckDTO[] checkDTOs)
	{
		List<CheckResult> results = new List<CheckResult>();
		VarTag[] source = await _queryService.FindTagListAsync();
		foreach (VariableCheckDTO item in checkDTOs)
		{
			VarTag varTag = source.Where((VarTag p) => p.Name == item.Name).FirstOrDefault();
			if (varTag != null)
			{
				VariableDataType dataType = varTag.DataType;
				VarValueCheckResult checkResult = VarValueConverter.Check(item.Value, varTag.DataType, null);
				if (checkResult.Succeed)
				{
					results.Add(CheckResult.Success());
				}
				else
				{
					results.Add(CheckResult.Fail(GetResultErrorMsg(checkResult, dataType)));
				}
			}
			else
			{
				results.Add(CheckResult.Fail("变量不存在"));
			}
		}
		return Ok(results);
	}

	/// <summary>
	/// 校验变量值
	/// </summary>
	/// <returns></returns>
	[HttpPost("test")]
	[ProducesResponseType(typeof(CheckResult[]), 200)]
	public IActionResult TestCheck([FromBody] TestCheckDTO checkDTO)
	{
		VariableDataType type = checkDTO.Type;
		double? zoom = checkDTO.Zoom;
		VarValueCheckResult checkResult = VarValueConverter.Check(checkDTO.Value, type, zoom);
		if (checkResult.Succeed)
		{
			return Ok(CheckResult.Success());
		}
		return Ok(CheckResult.Fail(GetResultErrorMsg(checkResult, type)));
	}

	private string GetResultErrorMsg(VarValueCheckResult checkResult, VariableDataType dataType)
	{
		if (checkResult.Min != null && checkResult.Max != null)
		{
			return $"请输入正确的值, 应在{checkResult.Min} - {checkResult.Max}";
		}
		switch (dataType)
		{
		case VariableDataType.Date:
			return "请输入正确的日期值，如2000-01-01或2000.01.01";
		case VariableDataType.Time:
			return "请输入正确的时间值，如12:00:00";
		case VariableDataType.DateTime:
		case VariableDataType.DateAndTime:
			return "请输入正确的日期时间值，如2000-01-01 12:00:00或2000.01.01 12:00:00";
		default:
			return "输入值有误";
		}
	}
}
