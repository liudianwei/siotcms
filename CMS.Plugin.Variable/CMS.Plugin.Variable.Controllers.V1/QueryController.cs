using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Framework.Repository;
using CMS.Framework.Variable;
using CMS.Plugin.Variable.Models.Tag;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Variable.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/variable/[controller]")]
[ApiVersion("1.0")]
public class QueryController : ControllerBase
{
	private readonly IVarTagRepository _tagRepository;

	private readonly ILanguageRoot _languageRoot;

	public QueryController(IVarTagRepository tagRepository, ILanguageRoot languageRoot)
	{
		_tagRepository = tagRepository;
		_languageRoot = languageRoot;
	}

	/// <summary>
	/// 查询变量点
	/// </summary>
	/// <param name="tunnelId">指定设备Id，可选</param>
	/// <param name="groupId">指定组Id，可选</param>
	/// <param name="type">指定变量类型，可选</param>
	/// <param name="keyword">关键字</param>
	/// <param name="keywordOnlySearchName">关键字只查找名称</param>
	/// <returns></returns>
	[HttpGet]
	[ProducesResponseType(typeof(VarTagQueryDto), 200)]
	public async Task<IActionResult> Query([FromQuery] int? tunnelId, [FromQuery] int? groupId, [FromQuery] VariableDataType? type, [FromQuery] string? keyword, [FromQuery] bool? keywordOnlySearchName)
	{
		IQueryable<VarTag> source = _tagRepository.AsQueryable();
		if (tunnelId.HasValue)
		{
			source = source.Where((VarTag x) => (int?)x.TunnelId == tunnelId);
		}
		if (groupId.HasValue)
		{
			source = source.Where((VarTag x) => x.GroupId == groupId);
		}
		if (type.HasValue)
		{
			source = source.Where((VarTag x) => (uint?)x.DataType == (uint?)type);
		}
		if (!string.IsNullOrEmpty(keyword))
		{
			bool searchDesc = !keywordOnlySearchName.HasValue || !keywordOnlySearchName.Value;
			source = from p in source
				where p.Name.Contains(keyword) || (searchDesc && p.Description != null && p.Description.Contains(keyword))
				orderby (p.Name == keyword) ? 1 : 0 descending
				select p;
		}
		List<VarTag> list = source.ToList();
		UpdateTagsDesc(list);
		return Ok(new VarTagQueryDto
		{
			Result = list.Select((VarTag x) => x.ToQueryInfo()).ToArray()
		});
	}

	/// <summary>
	/// 查询变量点
	/// </summary>
	/// <param name="name">变量名</param>
	/// <returns></returns>
	[HttpGet("by-name")]
	[ProducesResponseType(typeof(VarTagQueryDto), 200)]
	public async Task<IActionResult> QueryTagsByNames([FromQuery] string[] name)
	{
		IEnumerable<VarTag> enumerable = await _tagRepository.SearchAsync((VarTag x) => Enumerable.Contains(name, x.Name));
		UpdateTagsDesc(enumerable);
		return Ok(new VarTagQueryDto
		{
			Result = enumerable.Select((VarTag x) => x.ToQueryInfo()).ToArray()
		});
	}

	/// <summary>
	/// 查询变量点
	/// </summary>
	/// <param name="names">变量名</param>
	/// <returns></returns>
	[HttpPost("by-name")]
	[ProducesResponseType(typeof(VarTagQueryDto), 200)]
	public async Task<IActionResult> QueryTagsByNamesPost([FromBody] string[] names)
	{
		IEnumerable<VarTag> enumerable = await _tagRepository.SearchAsync((VarTag x) => Enumerable.Contains(names, x.Name));
		UpdateTagsDesc(enumerable);
		return Ok(new VarTagQueryDto
		{
			Result = enumerable.Select((VarTag x) => x.ToQueryInfo()).ToArray()
		});
	}

	/// <summary>
	/// 查询变量点
	/// </summary>
	/// <param name="id">变量ID</param>
	/// <returns></returns>
	[HttpGet("by-id")]
	[ProducesResponseType(typeof(VarTagQueryDto), 200)]
	public async Task<IActionResult> QueryTagsByIds([FromQuery] int[] id)
	{
		IEnumerable<VarTag> enumerable = await _tagRepository.SearchAsync((VarTag x) => Enumerable.Contains(id, x.Id));
		UpdateTagsDesc(enumerable);
		return Ok(new VarTagQueryDto
		{
			Result = enumerable.Select((VarTag x) => x.ToQueryInfo()).ToArray()
		});
	}

	/// <summary>
	/// 查询变量点
	/// </summary>
	/// <param name="ids">变量ID</param>
	/// <returns></returns>
	[HttpPost("by-id")]
	[ProducesResponseType(typeof(VarTagQueryDto), 200)]
	public async Task<IActionResult> QueryTagsByIdsPost([FromBody] int[] ids)
	{
		IEnumerable<VarTag> enumerable = await _tagRepository.SearchAsync((VarTag x) => Enumerable.Contains(ids, x.Id));
		UpdateTagsDesc(enumerable);
		return Ok(new VarTagQueryDto
		{
			Result = enumerable.Select((VarTag x) => x.ToQueryInfo()).ToArray()
		});
	}

	private void UpdateTagsDesc(IEnumerable<VarTag> tags)
	{
		foreach (VarTag item in tags.Where((VarTag x) => x.Type == VariableType.System))
		{
			string text = "State_";
			if (item.Name.StartsWith(text))
			{
				string text2 = item.Name.Substring(text.Length);
				item.Description = _languageRoot[VariableConsts.GetTunnelStateSystemVariableDescriptionLanguageKey(), new object[1] { text2 }];
			}
			else
			{
				item.Description = _languageRoot[item.Description, Array.Empty<object>()];
			}
		}
	}
}
