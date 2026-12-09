using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CMS.ConfigDb.UnitOfWork;
using CMS.Framework.Variable;
using CMS.Framework.Variable.Protocol;
using CMS.Framework.Variable.TunnelConfig;
using CMS.Framework.Variable.VariableConfig;
using CMS.Plugin.Variable.Models;
using CMS.Plugin.Variable.Models.AutoTag;
using CMS.Plugin.Variable.Models.Tag;
using CMS.Plugin.Variable.Models.Tunnel;
using CMS.Plugin.Variable.Utils;
using CMS.Project.Abstractions;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Models.Filter;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SYC.SIOT.Client.Model;

namespace CMS.Plugin.Variable.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/variable/tunnel")]
[ApiVersion("1.0")]
public class VarTunnelController : ControllerBase
{
	private readonly IVariableConfigService _configService;

	private readonly IVariableQueryService _queryService;

	private readonly IProjectServiceRunner _runner;

	private readonly ProtocolCache _protocolCache;

	public VarTunnelController(IVariableConfigService configService, IVariableQueryService queryService, IProjectServiceRunner runner, ProtocolCache protocolCache)
	{
		_configService = configService;
		_queryService = queryService;
		_runner = runner;
		_protocolCache = protocolCache;
	}

	/// <summary>
	/// 获取所有通道
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	[ProducesDefaultResponseType(typeof(VarTunnel[]))]
	public async Task<IActionResult> GetTunnels()
	{
		return Ok(await _queryService.FindTunnelListAsync());
	}

