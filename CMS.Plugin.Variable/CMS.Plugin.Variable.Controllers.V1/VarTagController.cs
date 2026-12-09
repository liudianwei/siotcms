using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Framework.Expression.Abstractions;
using CMS.Framework.Variable;
using CMS.Framework.Variable.Protocol;
using CMS.Framework.Variable.TunnelConfig;
using CMS.Plugin.Variable.Models;
using CMS.Plugin.Variable.Models.Tag;
using CMS.Project.Abstractions;
using CMS.Unit.HistoricArchive.Abstractions;
using CMS.Unit.HistoricArchive.Models;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.SIOT;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Models.Filter;
using Microsoft.AspNetCore.Mvc;
using SYC.SIOT.Client;
using SYC.SIOT.Client.Model;

namespace CMS.Plugin.Variable.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/variable/tunnel/{tunnelId:int}/tag")]
[ApiVersion("1.0")]
public class VarTagController : ControllerBase
{
	private readonly IVariableConfigService _configService;

	private readonly IVariableQueryService _queryService;

	private readonly VariableConfigEvents _variableConfigEvents;

	private readonly IProjectServiceRunner _runner;

	private readonly ProtocolCache _protocolCache;

	private readonly IExpressionInterpreter _interpreter;

	private readonly IVariableReferenceService _variableReferenceService;

	private readonly IHistoricArchiveService _historicArchiveService;

	private readonly ILanguageRoot _languageRoot;

	public VarTagController(IVariableConfigService configService, IVariableQueryService queryService, IProjectServiceRunner runner, ProtocolCache protocolCache, IVariableReferenceService variableReferenceService, IHistoricArchiveService historicArchiveService, ILanguageRoot languageRoot, IExpressionInterpreter interpreter, VariableConfigEvents variableConfigEvents)
	{
		_variableReferenceService = variableReferenceService;
		_configService = configService;
		_queryService = queryService;
		_runner = runner;
		_protocolCache = protocolCache;
		_historicArchiveService = historicArchiveService;
		_languageRoot = languageRoot;
		_interpreter = interpreter;
		_variableConfigEvents = variableConfigEvents;
	}

	/// <summary>
	/// 查询通道下变量
	/// </summary>
	/// <returns></returns>
	[HttpPost("query")]
	[ProducesDefaultResponseType(typeof(VarTagRspDto[]))]
	public async Task<IActionResult> GetTags([FromRoute] int tunnelId, [FromBody] VarFilterTagQuery query)
	{
		VarTunnel tunnel = await _queryService.FindTunnelAsync(tunnelId);
		if (tunnel == null)
		{
			return NotFound();
		}
		VarGroup varGroup = null;
		if (query.GroupId.HasValue)
		{
			varGroup = await _queryService.FindGroupAsync(query.GroupId.Value);
		}
		VarTag[] tags = await _queryService.GetTunnelTagsAsync(tunnel, varGroup, query);
		Dictionary<long, (Guid, string?, ArchiveSetting?, string?)?> setting = await _historicArchiveService.GetArchiveSettingExpandAsync(((IEnumerable<VarTag>)tags).Select((Func<VarTag, long>)((VarTag o) => o.Id)));
		if (query.IsConfigureHistory.HasValue && query.IsConfigureHistory.Value)
		{
			tags = tags.Where((VarTag x) => setting.TryGetValue(x.Id, out (Guid, string, ArchiveSetting, string)? value) && value.HasValue).ToArray();
		}
		foreach (VarTag item in tags.Where((VarTag x) => x.Type == VariableType.System))
		{
			string text = "State_";
			string description;
			if (!item.Name.StartsWith(text))
			{
				description = _languageRoot[item.Description, Array.Empty<object>()];
			}
			else
			{
				ILanguageRoot languageRoot = _languageRoot;
				string tunnelStateSystemVariableDescriptionLanguageKey = VariableConsts.GetTunnelStateSystemVariableDescriptionLanguageKey();
				object[] array = new object[1];
				string name = item.Name;
				int length = text.Length;
				array[0] = name.Substring(length, name.Length - length);
				description = languageRoot[tunnelStateSystemVariableDescriptionLanguageKey, array];
			}
			item.Description = description;
		}
		return Ok(tags.Select((VarTag p) => (!setting.ContainsKey(p.Id) || !setting[p.Id].HasValue) ? VarTagRspDto.CreateFromEntity(p, Guid.Empty, null, null, null) : VarTagRspDto.CreateFromEntity(p, setting[p.Id].Value.Item1, setting[p.Id].Value.Item2, setting[p.Id].Value.Item3, setting[p.Id].Value.Item4)).ToArray());
	}

