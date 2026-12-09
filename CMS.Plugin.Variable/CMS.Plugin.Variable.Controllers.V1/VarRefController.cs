using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Plugin.Variable.Models;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Variable.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/variable/reference")]
[ApiVersion("1.0")]
public class VarRefController : ControllerBase
{
	private readonly IVariableReferenceService _variableReferenceService;

	public VarRefController(IVariableReferenceService variableReferenceService)
	{
		_variableReferenceService = variableReferenceService ?? throw new ArgumentNullException("variableReferenceService");
	}

	[HttpGet("modules")]
	public async Task<IActionResult> ModuleNameList()
	{
		List<string> moduleNameList = _variableReferenceService.GetModuleNameList();
		return Ok(moduleNameList);
	}

	[HttpGet("types")]
	public async Task<IActionResult> TypeList()
	{
		List<VariableReferenceTypeItem> referenceTypeList = _variableReferenceService.GetReferenceTypeList();
		return Ok(referenceTypeList);
	}

	[HttpPost("find")]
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

	[HttpPost("redirect")]
	public async Task<IActionResult> RedirectVariableReference([FromBody] Dictionary<string, string> ramanes)
	{
		await _variableReferenceService.RedirectVariableReferenceBatch(ramanes);
		return Ok();
	}

	[HttpPost("check")]
	public async Task<IActionResult> VariableReferenceCheck([FromBody] List<string> variables, [FromServices] IVariableQueryService queryService)
	{
		List<VarTag> tags = await queryService.FindTagByNamesAsync(variables);
		if (tags == null)
		{
			return BadRequest();
		}
		tags = tags.Where((VarTag x) => x.Type == VariableType.IO).ToList();
		List<VariableReferenceRecord> source = (await _variableReferenceService.FindVariableReferenceBatch(tags.Select((VarTag x) => x.Name).ToList())).Where((VariableReferenceRecord p) => p.ModuleName != "页面模块" || p.GroupName == "全局事件").ToList();
		List<VariableReferenceCheckResult> results = new List<VariableReferenceCheckResult>();
		foreach (IGrouping<string, VariableReferenceRecord> varRef in from x in source
			group x by x.Key)
		{
			VarTag varTag = tags.FirstOrDefault((VarTag x) => x.Name == varRef.Key);
			if (varTag != null && varTag.Config.HasValue)
			{
				IOVariableConfig iOVariableConfig = varTag.Config.Value.Deserialize<IOVariableConfig>(VariableConsts.VariableConfigSerializerOptions);
				if (iOVariableConfig != null)
				{
					results.Add(new VariableReferenceCheckResult
					{
						Name = varTag.Name,
						Records = varRef.ToArray(),
						Suggestions = new VariableReferenceCheckSuggestions
						{
							CollectMode = new VariableReferenceCheckSuggestionItem<CollectMode?>
							{
								Current = iOVariableConfig.CollectMode,
								Suggested = ((iOVariableConfig.CollectMode == CollectMode.Proactive) ? ((CollectMode?)null) : new CollectMode?(CollectMode.Proactive))
							}
						}
					});
				}
			}
		}
		List<string> resultNames = results.Select((VariableReferenceCheckResult x) => x.Name).ToList();
		return Ok(from x in variables
			where resultNames.Contains(x)
			select results.First((VariableReferenceCheckResult y) => x == y.Name));
	}
}