	/// <summary>
	/// 获取通道
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpGet("{id}")]
	[ProducesDefaultResponseType(typeof(VarTunnel))]
	public async Task<IActionResult> GetTunnel(int id)
	{
		VarTunnel varTunnel = await _queryService.FindTunnelAsync(id);
		if (varTunnel == null)
		{
			return NotFound();
		}
		return Ok(varTunnel);
	}

	/// <summary>
	/// 获取通道采集间隔明细
	/// </summary>
	/// <returns></returns>
	[HttpGet("{id}/interval")]
	[ProducesDefaultResponseType(typeof(VarIntervalQueryDto[]))]
	public async Task<IActionResult> GetTunnelIntervals(int id)
	{
		VarTunnel varTunnel = await _queryService.FindTunnelAsync(id);
		if (varTunnel == null)
		{
			return BadRequest();
		}
		if (varTunnel.Type != VariableType.IO)
		{
			return BadRequest();
		}
		VarInterval[] intervals = await _queryService.FindIntervalsAsync(id);
		Dictionary<int, int> tagsIntervalDic = (from x in await _queryService.FindTagListAsync(id)
			where x.Config.HasValue
			select x.Config.Value.GetProperty("interval").GetInt32() into x
			group x by x).ToDictionary((IGrouping<int, int> x) => x.Key, (IGrouping<int, int> x) => x.Count());
		IEnumerable<VarIntervalQueryDto> value = intervals.Select((VarInterval x) => VarIntervalQueryDto.FromEntity(x, tagsIntervalDic.ContainsKey(x.Interval) ? tagsIntervalDic[x.Interval] : 0));
		return Ok(value);
	}

	/// <summary>
	/// 获取通道采集间隔汇总
	/// </summary>
	/// <returns></returns>
	[HttpGet("interval")]
	[ProducesDefaultResponseType(typeof(VarInterval[]))]
	public async Task<IActionResult> GetTotalTunnelIntervals([FromQuery] bool onlyEnable = false)
	{
		return Ok(await _queryService.FindIntervalsSummaryAsync(onlyEnable));
	}

	/// <summary>
	/// 修改通道采集间隔
	/// </summary>
	/// <returns></returns>
	[HttpPut("{id}/interval")]
	[ProducesDefaultResponseType(typeof(VarInterval[]))]
	public async Task<IActionResult> UpdateTunnelIntervals(int id, VarIntervalDto[] intervalDtos)
	{
		VarTunnel varTunnel = await _queryService.FindTunnelAsync(id);
		if (varTunnel == null)
		{
			return BadRequest();
		}
		if (varTunnel.Type != VariableType.IO)
		{
			return BadRequest();
		}
		int num = 0;
		for (int i = 0; i < intervalDtos.Length; i++)
		{
			intervalDtos[i].Sort = num;
			num++;
		}
		(bool, string) tuple = VarIntervalDto.Check(intervalDtos);
		if (!tuple.Item1)
		{
			return BadRequest(tuple.Item2);
		}
		VarInterval[] array = await _queryService.FindIntervalsAsync(varTunnel.Id);
		int[] existIntervalIds = array.Select((VarInterval x) => x.Id).ToArray();
		if (intervalDtos.Any((VarIntervalDto x) => !Enumerable.Contains(existIntervalIds, x.Id)))
		{
			return BadRequest("采集间隔Id不存在");
		}
		List<VarInterval> results = new List<VarInterval>();
		List<VarInterval> list = new List<VarInterval>();
		List<VarInterval> deleteIntervals = new List<VarInterval>();
		VarInterval[] array2 = array;
		foreach (VarInterval interval in array2)
		{
			VarIntervalDto varIntervalDto = intervalDtos.FirstOrDefault((VarIntervalDto x) => x.Id == interval.Id);
			if (varIntervalDto == null)
			{
				deleteIntervals.Add(interval);
				continue;
			}
			if (!varIntervalDto.IsSame(interval))
			{
				interval.Interval = varIntervalDto.Interval;
				interval.Enable = varIntervalDto.Enable;
				interval.Sort = varIntervalDto.Sort;
				list.Add(interval);
			}
			results.Add(interval);
		}
		bool flag = false;
		if (list.Count > 0)
		{
			await _configService.UpdateIntervalsAsync(list.ToArray());
			flag = true;
		}
		if (deleteIntervals.Count > 0)
		{
			await _configService.CombineIntervalsAsync(intervalDtos.First().Id, deleteIntervals.Select((VarInterval x) => x.Id).ToArray());
			flag = true;
		}
		if (flag)
		{
			await _runner.ReloadVariableServiceAsync();
		}
		return Ok(results.OrderBy((VarInterval x) => x.Sort).ToArray());
	}

	/// <summary>
	/// 获取通道是否支持自动标签
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpGet("{id}/autotag/support")]
	[ProducesDefaultResponseType(typeof(SupportInfo))]
	public async Task<IActionResult> GetTunnelAutoTagSupport(int id)
	{
		VarTunnel tunnel = await _queryService.FindTunnelAsync(id);
		if (tunnel == null || tunnel.Type != VariableType.IO || !tunnel.Config.HasValue)
		{
			return NotFound();
		}
		IOTunnelConfig iOTunnelConfig;
		if (tunnel.IsSubTunnel())
		{
			VarTunnel varTunnel = await _queryService.FindTunnelAsync(tunnel.ParentId.Value);
			if (varTunnel == null || varTunnel.Type != VariableType.IO || !varTunnel.Config.HasValue)
			{
				return NotFound();
			}
			iOTunnelConfig = varTunnel.Config.Value.Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
		}
		else
		{
			iOTunnelConfig = tunnel.Config.Value.Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
		}
		if (iOTunnelConfig == null)
		{
			return NotFound();
		}
		ProtocolInfo protocol = _protocolCache.GetProtocol(iOTunnelConfig.Protocol);
		if (protocol.Type == "CNC")
		{
			IOSubCncTunnelConfig iOSubCncTunnelConfig = tunnel.Config.Value.Deserialize<IOSubCncTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
			if (iOSubCncTunnelConfig == null)
			{
				return NotFound();
			}
			if (iOSubCncTunnelConfig.CncType != "CNC")
			{
				return Ok(new SupportInfo(Support: false, ExistsTree: false));
			}
		}
		return Ok(new SupportInfo(protocol.BrowseLabel, protocol.BrowseLabelTree));
	}

	/// <summary>
	/// 获取通道自动标签
	/// </summary>
	/// <returns></returns>
	[HttpGet("{id}/autotag")]
	[ProducesDefaultResponseType(typeof(AutoTagInfo))]
	public async Task<IActionResult> GetTunnelAutoTag(int id, [FromQuery] string? node, [FromQuery] string? dataType, [FromQuery] string? keyword, [FromQuery] int? skip, [FromQuery] int? take, [FromServices] HttpSiotTagClient siotClient)
	{
		VarTunnel tunnel = await _queryService.FindTunnelAsync(id);
		if (tunnel == null || tunnel.Type != VariableType.IO || !tunnel.Config.HasValue)
		{
			return NotFound();
		}
		IOTunnelConfig iOTunnelConfig;
		if (tunnel.IsSubTunnel())
		{
			VarTunnel varTunnel = await _queryService.FindTunnelAsync(tunnel.ParentId.Value);
			if (varTunnel == null || varTunnel.Type != VariableType.IO || !varTunnel.Config.HasValue)
			{
				return NotFound();
			}
			iOTunnelConfig = varTunnel.Config.Value.Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
		}
		else
		{
			iOTunnelConfig = tunnel.Config.Value.Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
		}
		if (iOTunnelConfig == null)
		{
			return NotFound();
		}
		ProtocolInfo protocol = _protocolCache.GetProtocol(iOTunnelConfig.Protocol);
		if (!protocol.BrowseLabel)
		{
			return BadRequest("不支持自动标签");
		}
		SiotAutoTagResult siotAutoTagResult = await SiotAutoTagTool.GetAutoTagFromSiotAsync(siotClient, protocol, tunnel.Id, iOTunnelConfig, node, dataType, keyword, skip, take);
		if (siotAutoTagResult.Result)
		{
			return Ok(siotAutoTagResult.AutoTagInfo);
		}
		return BadRequest(siotAutoTagResult.Message);
	}

	/// <summary>
	/// 关闭通道自动标签
	/// </summary>
	/// <returns></returns>
	[HttpDelete("{id}/autotag")]
	public async Task<IActionResult> StopTunnelAutoTag(int id, [FromServices] HttpSiotTagClient siotClient)
	{
		VarTunnel tunnel = await _queryService.FindTunnelAsync(id);
		if (tunnel == null || tunnel.Type != VariableType.IO || !tunnel.Config.HasValue)
		{
			return NotFound();
		}
		IOTunnelConfig iOTunnelConfig;
		if (tunnel.IsSubTunnel())
		{
			VarTunnel varTunnel = await _queryService.FindTunnelAsync(tunnel.ParentId.Value);
			if (varTunnel == null || varTunnel.Type != VariableType.IO || !varTunnel.Config.HasValue)
			{
				return NotFound();
			}
			iOTunnelConfig = varTunnel.Config.Value.Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
		}
		else
		{
			iOTunnelConfig = tunnel.Config.Value.Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
		}
		if (iOTunnelConfig == null)
		{
			return NotFound();
		}
		if (!_protocolCache.GetProtocol(iOTunnelConfig.Protocol).BrowseLabel)
		{
			return BadRequest("不支持自动标签");
		}
		SiotCodeResult siotCodeResult = await SiotAutoTagTool.StopAutoTagFromSiotAsync(siotClient, tunnel.Id);
		if (siotCodeResult == SiotCodeResult.Succeed)
		{
			return Ok();
		}
		return BadRequest($"关闭失败：错误码{siotCodeResult}");
	}

	/// <summary>
	/// 导入通道原生标签
	/// </summary>
	/// <returns></returns>
	[HttpPost("{id}/autotag/import")]
	public async Task<IActionResult> ImportTunnelAutoTag(int id, IFormFile? file)
	{
		VarTunnel varTunnel = await _queryService.FindTunnelAsync(id);
		if (varTunnel == null || varTunnel.Type != VariableType.IO || !varTunnel.Config.HasValue)
		{
			return NotFound();
		}
		if (file == null || file.Length == 0L)
		{
			return BadRequest("No file uploaded.");
		}
		string path = Path.GetRandomFileName() + Path.GetExtension(file.FileName);
		string text = Path.Combine(Path.GetTempPath(), "CMS", "Variable", "AutoTag");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string tempFilePath = Path.Combine(text, path);
		try
		{
			await using (FileStream stream = new FileStream(tempFilePath, FileMode.Create))
			{
				await file.CopyToAsync(stream);
			}
			List<VariableInfo> variableConfigs = SiotAutoTagImportHelper.GenerateVariablesFromFile(tempFilePath);
			if (variableConfigs.Count == 0)
			{
				return BadRequest("文件中没有有效的变量配置");
			}
			VarTag[] source = await _queryService.FindTagListAsync();
			List<string> list = variableConfigs.Select((VariableInfo x) => x.Name.Trim()).Intersect(source.Select((VarTag x) => x.Name.Trim())).ToList();
			if (list.Any())
			{
				return BadRequest("导入的变量名与现有变量名冲突：" + string.Join(", ", list));
			}
			VarTag[] tags = variableConfigs.Select((VariableInfo x) => new VarTag
			{
				Name = x.Name,
				TunnelId = id,
				Type = VariableType.IO,
				DataType = x.DataType,
				Description = x.Description,
				Config = x.Config
			}).ToArray();
			await _configService.AddTagsAsync(tags);
			return Ok();
		}
		finally
		{
			if (System.IO.File.Exists(tempFilePath))
			{
				System.IO.File.Delete(tempFilePath);
			}
		}
	}

	/// <summary>
	/// 测试CMS站点通道是否可连接
	/// </summary>
	/// <returns></returns>
	[HttpPost("share/ping")]
	public async Task<IActionResult> PingShareTunnel([FromBody] ShareTunnelConfig shareTunnelConfig, [FromServices] IHttpClientFactory httpClientFactory)
	{
		try
		{
			HttpClient httpClient = httpClientFactory.CreateClient();
			httpClient.Timeout = TimeSpan.FromSeconds(5.0);
			(await httpClient.GetAsync($"http://{shareTunnelConfig.Server}:{shareTunnelConfig.Port}/api/v1/info/ready")).EnsureSuccessStatusCode();
			return Ok();
		}
		catch (Exception)
		{
			return BadRequest("连接失败");
		}
	}

	/// <summary>
	/// CMS站点通道下通道树查询
	/// </summary>
	/// <returns></returns>
	[HttpPost("{id}/share/tree")]
	public async Task<IActionResult> GetShareTunnelTree([FromRoute] int id, [FromBody] VarFilterTreeQuery query, [FromServices] IHttpClientFactory httpClientFactory)
	{
		VarTunnel varTunnel = await _queryService.FindTunnelAsync(id);
		if (varTunnel == null || varTunnel.Type != VariableType.Share)
		{
			return NotFound();
		}
		ShareTunnelConfig shareTunnelConfig = varTunnel.Config.Value.Deserialize<ShareTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
		if (shareTunnelConfig == null)
		{
			return NotFound();
		}
		try
		{
			HttpClient httpClient = httpClientFactory.CreateClient();
			httpClient.Timeout = TimeSpan.FromSeconds(5.0);
			HttpResponseMessage response = await httpClient.PostAsJsonAsync($"http://{shareTunnelConfig.Server}:{shareTunnelConfig.Port}/api/v1/variable/tunnel/tree", query);
			JsonElement jsonElement = await response.Content.ReadFromJsonAsync<JsonElement>();
			if (response.IsSuccessStatusCode)
			{
				return Ok(jsonElement);
			}
			return BadRequest("远程站点未运行工程");
		}
		catch (Exception)
		{
			return BadRequest("连接失败");
		}
	}

	/// <summary>
	/// CMS站点通道下变量查询
	/// </summary>
	/// <returns></returns>
	[HttpPost("{id}/share/{tunnelId}/tag/query")]
	[ProducesDefaultResponseType(typeof(VarTagRspDto[]))]
	public async Task<IActionResult> GetShareTunnelTags([FromRoute] int id, [FromRoute] int tunnelId, [FromBody] VarFilterTagQuery query, [FromServices] IHttpClientFactory httpClientFactory)
	{
		VarTunnel varTunnel = await _queryService.FindTunnelAsync(id);
		if (varTunnel == null || varTunnel.Type != VariableType.Share)
		{
			return NotFound();
		}
		ShareTunnelConfig shareTunnelConfig = varTunnel.Config.Value.Deserialize<ShareTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
		if (shareTunnelConfig == null)
		{
			return NotFound();
		}
		try
		{
			HttpClient httpClient = httpClientFactory.CreateClient();
			httpClient.Timeout = TimeSpan.FromSeconds(5.0);
			HttpResponseMessage response = await httpClient.PostAsJsonAsync($"http://{shareTunnelConfig.Server}:{shareTunnelConfig.Port}/api/v1/variable/tunnel/{tunnelId}/tag/query", query);
			JsonElement jsonElement = await response.Content.ReadFromJsonAsync<JsonElement>();
			if (response.IsSuccessStatusCode)
			{
				return Ok(jsonElement);
			}
			return BadRequest(jsonElement);
		}
		catch (Exception)
		{
			return BadRequest("连接失败");
		}
	}

	/// <summary>
	/// 启用通道
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpPut("{id}/enable")]
	public Task<IActionResult> EnableTunnel(int id)
	{
		return SetTunnelEnable(id, enable: true);
	}

	/// <summary>
	/// 禁用通道
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpPut("{id}/disable")]
	public Task<IActionResult> DisableTunnel(int id)
	{
		return SetTunnelEnable(id, enable: false);
	}

	/// <summary>
	/// 设置通道启用
	/// </summary>
	/// <param name="id"></param>
	/// <param name="enable"></param>
	/// <returns></returns>
	private async Task<IActionResult> SetTunnelEnable(int id, bool enable)
	{
		VarTunnel varTunnel = await _queryService.FindTunnelAsync(id);
		if (varTunnel == null)
		{
			return BadRequest();
		}
		if (varTunnel.Enable != enable)
		{
			varTunnel.Enable = enable;
			await _configService.UpdateTunnelAsync(varTunnel);
			await _runner.ReloadVariableServiceAsync();
		}
		return Ok();
	}

	/// <summary>
	/// 新建通道
	/// </summary>
	/// <returns></returns>
	[HttpPost]
	[ProducesDefaultResponseType(typeof(VarTunnel))]
	public async Task<IActionResult> CreateTunnel(VarTunnelCreateDto tunnel, [FromServices] ProtocolCache protocolCache, [FromServices] ConfigDbUnitOfWork unitOfWork)
	{
		CheckResult checkResult = tunnel.Check(null, protocolCache, await _queryService.FindTunnelListAsync());
		if (!checkResult.Result)
		{
			return BadRequest(checkResult.Message);
		}
		await unitOfWork.BeginAsync();
		try
		{
			VarTunnel newTunnel = await _configService.AddTunnelAsync(new VarTunnel
			{
				ParentId = tunnel.ParentId,
				Name = tunnel.Name,
				Description = tunnel.Description,
				Type = tunnel.Type,
				TypeTag = tunnel.GetTypeTag(protocolCache),
				Config = tunnel.Config
			});
			bool hasCopy = false;
			if (tunnel.CopyConfig != null)
			{
				VarCopyConfig copyConfig = tunnel.CopyConfig;
				VarTunnel copyTunnel = await _queryService.FindTunnelAsync(copyConfig.CopyFromId);
				if (copyTunnel == null)
				{
					throw new ArgumentNullException();
				}
				if (!copyTunnel.IsEndTunnel())
				{
					IEnumerable<VarTunnel> enumerable = (await _queryService.FindTunnelListAsync()).Where((VarTunnel x) => x.ParentId == copyTunnel.Id);
					foreach (VarTunnel copySubTunnel in enumerable)
					{
						VarTunnel newSubTunnel = await _configService.AddTunnelAsync(new VarTunnel
						{
							ParentId = newTunnel.Id,
							Name = copySubTunnel.Name,
							Description = copySubTunnel.Description,
							Type = copySubTunnel.Type,
							TypeTag = copySubTunnel.TypeTag,
							Config = copySubTunnel.Config
						});
						if (newTunnel.Type == VariableType.IO)
						{
							await CopyIntervalsToTunnelAsync(newSubTunnel.Id, copySubTunnel.Id);
						}
						(bool, string) tuple = await CopyTagsToTunnelAsync(newSubTunnel.Id, copySubTunnel.Id, copyConfig);
						if (!tuple.Item1)
						{
							throw new ArgumentException(tuple.Item2);
						}
					}
				}
				else
				{
					if (newTunnel.Type == VariableType.IO)
					{
						await CopyIntervalsToTunnelAsync(newTunnel.Id, copyTunnel.Id);
					}
					(bool, string) tuple2 = await CopyTagsToTunnelAsync(newTunnel.Id, copyTunnel.Id, copyConfig);
					if (!tuple2.Item1)
					{
						throw new ArgumentException(tuple2.Item2);
					}
				}
				hasCopy = true;
			}
			else if (newTunnel.Type == VariableType.IO && newTunnel.IsEndTunnel())
			{
				VarInterval[] defaultIntervals = VarInterval.GetDefaultIntervals(newTunnel.Id);
				await _configService.AddIntervalsAsync(defaultIntervals);
			}
			await unitOfWork.CommitAsync();
			if (hasCopy)
			{
				await _runner.ReloadVariableServiceAsync();
			}
			return Ok(newTunnel);
		}
		catch (Exception ex)
		{
			await unitOfWork.RollBackAsync();
			return BadRequest(new
			{
				code = 400,
				msg = ex.Message
			});
		}
	}

	/// <summary>
	/// 复制通道采集间隔
	/// </summary>
	/// <param name="tunnelId"></param>
	/// <param name="copyTunnelId"></param>
	/// <returns></returns>
	private async Task CopyIntervalsToTunnelAsync(int tunnelId, int copyTunnelId)
	{
		VarInterval[] intervals = (await _queryService.FindIntervalsAsync(copyTunnelId)).Select((VarInterval x) => new VarInterval
		{
			Interval = x.Interval,
			Enable = x.Enable,
			TunnelId = tunnelId
		}).ToArray();
		await _configService.AddIntervalsAsync(intervals);
	}

	/// <summary>
	/// 复制通道变量
	/// </summary>
	/// <param name="tunnelId"></param>
	/// <param name="copyTunnelId"></param>
	/// <param name="copyConfig"></param>
	/// <returns></returns>
	private async Task<(bool, string?)> CopyTagsToTunnelAsync(int tunnelId, int copyTunnelId, VarCopyConfig copyConfig)
	{
		VarTag[] tags = await _queryService.FindTagListAsync(copyTunnelId);
		List<VarTag> addTags = new List<VarTag>();
		addTags.AddRange(from x in tags
			where !x.GroupId.HasValue
			select new VarTag
			{
				GroupId = null,
				TunnelId = tunnelId,
				Name = x.Name,
				DataType = x.DataType,
				DataTypeRefId = x.DataTypeRefId,
				Description = x.Description,
				Type = x.Type,
				Config = x.Config
			});
		VarGroup[] array = await _queryService.FindGroupListAsync(copyTunnelId);
		foreach (VarGroup group in array)
		{
			VarGroup newGroup = await _configService.AddGroupAsync(new VarGroup
			{
				Name = group.Name,
				TunnelId = tunnelId
			});
			IEnumerable<VarTag> source = tags.Where((VarTag x) => x.GroupId == group.Id);
			addTags.AddRange(source.Select((VarTag x) => new VarTag
			{
				GroupId = newGroup.Id,
				TunnelId = tunnelId,
				Name = x.Name,
				DataType = x.DataType,
				DataTypeRefId = x.DataTypeRefId,
				Description = x.Description,
				Type = x.Type,
				Config = x.Config
			}));
		}
		try
		{
			switch (copyConfig.Rule)
			{
			case VarCopyRule.Replace:
				addTags.ForEach((VarTag x) =>
				{
					string name = x.Name;
					x.Name = Regex.Replace(x.Name, copyConfig.OldValue, copyConfig.NewValue);
					if (!Regex.IsMatch(x.Name, "^(?:[一-龥]|[a-zA-Z_])[a-zA-Z0-9_一-龥]*$"))
					{
						throw new Exception($"从{name}生成变量名{x.Name}错误，请输入中文、字母、数字、下划线中的一种或多种，且不能以数字开头");
					}
				});
				break;
			case VarCopyRule.AddPrefix:
				if (!Regex.IsMatch(copyConfig.NewValue, "^(?:[一-龥]|[a-zA-Z_])[a-zA-Z0-9_一-龥]*$"))
				{
					throw new Exception("前缀错误，请输入中文、字母、数字、下划线中的一种或多种，且不能以数字开头");
				}
				addTags.ForEach((VarTag x) =>
				{
					x.Name = copyConfig.NewValue + x.Name;
				});
				break;
			case VarCopyRule.AddSuffix:
				if (!Regex.IsMatch(copyConfig.NewValue, "^[a-zA-Z0-9_一-龥]*$"))
				{
					throw new Exception("后缀错误，请输入中文、字母、数字、下划线中的一种或多种");
				}
				addTags.ForEach((VarTag x) =>
				{
					x.Name += copyConfig.NewValue;
				});
				break;
			}
		}
		catch (Exception ex)
		{
			return (false, "生成变量失败：" + ex.Message);
		}
		if (addTags.Count > 0)
		{
			VarTag[] source2 = await _queryService.FindTagListAsync();
			string[] tagAddNames = addTags.Select((VarTag x) => x.Name).ToArray();
			if ((from x in tagAddNames
				group x by x).Any((IGrouping<string, string> x) => x.Count() > 1) || source2.Any((VarTag p) => Enumerable.Contains(tagAddNames, p.Name.Trim())))
			{
				return (false, "生成变量存在重复变量名");
			}
			await _configService.AddTagsAsync(addTags.ToArray());
		}
		return (true, null);
	}

	/// <summary>
	/// 修改通道
	/// </summary>
	/// <returns></returns>
	[HttpPut("{id}")]
	[ProducesDefaultResponseType(typeof(VarTunnel))]
	public async Task<IActionResult> UpdateTunnel(int id, VarTunnelDto tunnel, [FromServices] ProtocolCache protocolCache)
	{
		VarTunnel dbTunnel = await _queryService.FindTunnelAsync(id);
		if (dbTunnel == null)
		{
			return BadRequest();
		}
		if (dbTunnel.Type != tunnel.Type)
		{
			return BadRequest();
		}
		VarTunnel[] existTunnels = await _queryService.FindTunnelListAsync();
		CheckResult checkResult = tunnel.Check(id, protocolCache, existTunnels);
		if (!checkResult.Result)
		{
			return BadRequest(checkResult.Message);
		}
		dbTunnel.Name = tunnel.Name;
		dbTunnel.Description = tunnel.Description;
		dbTunnel.Config = tunnel.Config;
		VarTunnel result = await _configService.UpdateTunnelAsync(dbTunnel);
		await _runner.ReloadVariableServiceAsync();
		return Ok(result);
	}

	/// <summary>
	/// 删除通道节点
	/// </summary>
	/// <returns></returns>
	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteTunnel(int id, [FromServices] ConfigDbUnitOfWork unitOfWork)
	{
		await unitOfWork.BeginAsync();
		try
		{
			await _configService.DeleteTunnelAsync(id);
			await unitOfWork.CommitAsync();
		}
		catch (Exception)
		{
			await unitOfWork.RollBackAsync();
			throw;
		}
		await _runner.ReloadVariableServiceAsync();
		return Ok();
	}

	/// <summary>
	/// 生成变量类型地址
	/// </summary>
	/// <returns></returns>
	[HttpPost("{id}/reftype/address")]
	public async Task<IActionResult> GetAddress([FromRoute] int id, [FromBody] GenAddressDto addressDto)
	{
		VarTag dbTunnel = await _queryService.FindTagAsync(id);
		if (dbTunnel == null)
		{
			return BadRequest();
		}
		VariableRefTypeContent variableRefTypeContent = ((addressDto.Type < 10000) ? addressDto.TypeContent : (await _queryService.GetVarRefTypeContentAsync(addressDto.Type)));
		VariableRefTypeContent content = variableRefTypeContent;
		if (content == null)
		{
			return BadRequest();
		}
		await GetFullTypeAsync(content);
		int key = id + addressDto.Type * 1000;
		VariableRefTypeTemplate templete = null;
		if (VariableRefTypeTemplateCache.Instance.ContainsKey(key))
		{
			templete = VariableRefTypeTemplateCache.Instance.Get(key);
		}
		VariableRefTypeTemplate original = VariableRefTypeTemplate.ConvertToWithRule(content, templete);
		string text;
		if (dbTunnel.Type == VariableType.IO)
		{
			JsonElement? config = dbTunnel.Config;
			text = ((!config.HasValue) ? null : config.GetValueOrDefault().Deserialize<IOVariableConfig>(VariableConsts.VariableConfigSerializerOptions)?.Address) ?? "";
		}
		else
		{
			text = "";
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = "{}";
		}
		Dictionary<string, string> dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(text);
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
		if (dictionary != null)
		{
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				dictionary2.Add(value: (!int.TryParse(item.Value, out var result)) ? item.Value : ((object)result), key: item.Key);
			}
		}
		VariableRefTypeTempleteAddress value = VariableRefTypeTempleteAddress.ConvertToWithAddress(original, dictionary2);
		return Ok(value);
	}

	private async Task GetFullTypeAsync(VariableRefTypeContent root)
	{
		if (root.Type >= 10000 && (root.Children == null || root.Children.Length == 0))
		{
			VariableRefTypeContent variableRefTypeContent = await _queryService.GetVarRefTypeContentAsync(root.Type);
			if (variableRefTypeContent == null)
			{
				return;
			}
			root.Name = variableRefTypeContent.Name;
			root.Extends = variableRefTypeContent.Extends;
			root.Lengths = variableRefTypeContent.Lengths;
			root.Element = variableRefTypeContent.Element;
			root.Children = variableRefTypeContent.Children;
			if (root.Children != null && root.Children.Length != 0)
			{
				VariableRefTypeContent[] children = root.Children;
				foreach (VariableRefTypeContent root2 in children)
				{
					await GetFullTypeAsync(root2);
				}
			}
		}
		else if (root.Children != null && root.Children.Length != 0)
		{
			VariableRefTypeContent[] children = root.Children;
			foreach (VariableRefTypeContent root3 in children)
			{
				await GetFullTypeAsync(root3);
			}
		}
	}

	/// <summary>
	/// 获取变量类型模板参数
	/// </summary>
	/// <returns></returns>
	[HttpGet("{id}/reftype/{type}/template/params")]
	public async Task<IActionResult> GetAddressParams([FromRoute] int id, [FromRoute] int type)
	{
		VarTag varTag = await _queryService.FindTagAsync(id);
		if (varTag == null)
		{
			return BadRequest();
		}
		if (varTag.Type != VariableType.IO)
		{
			return Ok(Array.Empty<string>());
		}
		return Ok(new[]
		{
			new
			{
				Key = "起始地址",
				Name = "起始地址",
				Default = "0"
			},
			new
			{
				Key = "步长",
				Name = "步长",
				Default = "0"
			},
			new
			{
				Key = "步数",
				Name = "步数",
				Default = "0"
			},
			new
			{
				Key = "前缀",
				Name = "前缀",
				Default = ""
			},
			new
			{
				Key = "标识",
				Name = "标识",
				Default = ""
			}
		});
	}

	/// <summary>
	/// 设置变量类型模板
	/// </summary>
	/// <returns></returns>
	[HttpPut("{id}/reftype/{type}/template")]
	public async Task<IActionResult> SaveAddress([FromRoute] int id, [FromRoute] int type, [FromBody] VariableRefTypeTemplate? template = null, [FromQuery] int? copyFrom = null)
	{
		int key = id + type * 1000;
		if (copyFrom.HasValue && VariableRefTypeTemplateCache.Instance.ContainsKey(type * 1000 + copyFrom.Value))
		{
			VariableRefTypeTemplateCache.Instance.Set(key, VariableRefTypeTemplateCache.Instance.Get(type * 1000 + copyFrom.Value));
		}
		else if (template != null)
		{
			VariableRefTypeTemplateCache.Instance.Set(key, template);
		}
		return Ok();
	}
}