	/// <summary>
	/// 分页查询通道下变量
	/// </summary>
	/// <returns></returns>
	[HttpPost("query/paged")]
	[ProducesDefaultResponseType(typeof(VarTagRspDto[]))]
	public async Task<IActionResult> GetTagsPaged([FromRoute] int tunnelId, [FromBody] VarFilterTagPagedQuery query)
	{
		VarTunnel tunnel = await _queryService.FindTunnelAsync(tunnelId);
		if (tunnel == null)
		{
			return NotFound();
		}
		VarGroup varGroup = null;
		if (query.GroupId.HasValue)
		{
			varGroup = await _queryService.FindGroupAsync(query.GroupId.Value);
		}
		query.Page = ((query.Page <= 0) ? 1 : query.Page);
		query.PageSize = ((query.PageSize <= 0) ? 1 : query.PageSize);
		(VarTag[], int) tuple = await _queryService.GetTunnelTagsPagedAsync(tunnel, varGroup, query, query.IsConfigureHistory == true);
		VarTag[] tags = tuple.Item1;
		int total = tuple.Item2;
		Dictionary<long, (Guid, string?, ArchiveSetting?, string?)?> setting = await _historicArchiveService.GetArchiveSettingExpandAsync(((IEnumerable<VarTag>)tags).Select((Func<VarTag, long>)((VarTag o) => o.Id)));
		foreach (VarTag item in tags.Where((VarTag x) => x.Type == VariableType.System))
		{
			string text = "State_";
			string description;
			if (!item.Name.StartsWith(text))
			{
				description = _languageRoot[item.Description, Array.Empty<object>()];
			}
			else
			{
				ILanguageRoot languageRoot = _languageRoot;
				string tunnelStateSystemVariableDescriptionLanguageKey = VariableConsts.GetTunnelStateSystemVariableDescriptionLanguageKey();
				object[] array = new object[1];
				string name = item.Name;
				int length = text.Length;
				array[0] = name.Substring(length, name.Length - length);
				description = languageRoot[tunnelStateSystemVariableDescriptionLanguageKey, array];
			}
			item.Description = description;
		}
		VarTagRspDto[] data = tags.Select((VarTag p) => (!setting.ContainsKey(p.Id) || !setting[p.Id].HasValue) ? VarTagRspDto.CreateFromEntity(p, Guid.Empty, null, null, null) : VarTagRspDto.CreateFromEntity(p, setting[p.Id].Value.Item1, setting[p.Id].Value.Item2, setting[p.Id].Value.Item3, setting[p.Id].Value.Item4)).ToArray();
		return Ok(new VarTagPagedRspDto
		{
			Page = query.Page,
			PageSize = query.PageSize,
			Data = data,
			Total = total,
			TotalPage = (int)Math.Ceiling((double)total * 1.0 / (double)query.PageSize)
		});
	}

