using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Variable.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]/[action]")]
[ApiVersion("1.0")]
public class VariableReferenceController : ControllerBase
{
	private readonly IVariableReferenceService _variableReferenceService;

	public VariableReferenceController(IVariableReferenceService variableReferenceService)
	{
		_variableReferenceService = variableReferenceService ?? throw new ArgumentNullException("variableReferenceService");
	}

	[HttpGet]
	public async Task<IActionResult> ModuleNameList()
	{
		List<string> moduleNameList = _variableReferenceService.GetModuleNameList();
		return Ok(moduleNameList);
	}

	[HttpGet]
	public async Task<IActionResult> TypeList()
	{
		List<VariableReferenceTypeItem> referenceTypeList = _variableReferenceService.GetReferenceTypeList();
		return Ok(referenceTypeList);
	}

	[HttpGet("{variablenName}")]
	public async Task<IActionResult> FindVariableReference([FromRoute] string variablenName, [FromQuery] string? moduleName, [FromQuery] string? type, [FromQuery] string? keyword)
	{
		List<VariableReferenceRecord> list = await _variableReferenceService.FindVariableReference(variablenName);
		if (!string.IsNullOrEmpty(moduleName))
		{
			list = list.Where((VariableReferenceRecord p) => p.ModuleName == moduleName).ToList();
		}
		if (!string.IsNullOrEmpty(type))
		{
			list = list.Where((VariableReferenceRecord p) => p.Type == type).ToList();
		}
		if (!string.IsNullOrEmpty(keyword))
		{
			list = list.Where((VariableReferenceRecord p) => p.GroupName.Contains(keyword) || p.LocationDescription.Contains(keyword)).ToList();
		}
		return Ok(list);
	}

	[HttpPost]
	public async Task<IActionResult> RedirectVariableReference([FromBody] Dictionary<string, string> ramanes)
	{
		await _variableReferenceService.RedirectVariableReferenceBatch(ramanes);
		return Ok();
	}
}