	/// <summary>
	/// 获取变量
	/// </summary>
	/// <param name="tunnelId"></param>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpGet("{id}")]
	[ProducesDefaultResponseType(typeof(VarTagRspDto))]
	public async Task<IActionResult> GetTag([FromRoute] int tunnelId, [FromRoute] int id)
	{
		VarTag tag = await _queryService.FindTagAsync(id);
		if (tag == null)
		{
			return NotFound();
		}
		VarTunnel varTunnel = await _queryService.FindTunnelAsync(tunnelId);
		if (varTunnel == null)
		{
			return NotFound();
		}
		if (tag.TunnelId != varTunnel.Id)
		{
			if (!varTunnel.HasSubTunnel())
			{
				return BadRequest();
			}
			if (!Enumerable.Contains(await _queryService.GetSubTunnelIdsAsync(varTunnel.Id), tag.TunnelId))
			{
				return BadRequest();
			}
		}
		if (tag.Type == VariableType.System)
		{
			string text = "State_";
			if (tag.Name.StartsWith(text))
			{
				string text2 = tag.Name.Substring(text.Length);
				tag.Description = _languageRoot[VariableConsts.GetTunnelStateSystemVariableDescriptionLanguageKey(), new object[1] { text2 }];
			}
			else
			{
				tag.Description = _languageRoot[tag.Description, Array.Empty<object>()];
			}
		}
		Dictionary<long, (Guid, string, ArchiveSetting, string)?> dictionary = await _historicArchiveService.GetArchiveSettingExpandAsync(new long[1] { id });
		return Ok((dictionary.ContainsKey(id) && dictionary[id].HasValue) ? VarTagRspDto.CreateFromEntity(tag, dictionary[id].Value.Item1, dictionary[id].Value.Item2, dictionary[id].Value.Item3, dictionary[id].Value.Item4) : VarTagRspDto.CreateFromEntity(tag, Guid.Empty, null, null, null));
	}

	/// <summary>
	/// 获取通道协议参数
	/// </summary>
	/// <param name="tunnel"></param>
	/// <returns></returns>
	private async Task<ProtocolInfo?> GetIOTunnelProtocolInfoAsync(VarTunnel tunnel)
	{
		IOTunnelConfig iOTunnelConfig = (tunnel.ParentId.HasValue ? (await _queryService.FindTunnelAsync(tunnel.ParentId.Value)).Config.Value.Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions) : tunnel.Config.Value.Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions));
		if (iOTunnelConfig != null)
		{
			return _protocolCache.GetProtocol(iOTunnelConfig.Protocol);
		}
		return null;
	}

	/// <summary>
	/// 新建变量
	/// </summary>
	/// <returns></returns>
	[HttpPost]
	[ProducesDefaultResponseType(typeof(VarTagRspDto[]))]
	public async Task<IActionResult> CreateTags([FromRoute] int tunnelId, [FromBody] VarTagDto[]? tagList)
	{
		if (tagList == null)
		{
			return BadRequest();
		}
		if (tagList.Length == 0)
		{
			return Ok();
		}
		VarTunnel tunnel = await _queryService.FindTunnelAsync(tunnelId);
		if (tunnel == null)
		{
			return NotFound();
		}
		if (tunnel.Type == VariableType.System)
		{
			return BadRequest("系统变量不允许添加");
		}
		ProtocolInfo protocol = null;
		if (tunnel.Type == VariableType.IO)
		{
			protocol = await GetIOTunnelProtocolInfoAsync(tunnel);
		}
		List<VarTag> entities = new List<VarTag>();
		List<VarTag> existTags = (await _queryService.FindTagListAsync()).ToList();
		if (tunnel.HasSubTunnel())
		{
			int[] subTunnelIds = await _queryService.GetSubTunnelIdsAsync(tunnel.Id);
			IEnumerable<IGrouping<int?, VarTagDto>> enumerable = from tag in tagList
				group tag by tag.TunnelId;
			foreach (IGrouping<int?, VarTagDto> tagGroup in enumerable)
			{
				if (!tagGroup.Key.HasValue)
				{
					return BadRequest("在父通道下创建Tag时必须指定TunnelId");
				}
				int actualTunnelId = tagGroup.Key.Value;
				if (!Enumerable.Contains(subTunnelIds, actualTunnelId))
				{
					return BadRequest($"指定的目标通道ID {actualTunnelId} 不是有效的子通道");
				}
				VarTunnel varTunnel = await _queryService.FindTunnelAsync(actualTunnelId);
				if (varTunnel == null)
				{
					return BadRequest($"目标通道 {actualTunnelId} 不存在");
				}
				IActionResult actionResult = await ProcessTunnelTags(actualTunnelId, varTunnel, tagGroup);
				if (actionResult != null)
				{
					return actionResult;
				}
			}
		}
		else
		{
			IActionResult actionResult2 = await ProcessTunnelTags(tunnelId, tunnel, tagList);
			if (actionResult2 != null)
			{
				return actionResult2;
			}
		}
		await _configService.AddTagsAsync(entities.ToArray());
		await _runner.ReloadVariableServiceAsync();
		_variableConfigEvents.RaiseOnTagChanged(entities.ToArray());
		Dictionary<long, (Guid, string?, ArchiveSetting?, string?)?> setting = await _historicArchiveService.GetArchiveSettingExpandAsync(((IEnumerable<VarTag>)entities).Select((Func<VarTag, long>)((VarTag o) => o.Id)));
		return Ok(entities.Select((VarTag p) => (!setting.ContainsKey(p.Id) || !setting[p.Id].HasValue) ? VarTagRspDto.CreateFromEntity(p, Guid.Empty, null, null, null) : VarTagRspDto.CreateFromEntity(p, setting[p.Id].Value.Item1, setting[p.Id].Value.Item2, setting[p.Id].Value.Item3, setting[p.Id].Value.Item4)).ToArray());
		async Task<IActionResult?> ProcessTunnelTags(int tunnelId2, VarTunnel actualTunnel, IEnumerable<VarTagDto> tagsToProcess)
		{
			IEnumerable<int> existIntervals = from x in await _queryService.FindIntervalsAsync(tunnelId2)
				where x.Enable
				select x.Interval;
			foreach (VarTagDto item2 in tagsToProcess)
			{
				CheckResult checkResult = item2.Check(null, actualTunnel.Type, protocol, existTags, existIntervals, _interpreter, ControllerContext.HttpContext.RequestServices);
				if (!checkResult.Result)
				{
					return BadRequest(checkResult.Message);
				}
				VarTag item = new VarTag
				{
					Id = 0,
					GroupId = item2.GroupId,
					TunnelId = tunnelId2,
					Name = item2.Name,
					Description = item2.Description,
					Type = actualTunnel.Type,
					DataType = VariableDataTypeConverter.FromTypeIndex(item2.Type),
					DataTypeRefId = item2.Type,
					DataTypeRefContent = item2.TypeContent,
					Config = item2.Config,
					ScopeType = item2.ScopeType.GetValueOrDefault()
				};
				entities.Add(item);
				existTags.Add(item);
			}
			return null;
		}
	}

	/// <summary>
	/// 修改变量
	/// </summary>
	/// <returns></returns>
	[HttpPut]
	[ProducesDefaultResponseType(typeof(VarTagRspDto[]))]
	public async Task<IActionResult> UpdateTags([FromRoute] int tunnelId, [FromBody] VarTagUpdateDto[]? tagList)
	{
		if (tagList == null)
		{
			return BadRequest();
		}
		if (tagList.Length == 0)
		{
			return Ok();
		}
		VarTunnel tunnel = await _queryService.FindTunnelAsync(tunnelId);
		if (tunnel == null)
		{
			return NotFound();
		}
		if (tunnel.Type == VariableType.System)
		{
			return BadRequest("系统变量不允许修改");
		}
		ProtocolInfo protocol = null;
		if (tunnel.Type == VariableType.IO)
		{
			protocol = await GetIOTunnelProtocolInfoAsync(tunnel);
		}
		Dictionary<int, VarTag> entities = new Dictionary<int, VarTag>();
		List<VarTag> existTags = (await _queryService.FindTagListAsync()).ToList();
		Dictionary<string, string> nameChanged = new Dictionary<string, string>();
		if (tunnel.HasSubTunnel())
		{
			int[] subTunnelIds = await _queryService.GetSubTunnelIdsAsync(tunnel.Id);
			IEnumerable<IGrouping<int?, VarTagUpdateDto>> enumerable = from tag in tagList
				group tag by tag.TunnelId;
			foreach (IGrouping<int?, VarTagUpdateDto> tagGroup in enumerable)
			{
				if (!tagGroup.Key.HasValue)
				{
					return BadRequest("在父通道下更新Tag时必须指定TunnelId");
				}
				int actualTunnelId = tagGroup.Key.Value;
				if (!Enumerable.Contains(subTunnelIds, actualTunnelId))
				{
					return BadRequest($"指定的目标通道ID {actualTunnelId} 不是有效的子通道");
				}
				VarTunnel varTunnel = await _queryService.FindTunnelAsync(actualTunnelId);
				if (varTunnel == null)
				{
					return BadRequest($"目标通道 {actualTunnelId} 不存在");
				}
				IActionResult actionResult = await ProcessTunnelUpdateTags(actualTunnelId, varTunnel, tagGroup);
				if (actionResult != null)
				{
					return actionResult;
				}
			}
		}
		else
		{
			IActionResult actionResult2 = await ProcessTunnelUpdateTags(tunnelId, tunnel, tagList);
			if (actionResult2 != null)
			{
				return actionResult2;
			}
		}
		VarTag[] array = existTags.ToArray();
		foreach (VarTag copyTag in entities.Values)
		{
			int num = Array.FindIndex(array, (VarTag x) => x.Id == copyTag.Id);
			if (num != -1)
			{
				array[num] = copyTag;
			}
		}
		VarTag[] result = await _configService.UpdateTagsAsync(entities.Values.ToArray());
		await _variableReferenceService.RedirectVariableReferenceBatch(nameChanged);
		await _runner.ReloadVariableServiceAsync();
		_variableConfigEvents.RaiseOnTagChanged(result);
		Dictionary<long, (Guid, string?, ArchiveSetting?, string?)?> setting = await _historicArchiveService.GetArchiveSettingExpandAsync(((IEnumerable<VarTag>)result).Select((Func<VarTag, long>)((VarTag o) => o.Id)));
		return Ok(result.Select((VarTag p) => (!setting.ContainsKey(p.Id) || !setting[p.Id].HasValue) ? VarTagRspDto.CreateFromEntity(p, Guid.Empty, null, null, null) : VarTagRspDto.CreateFromEntity(p, setting[p.Id].Value.Item1, setting[p.Id].Value.Item2, setting[p.Id].Value.Item3, setting[p.Id].Value.Item4)).ToArray());
		async Task<IActionResult?> ProcessTunnelUpdateTags(int num2, VarTunnel actualTunnel, IEnumerable<VarTagUpdateDto> tagsToProcess)
		{
			IEnumerable<int> existIntervals = from x in await _queryService.FindIntervalsAsync(num2)
				where x.Enable
				select x.Interval;
			foreach (VarTagUpdateDto tag in tagsToProcess)
			{
				VarTag varTag = existTags.FirstOrDefault((VarTag x) => x.Id == tag.Id);
				if (varTag != null)
				{
					CheckResult checkResult = tag.Check(tag.Id, actualTunnel.Type, protocol, existTags, existIntervals, _interpreter, ControllerContext.HttpContext.RequestServices);
					if (!checkResult.Result)
					{
						return BadRequest(checkResult.Message);
					}
					if (varTag.TunnelId == num2)
					{
						varTag.GroupId = tag.GroupId;
					}
					else
					{
						varTag.TunnelId = num2;
						varTag.GroupId = null;
					}
					if (tag.Sort != 0 && varTag.Sort != tag.Sort)
					{
						VarTag varTag2 = existTags.FirstOrDefault((VarTag x) => x.Sort == tag.Sort);
						if (varTag2 != null)
						{
							varTag2.Sort = varTag.Sort;
							entities[varTag2.Id] = varTag2;
						}
						varTag.Sort = tag.Sort;
					}
					if (varTag.Name != tag.Name)
					{
						nameChanged[varTag.Name] = tag.Name;
						varTag.Name = tag.Name;
					}
					varTag.Description = tag.Description;
					varTag.Type = actualTunnel.Type;
					varTag.Config = tag.Config;
					varTag.DataType = VariableDataTypeConverter.FromTypeIndex(tag.Type);
					varTag.DataTypeRefId = tag.Type;
					varTag.DataTypeRefContent = tag.TypeContent;
					varTag.ScopeType = tag.ScopeType.GetValueOrDefault();
					entities[varTag.Id] = varTag;
				}
			}
			return null;
		}
	}

	/// <summary>
	/// 删除变量节点
	/// </summary>
	/// <returns></returns>
	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteTag([FromRoute] int tunnelId, [FromRoute] int id)
	{
		VarTunnel varTunnel = await _queryService.FindTunnelAsync(tunnelId);
		if (varTunnel == null)
		{
			return NotFound();
		}
		if (varTunnel.Type == VariableType.System)
		{
			return BadRequest("系统变量不允许删除");
		}
		await _configService.DeleteTagAsync(id);
		await _runner.ReloadVariableServiceAsync();
		return Ok();
	}

	/// <summary>
	/// 批量删除变量节点
	/// </summary>
	/// <returns></returns>
	[HttpDelete]
	public async Task<IActionResult> DeleteTags([FromRoute] int tunnelId, [FromBody] int[] ids)
	{
		if (ids.Length == 0)
		{
			return Ok();
		}
		VarTunnel varTunnel = await _queryService.FindTunnelAsync(tunnelId);
		if (varTunnel == null)
		{
			return NotFound();
		}
		if (varTunnel.Type == VariableType.System)
		{
			return BadRequest("系统变量不允许删除");
		}
		await _configService.DeleteTagsAsync(ids);
		await _runner.ReloadVariableServiceAsync();
		return Ok();
	}

	/// <summary>
	/// 诊断变量
	/// </summary>
	/// <returns></returns>
	[HttpGet("diagnosis")]
	[ProducesDefaultResponseType(typeof(TagDiagnosisInfoDto[]))]
	public async Task<IActionResult> CheckTags([FromRoute] int tunnelId, [FromServices] SIOTRunner siotRunner, [FromServices] ISiotClient siotClient)
	{
		VarTunnel tunnel = await _queryService.FindTunnelAsync(tunnelId);
		if (tunnel == null)
		{
			return NotFound();
		}
		if (tunnel.Type != VariableType.IO)
		{
			return BadRequest("非外部通道不支持诊断");
		}
		if (await _runner.GetServiceState("var") != ProjectServiceState.Started)
		{
			await siotRunner.LoadAsync(run: false);
		}
		string siotTunnelId = SIOTRunner.TunnelIdToSiotGuid(tunnel.ParentId ?? tunnel.Id).ToString();
		SiotTagDiagnosisResult checkResult = await siotClient.ReadTagDiagnosis(new SiotTagDiagnosis
		{
			Devices = new string[1] { siotTunnelId }
		});
		if (checkResult.Code == SiotCodeResult.Succeed && checkResult.Devices.ContainsKey(siotTunnelId) && checkResult.Devices[siotTunnelId] != null)
		{
			Dictionary<string, int> tagsId = (await _queryService.FindTagListAsync(tunnel.Id)).ToDictionary((VarTag x) => x.Name, (VarTag x) => x.Id);
			return Ok(from x in checkResult.Devices[siotTunnelId]
				where x.Value != null && x.Value.Length != 0
				select new TagDiagnosisInfoDto
				{
					Id = (tagsId.ContainsKey(x.Key) ? tagsId[x.Key] : 0),
					Name = x.Key,
					DiagnosisInfos = x.Value
				});
		}
		return Ok(Array.Empty<TagDiagnosisInfoDto>());
	}
}
