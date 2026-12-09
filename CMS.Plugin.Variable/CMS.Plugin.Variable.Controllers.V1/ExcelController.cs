using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CMS.ConfigDb.UnitOfWork;
using CMS.Framework.Expression.Abstractions;
using CMS.Framework.Variable;
using CMS.Framework.Variable.Protocol;
using CMS.Framework.Variable.TunnelConfig;
using CMS.Plugin.Variable.Models;
using CMS.Plugin.Variable.Models.Excel;
using CMS.Project.Abstractions;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MiniExcelLibs;

namespace CMS.Plugin.Variable.Controllers.V1;

/// <summary>
/// 变量导入
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/variable")]
[ApiVersion("1.0")]
public class ExcelController : ControllerBase
{
	private enum ExecuteResult
	{
		Success,
		Empty,
		Failed
	}

	private const string IOTunnelSheetNameB21 = "IO通道";

	private const string IOTcpTagSheetNameB21 = "IO-TCP变量";

	private const string IOComTagSheetNameB21 = "IO-COM变量";

	private const string IOCncTagSheetNameB21 = "IO-CNC变量";

	private const string MappingTagSheetNameB21 = "内部-IO映射变量";

	private const string IOTunnelSheetName = "外部通道";

	private const string IOTcpTagSheetName = "外部-TCP变量";

	private const string IOComTagSheetName = "外部-COM变量";

	private const string IOCncTagSheetName = "外部-CNC变量";

	private const string ShareTunnelSheetName = "CMS站点通道";

	private const string ShareTagSheetName = "CMS站点变量";

	private const string InnerTunnelSheetName = "内部通道";

	private const string InnerTagSheetName = "内部-内部变量";

	private const string ExpressionTagSheetName = "内部-逻辑变量";

	private const string MappingTagSheetName = "内部-外部映射变量";

	private readonly IProjectServiceRunner _runner;

	private readonly ProtocolCache _protocolCache;

	private readonly IVariableConfigService _configService;

	private readonly IVariableQueryService _queryService;

	private readonly VariableConfigEvents _variableConfigEvents;

	private readonly IExpressionInterpreter _expressionInterpreter;

	private readonly ILogger _logger;

	/// <summary>
	/// 变量导入导出
	/// </summary>
	public ExcelController(IProjectServiceRunner runner, ProtocolCache protocolCache, IVariableConfigService configService, IVariableQueryService queryService, ILogger<ExcelController> logger, VariableConfigEvents variableConfigEvents, IExpressionInterpreter expressionInterpreter)
	{
		_runner = runner;
		_protocolCache = protocolCache;
		_configService = configService;
		_queryService = queryService;
		_logger = logger;
		_variableConfigEvents = variableConfigEvents;
		_expressionInterpreter = expressionInterpreter;
	}

	/// <summary>
	/// 变量导出
	/// </summary>
	/// <param name="requestDto">导出参数</param>
	/// <param name="tunnelRepository"></param>
	/// <param name="tagRepository"></param>
	/// <returns></returns>
	[HttpGet("export")]
	public async Task<IActionResult> Export([FromQuery] VarExportRequestDto requestDto, [FromServices] IVarTunnelRepository tunnelRepository, [FromServices] IVarTagRepository tagRepository)
	{
		VarTunnel targetTunnel = null;
		VarTunnel targetParentTunnel = null;
		VarTunnel[] tunnels;
		VarTag[] tags;
		switch (requestDto.Mode)
		{
		case VarExportImportMode.Total:
			tunnels = (from x in tunnelRepository.AsQueryable()
				where (int)x.Type != 2 && x.ParentId == (int?)null
				orderby x.Sort
				select x).ToArray();
			tags = (from x in tagRepository.AsQueryable()
				where (int)x.Type != 2
				select x).ToArray();
			break;
		case VarExportImportMode.Tunnel:
		case VarExportImportMode.Group:
		{
			if (!requestDto.TargetTunnelId.HasValue)
			{
				return BadRequest();
			}
			targetTunnel = await tunnelRepository.FindAsync(requestDto.TargetTunnelId.Value);
			if (targetTunnel == null || targetTunnel.Type == VariableType.System)
			{
				return BadRequest();
			}
			int[] tunnelIds = (targetTunnel.HasSubTunnel() ? (from x in (from x in tunnelRepository.AsQueryable()
					where x.ParentId == (int?)targetTunnel.Id
					select x).ToList()
				select x.Id).ToArray() : new int[1] { targetTunnel.Id });
			tunnels = new VarTunnel[1] { targetTunnel };
			tags = (from x in tagRepository.AsQueryable()
				where Enumerable.Contains(tunnelIds, x.TunnelId)
				select x).ToArray();
			if (requestDto.Mode == VarExportImportMode.Group)
			{
				tags = tags.Where((VarTag x) => x.GroupId == requestDto.TargetGroupId).ToArray();
			}
			break;
		}
		default:
			throw new NotSupportedException(requestDto.Mode.ToString());
		}
		tags = tags.OrderBy((VarTag x) => x.Sort).ToArray();
		List<VarIOTunnelExcelDto> ioTunnelDtos = new List<VarIOTunnelExcelDto>();
		List<VarIOTcpTagExcelDto> tcpTagDtos = new List<VarIOTcpTagExcelDto>();
		List<VarIOComTagExcelDto> comTagDtos = new List<VarIOComTagExcelDto>();
		List<VarIOCncTagExcelDto> cncTagDtos = new List<VarIOCncTagExcelDto>();
		List<VarShareTunnelExcelDto> shareTunnelDtos = new List<VarShareTunnelExcelDto>();
		List<VarShareTagExcelDto> shareTagDtos = new List<VarShareTagExcelDto>();
		List<VarInnerTunnelExcelDto> innerTunnelDtos = new List<VarInnerTunnelExcelDto>();
		List<VarInnerTagExcelDto> innerTagDtos = new List<VarInnerTagExcelDto>();
		List<VarExpressionTagExcelDto> expressionTagDtos = new List<VarExpressionTagExcelDto>();
		List<VarMappingTagExcelDto> mappingTagDtos = new List<VarMappingTagExcelDto>();
		Dictionary<int, VarGroup> dicGroups = (await _queryService.FindGroupListAsync()).ToDictionary((VarGroup x) => x.Id, (VarGroup x) => x);
		VarTunnel[] array = tunnels;
		foreach (VarTunnel tunnel in array)
		{
			if (tunnel.Type == VariableType.IO)
			{
				switch (tunnel.TypeTag)
				{
				case "TCP":
					ioTunnelDtos.Add(new VarIOTunnelExcelDto(tunnel));
					tcpTagDtos.AddRange(from x in tags
						where x.TunnelId == tunnel.Id
						select new VarIOTcpTagExcelDto(tunnel, x.GroupId.HasValue ? dicGroups[x.GroupId.Value] : null, x));
					break;
				case "COM":
					ioTunnelDtos.Add(new VarIOTunnelExcelDto(tunnel));
					foreach (VarTunnel subTunnel in (from x in tunnelRepository.AsQueryable()
						where x.ParentId == (int?)tunnel.Id
						select x).ToList())
					{
						comTagDtos.AddRange(from x in tags
							where x.TunnelId == subTunnel.Id
							select new VarIOComTagExcelDto(tunnel, subTunnel, x.GroupId.HasValue ? dicGroups[x.GroupId.Value] : null, x));
						subTunnel.Name = tunnel.Name + "_" + subTunnel.Name;
						ioTunnelDtos.Add(new VarIOTunnelExcelDto(subTunnel));
					}
					break;
				case "CNC":
					ioTunnelDtos.Add(new VarIOTunnelExcelDto(tunnel));
					foreach (VarTunnel subTunnel2 in (from x in tunnelRepository.AsQueryable()
						where x.ParentId == (int?)tunnel.Id
						select x).ToList())
					{
						cncTagDtos.AddRange(from x in tags
							where x.TunnelId == subTunnel2.Id
							select new VarIOCncTagExcelDto(tunnel, subTunnel2, x.GroupId.HasValue ? dicGroups[x.GroupId.Value] : null, x));
					}
					break;
				case "SUB":
				{
					VarTunnel varTunnel = await tunnelRepository.FindAsync(tunnel.ParentId);
					targetParentTunnel = varTunnel;
					if (targetParentTunnel == null)
					{
						break;
					}
					if (targetParentTunnel.TypeTag == "COM")
					{
						comTagDtos.AddRange(from x in tags
							where x.TunnelId == tunnel.Id
							select new VarIOComTagExcelDto(targetParentTunnel, tunnel, x.GroupId.HasValue ? dicGroups[x.GroupId.Value] : null, x));
						tunnel.Name = targetParentTunnel.Name + "_" + tunnel.Name;
						ioTunnelDtos.Add(new VarIOTunnelExcelDto(tunnel));
						break;
					}
					if (targetParentTunnel.TypeTag == "CNC")
					{
						cncTagDtos.AddRange(from x in tags
							where x.TunnelId == tunnel.Id
							select new VarIOCncTagExcelDto(targetParentTunnel, tunnel, x.GroupId.HasValue ? dicGroups[x.GroupId.Value] : null, x));
						break;
					}
					throw new NotSupportedException(tunnel.TypeTag);
				}
				}
			}
			else if (tunnel.Type == VariableType.Share)
			{
				shareTunnelDtos.Add(new VarShareTunnelExcelDto(tunnel));
				shareTagDtos.AddRange(from x in tags
					where x.TunnelId == tunnel.Id
					select new VarShareTagExcelDto(tunnel, x.GroupId.HasValue ? dicGroups[x.GroupId.Value] : null, x));
			}
			else
			{
				IEnumerable<VarTag> source = tags.Where((VarTag x) => x.TunnelId == tunnel.Id);
				innerTunnelDtos.Add(new VarInnerTunnelExcelDto(tunnel));
				innerTagDtos.AddRange(from x in source
					where x.Type == VariableType.Inner
					select new VarInnerTagExcelDto(tunnel, x.GroupId.HasValue ? dicGroups[x.GroupId.Value] : null, x));
				expressionTagDtos.AddRange(from x in source
					where x.Type == VariableType.Expression
					select new VarExpressionTagExcelDto(tunnel, x.GroupId.HasValue ? dicGroups[x.GroupId.Value] : null, x));
				mappingTagDtos.AddRange(from x in source
					where x.Type == VariableType.Mapping
					select new VarMappingTagExcelDto(tunnel, x.GroupId.HasValue ? dicGroups[x.GroupId.Value] : null, x));
			}
		}
		Dictionary<string, object> exportExcelDto = GetExportExcelDto(requestDto.Mode, targetTunnel, targetParentTunnel, ioTunnelDtos, tcpTagDtos, comTagDtos, cncTagDtos, shareTunnelDtos, shareTagDtos, innerTunnelDtos, innerTagDtos, mappingTagDtos, expressionTagDtos);
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.SaveAs(exportExcelDto);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
		{
			FileDownloadName = $"Variable_{DateTime.Now:yyyyMMddhhmmss}.xlsx"
		};
	}

	private Dictionary<string, object> GetExportExcelDto(VarExportImportMode mode, VarTunnel? targetTunnel, VarTunnel? targetParentTunnel, List<VarIOTunnelExcelDto> ioTunnelDtos, List<VarIOTcpTagExcelDto> tcpTagDtos, List<VarIOComTagExcelDto> comTagDtos, List<VarIOCncTagExcelDto> cncTagDtos, List<VarShareTunnelExcelDto> shareTunnelDtos, List<VarShareTagExcelDto> shareTagDtos, List<VarInnerTunnelExcelDto> innerTunnelDtos, List<VarInnerTagExcelDto> innerTagDtos, List<VarMappingTagExcelDto> mappingTagDtos, List<VarExpressionTagExcelDto> expressionTagDtos)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (mode == VarExportImportMode.Total)
		{
			dictionary["外部通道"] = ioTunnelDtos;
			dictionary["外部-TCP变量"] = tcpTagDtos;
			dictionary["外部-COM变量"] = comTagDtos;
			dictionary["外部-CNC变量"] = cncTagDtos;
			dictionary["CMS站点通道"] = shareTunnelDtos;
			dictionary["CMS站点变量"] = shareTagDtos;
			dictionary["内部通道"] = innerTunnelDtos;
			dictionary["内部-内部变量"] = innerTagDtos;
			dictionary["内部-外部映射变量"] = mappingTagDtos;
			dictionary["内部-逻辑变量"] = expressionTagDtos;
		}
		else
		{
			if (targetTunnel == null)
			{
				throw new ArgumentNullException("targetTunnel");
			}
			switch (targetTunnel.Type)
			{
			case VariableType.IO:
			{
				if (mode == VarExportImportMode.Tunnel)
				{
					dictionary["外部通道"] = ioTunnelDtos;
				}
				string typeTag = targetTunnel.TypeTag;
				if (typeTag == "SUB" && targetParentTunnel != null)
				{
					typeTag = targetParentTunnel.TypeTag;
				}
				switch (typeTag)
				{
				case "TCP":
					dictionary["外部-TCP变量"] = tcpTagDtos;
					break;
				case "COM":
					dictionary["外部-COM变量"] = comTagDtos;
					break;
				case "CNC":
					dictionary["外部-CNC变量"] = cncTagDtos;
					break;
				}
				break;
			}
			case VariableType.Share:
				if (mode == VarExportImportMode.Tunnel)
				{
					dictionary["CMS站点通道"] = shareTunnelDtos;
				}
				dictionary["CMS站点变量"] = shareTagDtos;
				break;
			case VariableType.Inner:
				if (mode == VarExportImportMode.Tunnel)
				{
					dictionary["内部通道"] = innerTunnelDtos;
				}
				dictionary["内部-内部变量"] = innerTagDtos;
				break;
			case VariableType.Expression:
				if (mode == VarExportImportMode.Tunnel)
				{
					dictionary["内部通道"] = innerTunnelDtos;
				}
				dictionary["内部-逻辑变量"] = expressionTagDtos;
				break;
			case VariableType.Mapping:
				if (mode == VarExportImportMode.Tunnel)
				{
					dictionary["内部通道"] = innerTunnelDtos;
				}
				dictionary["内部-外部映射变量"] = mappingTagDtos;
				break;
			default:
				throw new NotSupportedException(targetTunnel.Type.ToString());
			}
		}
		return dictionary;
	}

	/// <summary>
	/// 变量导入
	/// </summary>
	/// <param name="config">导入配置</param>
	/// <param name="unitOfWork"></param>
	/// <returns></returns>
	[HttpPost("import")]
	public async Task<IActionResult> Import([FromForm] VarImportRequestDto config, [FromServices] ConfigDbUnitOfWork unitOfWork)
	{
		VarTunnel tunnel = null;
		VarGroup group = null;
		if (config.Mode == VarExportImportMode.Tunnel || config.Mode == VarExportImportMode.Group)
		{
			if (!config.TargetTunnelId.HasValue)
			{
				return BadRequest();
			}
			tunnel = await _queryService.FindTunnelAsync(config.TargetTunnelId.Value);
			if (tunnel == null)
			{
				return BadRequest();
			}
		}
		if (config.Mode == VarExportImportMode.Group)
		{
			if (!config.TargetGroupId.HasValue)
			{
				return BadRequest();
			}
			group = await _queryService.FindGroupAsync(config.TargetGroupId.Value);
			if (group == null || group.TunnelId != tunnel.Id)
			{
				return BadRequest();
			}
		}
		if (config.File == null)
		{
			return BadRequest();
		}
		using MemoryStream stream = new MemoryStream();
		await config.File.CopyToAsync(stream);
		stream.Seek(0L, SeekOrigin.Begin);
		await unitOfWork.BeginAsync();
		try
		{
			(ExecuteResult Result, string? Message) result = config.Mode switch
			{
				VarExportImportMode.Total => await ExecuteTotalImport(stream, config.Replace), 
				VarExportImportMode.Tunnel => await ExecuteTunnelImport(stream, config.Replace, tunnel), 
				VarExportImportMode.Group => await ExecuteGroupImport(stream, config.Replace, tunnel, group), 
				_ => throw new NotSupportedException(config.Mode.ToString()), 
			};
			if (result.Result == ExecuteResult.Success)
			{
				await unitOfWork.CommitAsync();
				await _runner.ReloadVariableServiceAsync();
				VarTag[] tags = await _queryService.FindTagListAsync();
				_variableConfigEvents.RaiseOnTagChanged(tags);
				return Ok();
			}
			await unitOfWork.RollBackAsync();
			return BadRequest(new
			{
				code = 400,
				msg = result.Message
			});
		}
		catch (Exception ex)
		{
			await unitOfWork.RollBackAsync();
			_logger.LogError(ex, ex.Message);
			return BadRequest(new
			{
				code = 400,
				msg = ex.Message
			});
		}
	}

	private TDto[] GetDtosFromExcel<TDto>(MemoryStream stream, string sheetName, bool throwIfNotExist = false) where TDto : VarExcelDto, new()
	{
		try
		{
			return (from x in stream.Query<TDto>(sheetName).Select((TDto dto, int index) =>
				{
					dto.RowIndex = index + 1;
					return dto;
				})
				where !x.IsEmpty
				select x).ToArray().ToArray();
		}
		catch (Exception)
		{
			if (throwIfNotExist)
			{
				throw new ArgumentException("表<" + sheetName + ">不存在");
			}
			return Array.Empty<TDto>();
		}
	}

	private VariableType GetVariableTypeFromSheetName(string sheetName)
	{
		switch (sheetName)
		{
		case "外部-TCP变量":
		case "外部-CNC变量":
		case "外部-COM变量":
			return VariableType.IO;
		case "CMS站点变量":
			return VariableType.Share;
		case "内部-内部变量":
			return VariableType.Inner;
		case "内部-外部映射变量":
			return VariableType.Mapping;
		case "内部-逻辑变量":
			return VariableType.Expression;
		default:
			throw new NotSupportedException(sheetName);
		}
	}

	private async Task<(ExecuteResult, string?)> ExecuteTotalImport(MemoryStream stream, bool replace)
	{
		bool hasNew = false;
		Dictionary<string, int> tagIdMap = new Dictionary<string, int>();
		if (replace)
		{
			VarTag[] array = await _queryService.FindTagListAsync();
			foreach (VarTag varTag in array)
			{
				tagIdMap[varTag.Name] = varTag.Id;
			}
			await _configService.ClearAsync();
		}
		VarIOTunnelExcelDto[] ioTunnelDtos = GetDtosFromExcel<VarIOTunnelExcelDto>(stream, "外部通道");
		if (ioTunnelDtos.Length == 0)
		{
			ioTunnelDtos = GetDtosFromExcel<VarIOTunnelExcelDto>(stream, "IO通道");
		}
		VarIOTcpTagExcelDto[] tcpTagDtos = GetDtosFromExcel<VarIOTcpTagExcelDto>(stream, "外部-TCP变量");
		if (tcpTagDtos.Length == 0)
		{
			tcpTagDtos = GetDtosFromExcel<VarIOTcpTagExcelDto>(stream, "IO-TCP变量");
		}
		VarIOComTagExcelDto[] comTagDtos = GetDtosFromExcel<VarIOComTagExcelDto>(stream, "外部-COM变量");
		if (comTagDtos.Length == 0)
		{
			comTagDtos = GetDtosFromExcel<VarIOComTagExcelDto>(stream, "IO-COM变量");
		}
		VarIOCncTagExcelDto[] cncTagDtos = GetDtosFromExcel<VarIOCncTagExcelDto>(stream, "外部-CNC变量");
		if (cncTagDtos.Length == 0)
		{
			cncTagDtos = GetDtosFromExcel<VarIOCncTagExcelDto>(stream, "IO-CNC变量");
		}
		VarShareTunnelExcelDto[] shareTunnelDtos = GetDtosFromExcel<VarShareTunnelExcelDto>(stream, "CMS站点通道");
		VarShareTagExcelDto[] shareTagDtos = GetDtosFromExcel<VarShareTagExcelDto>(stream, "CMS站点变量");
		VarInnerTunnelExcelDto[] innerTunnelDtos = GetDtosFromExcel<VarInnerTunnelExcelDto>(stream, "内部通道");
		VarInnerTagExcelDto[] innerTagDtos = GetDtosFromExcel<VarInnerTagExcelDto>(stream, "内部-内部变量");
		VarMappingTagExcelDto[] mappingTagDtos = GetDtosFromExcel<VarMappingTagExcelDto>(stream, "内部-外部映射变量");
		if (mappingTagDtos.Length == 0)
		{
			mappingTagDtos = GetDtosFromExcel<VarMappingTagExcelDto>(stream, "内部-IO映射变量");
		}
		VarExpressionTagExcelDto[] expressionTagDtos = GetDtosFromExcel<VarExpressionTagExcelDto>(stream, "内部-逻辑变量");
		List<VarTunnel> existTunnels = (await _queryService.FindTunnelListAsync()).ToList();
		Dictionary<string, string?> subTunnelsParameters = new Dictionary<string, string>();
		List<VarTunnel> list = new List<VarTunnel>();
		try
		{
			List<VarTunnel> checkTunnels = existTunnels.ToList();
			IEnumerable<VarIOTunnelExcelDto> dtos = ioTunnelDtos.Where((VarIOTunnelExcelDto x) => !x.IsEmpty && !string.IsNullOrWhiteSpace(x.Protocol) && !string.IsNullOrWhiteSpace(x.Suppiler) && !string.IsNullOrWhiteSpace(x.Model));
			list.AddRange(TryGetEntitiesFromDtos("外部通道", dtos, (VarIOTunnelExcelDto dto) =>
			{
				VarTunnel varTunnel2 = dto.ToEntity(_protocolCache, checkTunnels);
				checkTunnels.Add(varTunnel2);
				return varTunnel2;
			}));
			list.AddRange(TryGetEntitiesFromDtos("CMS站点通道", shareTunnelDtos, (VarShareTunnelExcelDto dto) => dto.ToEntity()));
			list.AddRange(TryGetEntitiesFromDtos("内部通道", innerTunnelDtos, (VarInnerTunnelExcelDto dto) => dto.ToEntity()));
			if ((from x in list
				group x by x.Name).Any((IGrouping<string, VarTunnel> x) => x.Count() > 1))
			{
				throw new ArgumentException("导入通道中存在重复通道名称");
			}
			foreach (VarIOTunnelExcelDto item in ioTunnelDtos.Where((VarIOTunnelExcelDto x) => !x.IsEmpty && string.IsNullOrWhiteSpace(x.Protocol) && string.IsNullOrWhiteSpace(x.Suppiler) && string.IsNullOrWhiteSpace(x.Model)))
			{
				subTunnelsParameters[item.Name] = item.Parameters;
			}
		}
		catch (ArgumentException ex)
		{
			return (ExecuteResult.Failed, ex.Message);
		}
		List<VarTunnel> existSubTunnels = existTunnels.Where((VarTunnel x) => x.ParentId.HasValue).ToList();
		existTunnels = existTunnels.Where((VarTunnel x) => !x.ParentId.HasValue).ToList();
		List<VarTunnel> list2 = new List<VarTunnel>();
		List<VarTunnel> updateTunnels = new List<VarTunnel>();
		foreach (VarTunnel tunnel in list)
		{
			VarTunnel varTunnel = existTunnels.FirstOrDefault((VarTunnel x) => x.Name == tunnel.Name);
			if (varTunnel == null)
			{
				list2.Add(tunnel);
				continue;
			}
			if (varTunnel.Type != tunnel.Type)
			{
				return (ExecuteResult.Failed, "通道名称<" + tunnel.Name + ">已被用于另一类型通道");
			}
			varTunnel.Description = tunnel.Description;
			varTunnel.Config = tunnel.Config;
			updateTunnels.Add(varTunnel);
		}
		if (list2.Count > 0 || updateTunnels.Count > 0)
		{
			foreach (VarTunnel newTunnel in list2)
			{
				List<VarTunnel> list3 = existTunnels;
				list3.Add(await _configService.AddTunnelAsync(newTunnel));
				try
				{
					await TryAddIntervalsToTunnelAsync(newTunnel, from x in ((IEnumerable<VarIOTagExcelDto>)tcpTagDtos).Concat((IEnumerable<VarIOTagExcelDto>)comTagDtos)
						where x.TunnelName == newTunnel.Name
						select x);
				}
				catch (ArgumentException ex2)
				{
					return (ExecuteResult.Failed, ex2.Message);
				}
			}
			foreach (VarTunnel item2 in updateTunnels)
			{
				await _configService.UpdateTunnelAsync(item2);
			}
			hasNew = true;
		}
		List<VarGroup> existGroups = (await _queryService.FindGroupListAsync()).ToList();
		List<VarTag> existTags = (await _queryService.FindTagListAsync()).ToList();
		Dictionary<string, IEnumerable<VarTagExcelDto>> dictionary = new Dictionary<string, IEnumerable<VarTagExcelDto>>
		{
			{ "外部-TCP变量", tcpTagDtos },
			{ "外部-COM变量", comTagDtos },
			{ "外部-CNC变量", cncTagDtos },
			{ "CMS站点变量", shareTagDtos },
			{ "内部-内部变量", innerTagDtos },
			{ "内部-逻辑变量", expressionTagDtos },
			{ "内部-外部映射变量", mappingTagDtos }
		};
		foreach (KeyValuePair<string, IEnumerable<VarTagExcelDto>> item3 in dictionary)
		{
			VarTag[] array2;
			try
			{
				array2 = await TryCheckTagDtosAsync(item3.Key, item3.Value, existTunnels, existSubTunnels, existGroups, existTags, subTunnelsParameters);
			}
			catch (ArgumentException ex3)
			{
				return (ExecuteResult.Failed, ex3.Message);
			}
			List<VarTag> addTags = new List<VarTag>();
			List<VarTag> list4 = new List<VarTag>();
			VarTag[] array = array2;
			foreach (VarTag tag in array)
			{
				VarTag varTag2 = existTags.FirstOrDefault((VarTag x) => x.Name == tag.Name);
				if (varTag2 == null)
				{
					addTags.Add(tag);
					continue;
				}
				if (varTag2.TunnelId != tag.TunnelId)
				{
					return (ExecuteResult.Failed, "变量名称<" + tag.Name + ">已存在另一通道");
				}
				varTag2.GroupId = tag.GroupId;
				varTag2.Description = tag.Description;
				varTag2.DataType = tag.DataType;
				varTag2.Config = tag.Config;
				list4.Add(varTag2);
			}
			foreach (IGrouping<int, VarTag> item4 in from x in list4
				group x by x.TunnelId)
			{
				if (!item4.Any())
				{
					continue;
				}
				int[] array3 = (from x in item4
					select x.Sort into x
					orderby x
					select x).ToArray();
				int num = 0;
				foreach (VarTag item5 in item4)
				{
					item5.Sort = array3[num];
					num++;
				}
			}
			if (addTags.Count <= 0 && list4.Count <= 0)
			{
				continue;
			}
			await _configService.UpdateTagsAsync(list4.ToArray());
			if (!replace)
			{
				await _configService.AddTagsAsync(addTags.ToArray());
			}
			else
			{
				foreach (VarTag item6 in addTags)
				{
					if (tagIdMap.TryGetValue(item6.Name, out var value))
					{
						item6.Id = value;
					}
				}
				VarTag[] array4 = addTags.Where((VarTag x) => x.Id != 0).ToArray();
				if (array4.Length != 0)
				{
					await _configService.AddTagsAsync(array4);
				}
				VarTag[] array5 = addTags.Where((VarTag x) => x.Id == 0).ToArray();
				if (array5.Length != 0)
				{
					await _configService.AddTagsAsync(array5);
				}
			}
			existTags.AddRange(addTags);
			hasNew = true;
		}
		if (!hasNew)
		{
			return (ExecuteResult.Empty, "导入文件中不存在有效数据");
		}
		return (ExecuteResult.Success, null);
	}

	private async Task<(ExecuteResult, string?)> ExecuteTunnelImport(MemoryStream stream, bool replace, VarTunnel targetTunnel)
	{
		bool hasNew = false;
		Dictionary<string, int> tagIdMap = new Dictionary<string, int>();
		if (replace)
		{
			List<VarTunnel> replaceTunnels = new List<VarTunnel> { targetTunnel };
			if (targetTunnel.HasSubTunnel())
			{
				VarTunnel[] collection = (await _queryService.FindTunnelListAsync()).Where((VarTunnel x) => x.ParentId == targetTunnel.Id).ToArray();
				replaceTunnels.AddRange(collection);
			}
			foreach (VarTunnel replaceTunnel in replaceTunnels)
			{
				VarTag[] array = await _queryService.FindTagListAsync(replaceTunnel.Id);
				VarTag[] array2 = array;
				foreach (VarTag varTag in array2)
				{
					tagIdMap[varTag.Name] = varTag.Id;
				}
				await _configService.DeleteTagsAsync(array.Select((VarTag x) => x.Id).ToArray());
				(await _queryService.FindGroupListAsync(replaceTunnel.Id)).ToList().ForEach((VarGroup x) =>
				{
					_configService.DeleteGroupAsync(x.Id);
				});
			}
		}
		try
		{
			switch (targetTunnel.Type)
			{
			case VariableType.IO:
			{
				VarIOTunnelExcelDto[] dtosFromExcel3 = GetDtosFromExcel<VarIOTunnelExcelDto>(stream, "外部通道", throwIfNotExist: true);
				IEnumerable<VarIOTunnelExcelDto> targetTunnelDtos = dtosFromExcel3.Where((VarIOTunnelExcelDto x) => x.Name == targetTunnel.Name);
				if (targetTunnelDtos.Count() > 1)
				{
					throw new ArgumentException("外部通道中存在多个通道名称<" + targetTunnel.Name + ">");
				}
				if (targetTunnelDtos.Count() == 1)
				{
					VarTunnel[] existTunnels = await _queryService.FindTunnelListAsync();
					VarTunnel varTunnel3 = TryGetEntitiesFromDtos("外部通道", targetTunnelDtos, (VarIOTunnelExcelDto dto) => dto.ToEntity(_protocolCache, existTunnels)).First();
					targetTunnel.Description = varTunnel3.Description;
					targetTunnel.Config = varTunnel3.Config;
					await _configService.UpdateTunnelAsync(targetTunnel);
					hasNew = true;
				}
				break;
			}
			case VariableType.Share:
			{
				VarShareTunnelExcelDto[] dtosFromExcel2 = GetDtosFromExcel<VarShareTunnelExcelDto>(stream, "CMS站点通道", throwIfNotExist: true);
				IEnumerable<VarShareTunnelExcelDto> source2 = dtosFromExcel2.Where((VarShareTunnelExcelDto x) => x.Name == targetTunnel.Name);
				if (source2.Count() > 1)
				{
					throw new ArgumentException("CMS站点通道中存在多个通道名称<" + targetTunnel.Name + ">");
				}
				if (source2.Count() == 1)
				{
					VarTunnel varTunnel2 = TryGetEntitiesFromDtos("CMS站点通道", dtosFromExcel2, (VarShareTunnelExcelDto dto) => dto.ToEntity()).First();
					targetTunnel.Description = varTunnel2.Description;
					targetTunnel.Config = varTunnel2.Config;
					await _configService.UpdateTunnelAsync(targetTunnel);
					hasNew = true;
				}
				break;
			}
			case VariableType.Inner:
			case VariableType.Expression:
			case VariableType.Mapping:
			{
				VarInnerTunnelExcelDto[] dtosFromExcel = GetDtosFromExcel<VarInnerTunnelExcelDto>(stream, "内部通道", throwIfNotExist: true);
				IEnumerable<VarInnerTunnelExcelDto> source = dtosFromExcel.Where((VarInnerTunnelExcelDto x) => x.Name == targetTunnel.Name);
				if (source.Count() > 1)
				{
					throw new ArgumentException("内部通道中存在多个通道名称<" + targetTunnel.Name + ">");
				}
				if (source.Count() == 1)
				{
					VarTunnel varTunnel = TryGetEntitiesFromDtos("内部通道", dtosFromExcel, (VarInnerTunnelExcelDto dto) => dto.ToEntity()).First();
					targetTunnel.Description = varTunnel.Description;
					targetTunnel.Config = varTunnel.Config;
					await _configService.UpdateTunnelAsync(targetTunnel);
					hasNew = true;
				}
				break;
			}
			default:
				throw new NotSupportedException(targetTunnel.Type.ToString());
			}
		}
		catch (ArgumentException ex)
		{
			return (ExecuteResult.Failed, ex.Message);
		}
		(ExecuteResult, string) result = await ExecuteGroupImport(stream, replace, targetTunnel, null, tagIdMap);
		if (result.Item1 == ExecuteResult.Failed)
		{
			return result;
		}
		if (!hasNew && result.Item1 == ExecuteResult.Empty)
		{
			return (ExecuteResult.Empty, "导入文件中不存在有效数据");
		}
		return (ExecuteResult.Success, null);
	}

	private async Task<(ExecuteResult, string?)> ExecuteGroupImport(MemoryStream stream, bool replace, VarTunnel targetTunnel, VarGroup? targetGroup, Dictionary<string, int>? tagIdMap = null)
	{
		bool hasNew = false;
		if (tagIdMap == null)
		{
			tagIdMap = new Dictionary<string, int>();
		}
		VarTag[] array2;
		if (replace && targetGroup != null)
		{
			List<VarTunnel> replaceTunnels = new List<VarTunnel> { targetTunnel };
			if (targetTunnel.HasSubTunnel())
			{
				VarTunnel[] collection = (await _queryService.FindTunnelListAsync()).Where((VarTunnel x) => x.ParentId == targetTunnel.Id).ToArray();
				replaceTunnels.AddRange(collection);
			}
			foreach (VarTunnel item in replaceTunnels)
			{
				VarTag[] array = await _queryService.FindTagListAsync(item.Id, targetGroup.Id);
				array2 = array;
				foreach (VarTag varTag in array2)
				{
					tagIdMap[varTag.Name] = varTag.Id;
				}
				await _configService.DeleteTagsAsync(array.Select((VarTag x) => x.Id).ToArray());
			}
		}
		VarTunnel[] existTunnels = new VarTunnel[1] { targetTunnel };
		VarTunnel[] existSubTunnels = (await _queryService.FindTunnelListAsync()).Where((VarTunnel x) => x.ParentId == targetTunnel.Id).ToArray();
		VarGroup[] array3 = ((targetGroup != null) ? new VarGroup[1] { targetGroup } : (await _queryService.FindGroupListAsync(targetTunnel.Id)));
		VarGroup[] existGroups = array3;
		VarTag[] existTags = await _queryService.FindTagListAsync();
		Dictionary<string, string?> subTunnelsParameters = new Dictionary<string, string>();
		foreach (VarIOTunnelExcelDto item2 in from x in GetDtosFromExcel<VarIOTunnelExcelDto>(stream, "外部通道")
			where !x.IsEmpty && string.IsNullOrWhiteSpace(x.Protocol) && string.IsNullOrWhiteSpace(x.Suppiler) && string.IsNullOrWhiteSpace(x.Model)
			select x)
		{
			subTunnelsParameters[item2.Name] = item2.Parameters;
		}
		VarTag[] array4;
		try
		{
			switch (targetTunnel.Type)
			{
			case VariableType.IO:
				switch (targetTunnel.TypeTag)
				{
				case "TCP":
				{
					List<VarIOTcpTagExcelDto> sheetTagDtos7 = (from x in GetDtosFromExcel<VarIOTcpTagExcelDto>(stream, "外部-TCP变量", throwIfNotExist: true)
						where x.TunnelName == targetTunnel.Name && (targetGroup == null || x.GroupName == targetGroup.Name)
						select x).ToList();
					array4 = await TryCheckTagDtosAsync("外部-TCP变量", sheetTagDtos7, existTunnels, null, existGroups, existTags, subTunnelsParameters);
					break;
				}
				case "COM":
				{
					List<VarIOComTagExcelDto> comTagDtos = (from x in GetDtosFromExcel<VarIOComTagExcelDto>(stream, "外部-COM变量", throwIfNotExist: true)
						where x.TunnelName == targetTunnel.Name && (targetGroup == null || x.GroupName == targetGroup.Name)
						select x).ToList();
					List<VarGroup> comGroups = new List<VarGroup>();
					VarTunnel[] array5 = existSubTunnels;
					foreach (VarTunnel varTunnel in array5)
					{
						List<VarGroup> list = comGroups;
						list.AddRange(await _queryService.FindGroupListAsync(varTunnel.Id));
					}
					existGroups = comGroups.ToArray();
					array4 = await TryCheckTagDtosAsync("外部-COM变量", comTagDtos, existTunnels, existSubTunnels, existGroups, existTags, subTunnelsParameters);
					break;
				}
				case "CNC":
				{
					List<VarIOCncTagExcelDto> cncTagDtos = (from x in GetDtosFromExcel<VarIOCncTagExcelDto>(stream, "外部-CNC变量", throwIfNotExist: true)
						where x.TunnelName == targetTunnel.Name && (targetGroup == null || x.GroupName == targetGroup.Name)
						select x).ToList();
					List<VarGroup> cncGroups = new List<VarGroup>();
					VarTunnel[] array5 = existSubTunnels;
					foreach (VarTunnel varTunnel2 in array5)
					{
						List<VarGroup> list = cncGroups;
						list.AddRange(await _queryService.FindGroupListAsync(varTunnel2.Id));
					}
					existGroups = cncGroups.ToArray();
					array4 = await TryCheckTagDtosAsync("外部-CNC变量", cncTagDtos, existTunnels, existSubTunnels, existGroups, existTags, subTunnelsParameters);
					break;
				}
				case "SUB":
				{
					if (!targetTunnel.ParentId.HasValue)
					{
						throw new ArgumentNullException("ParentId");
					}
					VarTunnel parentTunnel = await _queryService.FindTunnelAsync(targetTunnel.ParentId.Value);
					if (parentTunnel == null)
					{
						throw new ArgumentNullException("parentTunnel");
					}
					if (parentTunnel.TypeTag == "COM")
					{
						List<VarIOComTagExcelDto> sheetTagDtos5 = (from x in GetDtosFromExcel<VarIOComTagExcelDto>(stream, "外部-COM变量", throwIfNotExist: true)
							where x.TunnelName == parentTunnel.Name && x.SiteName == targetTunnel.Name && (targetGroup == null || x.GroupName == targetGroup.Name)
							select x).ToList();
						existTunnels = new VarTunnel[1] { parentTunnel };
						existSubTunnels = new VarTunnel[1] { targetTunnel };
						array4 = await TryCheckTagDtosAsync("外部-COM变量", sheetTagDtos5, existTunnels, existSubTunnels, existGroups, existTags, subTunnelsParameters);
						break;
					}
					if (parentTunnel.TypeTag == "CNC")
					{
						List<VarIOCncTagExcelDto> sheetTagDtos6 = (from x in GetDtosFromExcel<VarIOCncTagExcelDto>(stream, "外部-CNC变量", throwIfNotExist: true)
							where x.TunnelName == parentTunnel.Name && x.SubTunnelName == targetTunnel.Name && (targetGroup == null || x.GroupName == targetGroup.Name)
							select x).ToList();
						existTunnels = new VarTunnel[1] { parentTunnel };
						existSubTunnels = new VarTunnel[1] { targetTunnel };
						array4 = await TryCheckTagDtosAsync("外部-CNC变量", sheetTagDtos6, existTunnels, existSubTunnels, existGroups, existTags, subTunnelsParameters);
						break;
					}
					throw new NotSupportedException(parentTunnel.TypeTag);
				}
				default:
					throw new NotSupportedException(targetTunnel.TypeTag);
				}
				break;
			case VariableType.Share:
			{
				List<VarShareTagExcelDto> sheetTagDtos4 = (from x in GetDtosFromExcel<VarShareTagExcelDto>(stream, "CMS站点变量", throwIfNotExist: true)
					where x.TunnelName == targetTunnel.Name && (targetGroup == null || x.GroupName == targetGroup.Name)
					select x).ToList();
				array4 = await TryCheckTagDtosAsync("CMS站点变量", sheetTagDtos4, existTunnels, null, existGroups, existTags, subTunnelsParameters);
				break;
			}
			case VariableType.Inner:
			{
				List<VarInnerTagExcelDto> sheetTagDtos3 = (from x in GetDtosFromExcel<VarInnerTagExcelDto>(stream, "内部-内部变量", throwIfNotExist: true)
					where x.TunnelName == targetTunnel.Name && (targetGroup == null || x.GroupName == targetGroup.Name)
					select x).ToList();
				array4 = await TryCheckTagDtosAsync("内部-内部变量", sheetTagDtos3, existTunnels, null, existGroups, existTags, subTunnelsParameters);
				break;
			}
			case VariableType.Expression:
			{
				List<VarExpressionTagExcelDto> sheetTagDtos2 = (from x in GetDtosFromExcel<VarExpressionTagExcelDto>(stream, "内部-逻辑变量", throwIfNotExist: true)
					where x.TunnelName == targetTunnel.Name && (targetGroup == null || x.GroupName == targetGroup.Name)
					select x).ToList();
				array4 = await TryCheckTagDtosAsync("内部-逻辑变量", sheetTagDtos2, existTunnels, null, existGroups, existTags, subTunnelsParameters);
				break;
			}
			case VariableType.Mapping:
			{
				List<VarMappingTagExcelDto> sheetTagDtos = (from x in GetDtosFromExcel<VarMappingTagExcelDto>(stream, "内部-外部映射变量", throwIfNotExist: true)
					where x.TunnelName == targetTunnel.Name && (targetGroup == null || x.GroupName == targetGroup.Name)
					select x).ToList();
				array4 = await TryCheckTagDtosAsync("内部-外部映射变量", sheetTagDtos, existTunnels, null, existGroups, existTags, subTunnelsParameters);
				break;
			}
			default:
				throw new NotSupportedException(targetTunnel.Type.ToString());
			}
		}
		catch (ArgumentException ex)
		{
			return (ExecuteResult.Failed, ex.Message);
		}
		List<VarTag> addTags = new List<VarTag>();
		List<VarTag> list2 = new List<VarTag>();
		array2 = array4;
		foreach (VarTag tag in array2)
		{
			VarTag varTag2 = existTags.FirstOrDefault((VarTag x) => x.Name == tag.Name);
			if (varTag2 == null)
			{
				addTags.Add(tag);
				continue;
			}
			if (varTag2.TunnelId != tag.TunnelId)
			{
				return (ExecuteResult.Failed, "变量名称<" + tag.Name + ">已存在另一通道");
			}
			if (targetGroup != null && varTag2.GroupId != tag.GroupId)
			{
				return (ExecuteResult.Failed, "变量名称<" + tag.Name + ">已存在另一变量组");
			}
			varTag2.GroupId = tag.GroupId;
			varTag2.Description = tag.Description;
			varTag2.DataType = tag.DataType;
			varTag2.Config = tag.Config;
			list2.Add(varTag2);
		}
		foreach (IGrouping<int, VarTag> item3 in from x in list2
			group x by x.TunnelId)
		{
			if (!item3.Any())
			{
				continue;
			}
			int[] array6 = (from x in item3
				select x.Sort into x
				orderby x
				select x).ToArray();
			int num3 = 0;
			foreach (VarTag item4 in item3)
			{
				item4.Sort = array6[num3];
				num3++;
			}
		}
		if (addTags.Count > 0 || list2.Count > 0)
		{
			await _configService.UpdateTagsAsync(list2.ToArray());
			if (!replace)
			{
				await _configService.AddTagsAsync(addTags.ToArray());
			}
			else
			{
				foreach (VarTag item5 in addTags)
				{
					if (tagIdMap.TryGetValue(item5.Name, out var value))
					{
						item5.Id = value;
					}
				}
				VarTag[] array7 = addTags.Where((VarTag x) => x.Id != 0).ToArray();
				if (array7.Length != 0)
				{
					await _configService.AddTagsAsync(array7);
				}
				VarTag[] array8 = addTags.Where((VarTag x) => x.Id == 0).ToArray();
				if (array8.Length != 0)
				{
					await _configService.AddTagsAsync(array8);
				}
			}
			hasNew = true;
		}
		if (!hasNew)
		{
			return (ExecuteResult.Empty, "导入文件中不存在有效数据");
		}
		return (ExecuteResult.Success, null);
	}

	private async Task<VarTag[]> TryCheckTagDtosAsync<TDto>(string sheetName, IEnumerable<TDto> sheetTagDtos, IEnumerable<VarTunnel> existTunnels, IEnumerable<VarTunnel>? existSubTunnels, IEnumerable<VarGroup> existGroups, IEnumerable<VarTag> existTags, Dictionary<string, string?> subTunnelsParameters) where TDto : VarTagExcelDto
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		Dictionary<string, Dictionary<string, (int, int)>> dictionary2 = new Dictionary<string, Dictionary<string, (int, int)>>();
		Dictionary<string, Dictionary<string, (string, int)>> dictionary3 = new Dictionary<string, Dictionary<string, (string, int)>>();
		Dictionary<string, IOTunnelConfig> dictionary4 = new Dictionary<string, IOTunnelConfig>();
		foreach (TDto sheetTagDto in sheetTagDtos)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(sheetTagDto.TunnelName))
				{
					throw new ArgumentException("通道名称不能为空");
				}
				if (string.IsNullOrWhiteSpace(sheetTagDto.Name))
				{
					throw new ArgumentException("变量名称不能为空");
				}
				if (dictionary.ContainsKey(sheetTagDto.Name))
				{
					throw new ArgumentException($"与第<{dictionary[sheetTagDto.Name]}>行变量名称重复");
				}
				dictionary[sheetTagDto.Name] = sheetTagDto.RowIndex;
				VarIOComTagExcelDto comDto = sheetTagDto as VarIOComTagExcelDto;
				if (comDto != null)
				{
					if (!dictionary2.ContainsKey(comDto.TunnelName))
					{
						dictionary2.Add(comDto.TunnelName, new Dictionary<string, (int, int)>());
					}
					VarTunnel tunnel = existTunnels.First((VarTunnel x) => x.Name == comDto.TunnelName);
					if (!dictionary4.ContainsKey(comDto.TunnelName))
					{
						dictionary4.Add(comDto.TunnelName, tunnel.Config.Value.Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions));
					}
					if (string.IsNullOrEmpty(comDto.SiteName))
					{
						throw new ArgumentException("站点名称不能为空");
					}
					if (string.IsNullOrEmpty(comDto.SiteNum))
					{
						throw new ArgumentException("Addr站号不能为空");
					}
					if (!int.TryParse(comDto.SiteNum, out var result))
					{
						throw new ArgumentException("Addr站号<" + comDto.SiteNum + ">错误");
					}
					ProtocolInfo protocol = _protocolCache.GetProtocol(dictionary4[comDto.TunnelName].Protocol);
					if (!Regex.IsMatch(comDto.SiteNum, protocol.SiteArguments?.Rule ?? string.Empty))
					{
						throw new ArgumentException("Addr站号<" + comDto.SiteNum + ">超出范围，" + (protocol.SiteArguments?.RuleErrorMsg ?? "站号规则为空"));
					}
					if (dictionary2[comDto.TunnelName].ContainsKey(comDto.SiteName))
					{
						(int, int) tuple = dictionary2[comDto.TunnelName][comDto.SiteName];
						if (tuple.Item1 != result)
						{
							throw new ArgumentException($"与第<{tuple.Item2}>行Addr站号不一致");
						}
					}
					else
					{
						foreach (VarTunnel item in existSubTunnels.Where((VarTunnel x) => x.ParentId == tunnel.Id))
						{
							IOSubComTunnelConfig iOSubComTunnelConfig = item.Config.Value.Deserialize<IOSubComTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
							if (iOSubComTunnelConfig != null && iOSubComTunnelConfig.Address.Trim() == comDto.SiteNum.Trim() && item.Name != comDto.SiteName)
							{
								throw new ArgumentException($"Addr站号<{comDto.SiteNum}>已被站点<{item.Name}>使用");
							}
						}
						dictionary2[comDto.TunnelName].Add(comDto.SiteName, (result, comDto.RowIndex));
					}
				}
				VarIOCncTagExcelDto cncDto = sheetTagDto as VarIOCncTagExcelDto;
				if (cncDto == null)
				{
					continue;
				}
				if (!dictionary3.ContainsKey(cncDto.TunnelName))
				{
					dictionary3.Add(cncDto.TunnelName, new Dictionary<string, (string, int)>());
				}
				VarTunnel tunnel2 = existTunnels.First((VarTunnel x) => x.Name == cncDto.TunnelName);
				if (!dictionary4.ContainsKey(cncDto.TunnelName))
				{
					dictionary4.Add(cncDto.TunnelName, tunnel2.Config.Value.Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions));
				}
				if (string.IsNullOrEmpty(cncDto.SubTunnelName))
				{
					throw new ArgumentException("子通道名称不能为空");
				}
				if (string.IsNullOrEmpty(cncDto.SubTunnelType))
				{
					throw new ArgumentException("子通道类型不能为空");
				}
				if (!Enumerable.Contains(_protocolCache.GetProtocol(dictionary4[cncDto.TunnelName].Protocol).CncChannel, cncDto.SubTunnelType))
				{
					throw new ArgumentException("子通道类型<" + cncDto.SubTunnelType + ">错误");
				}
				if (dictionary3[cncDto.TunnelName].ContainsKey(cncDto.SubTunnelName))
				{
					(string, int) tuple2 = dictionary3[cncDto.TunnelName][cncDto.SubTunnelName];
					if (tuple2.Item1 != cncDto.SubTunnelType)
					{
						throw new ArgumentException($"与第<{tuple2.Item2}>行子通道类型不一致");
					}
					continue;
				}
				foreach (VarTunnel item2 in existSubTunnels.Where((VarTunnel x) => x.ParentId == tunnel2.Id))
				{
					IOSubCncTunnelConfig iOSubCncTunnelConfig = item2.Config.Value.Deserialize<IOSubCncTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
					if (iOSubCncTunnelConfig != null && iOSubCncTunnelConfig.CncType == cncDto.SubTunnelType && item2.Name != cncDto.SubTunnelName)
					{
						throw new ArgumentException($"子通道类型<{cncDto.SubTunnelName}>已被子通道<{item2.Name}>使用");
					}
				}
				dictionary3[cncDto.TunnelName].Add(cncDto.SubTunnelName, (cncDto.SubTunnelType, cncDto.RowIndex));
			}
			catch (ArgumentException ex)
			{
				throw new ArgumentException($"表<{sheetName}>第{sheetTagDto.RowIndex}行出现错误：{ex.Message}");
			}
		}
		List<VarTag> tags = new List<VarTag>();
		foreach (IGrouping<string, TDto> tunnelTagDtos in from x in sheetTagDtos
			group x by x.TunnelName)
		{
			VarTunnel varTunnel = existTunnels.FirstOrDefault((VarTunnel x) => x.Name == tunnelTagDtos.Key);
			if (varTunnel == null)
			{
				throw new ArgumentException($"表<{sheetName}>出现错误：通道名称<{tunnelTagDtos.Key}>不存在");
			}
			if (varTunnel.Type != GetVariableTypeFromSheetName(sheetName))
			{
				throw new ArgumentException($"表<{sheetName}>出现错误：通道名称<{tunnelTagDtos.Key}>类型和变量配置不一致");
			}
			if (varTunnel.HasSubTunnel())
			{
				List<VarTag> list = tags;
				list.AddRange(await TryCheckSubTunnelTagDtosAsync(sheetName, varTunnel, existSubTunnels ?? Array.Empty<VarTunnel>(), existGroups, tunnelTagDtos, subTunnelsParameters));
			}
			else
			{
				List<VarTag> list = tags;
				list.AddRange(await TryCheckTunnelTagDtosAsync(sheetName, varTunnel, tunnelTagDtos, existGroups, existTags));
			}
		}
		return tags.ToArray();
	}

	private async Task<VarTag[]> TryCheckTunnelTagDtosAsync<TDto>(string sheetName, VarTunnel tagTunnel, IEnumerable<TDto> tunnelTagDtos, IEnumerable<VarGroup> existGroups, IEnumerable<VarTag> existTags) where TDto : VarTagExcelDto
	{
		List<VarTag> tags = new List<VarTag>();
		foreach (IGrouping<string, TDto> groupTagDtos in from x in tunnelTagDtos
			group x by x.GroupName)
		{
			VarGroup tagGroup = null;
			if (groupTagDtos.Key != null)
			{
				tagGroup = existGroups.FirstOrDefault((VarGroup x) => x.TunnelId == tagTunnel.Id && x.Name == groupTagDtos.Key);
				if (tagGroup == null)
				{
					tagGroup = await _configService.AddGroupAsync(new VarGroup
					{
						TunnelId = tagTunnel.Id,
						Name = groupTagDtos.Key
					});
				}
			}
			switch (tagTunnel.Type)
			{
			case VariableType.IO:
			{
				IOTunnelConfig iOTunnelConfig = tagTunnel.Config.Value.Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
				ProtocolInfo tagTunnelProtocol = _protocolCache.GetProtocol(iOTunnelConfig.Protocol);
				if (tagTunnel.TypeTag != "TCP")
				{
					throw new NotSupportedException(tagTunnel.TypeTag);
				}
				VarInterval[] tagTunnelIntervals = await _queryService.FindIntervalsAsync(tagTunnel.Id);
				List<VarIOTcpTagExcelDto> dtos3 = groupTagDtos.Select((TDto x) => x as VarIOTcpTagExcelDto).ToList();
				tags.AddRange(TryGetEntitiesFromDtos(sheetName, dtos3, (VarIOTcpTagExcelDto dto) => dto.ToEntity(tagTunnel, tagGroup, tagTunnelProtocol, tagTunnelIntervals.Select((VarInterval x) => x.Interval).ToArray())));
				break;
			}
			case VariableType.Share:
			{
				List<VarShareTagExcelDto> dtos5 = groupTagDtos.Select((TDto x) => x as VarShareTagExcelDto).ToList();
				tags.AddRange(TryGetEntitiesFromDtos(sheetName, dtos5, (VarShareTagExcelDto dto) => dto.ToEntity(tagTunnel, tagGroup)));
				break;
			}
			case VariableType.Inner:
			{
				List<VarInnerTagExcelDto> dtos2 = groupTagDtos.Select((TDto x) => x as VarInnerTagExcelDto).ToList();
				tags.AddRange(TryGetEntitiesFromDtos(sheetName, dtos2, (VarInnerTagExcelDto dto) => dto.ToEntity(tagTunnel, tagGroup)));
				break;
			}
			case VariableType.Expression:
			{
				List<VarExpressionTagExcelDto> dtos4 = groupTagDtos.Select((TDto x) => x as VarExpressionTagExcelDto).ToList();
				Dictionary<string, VarTag> existTagsMap = existTags.ToDictionary((VarTag x) => x.Name, (VarTag x) => x);
				tags.AddRange(TryGetEntitiesFromDtos(sheetName, dtos4, (VarExpressionTagExcelDto dto) => dto.ToEntity(tagTunnel, tagGroup, _expressionInterpreter, existTagsMap)));
				break;
			}
			case VariableType.Mapping:
			{
				List<VarMappingTagExcelDto> dtos = groupTagDtos.Select((TDto x) => x as VarMappingTagExcelDto).ToList();
				tags.AddRange(TryGetEntitiesFromDtos(sheetName, dtos, (VarMappingTagExcelDto dto) => dto.ToEntity(tagTunnel, tagGroup, existTags)));
				break;
			}
			default:
				throw new NotSupportedException(tagTunnel.Type.ToString());
			}
		}
		return tags.ToArray();
	}

	private async Task<VarTag[]> TryCheckSubTunnelTagDtosAsync<TDto>(string sheetName, VarTunnel tagTunnel, IEnumerable<VarTunnel> existSubTunnels, IEnumerable<VarGroup> existGroups, IEnumerable<TDto> tunnelTagDtos, Dictionary<string, string?> subTunnelsParameters) where TDto : VarTagExcelDto
	{
		if (tagTunnel.TypeTag != "COM" && tagTunnel.TypeTag != "CNC")
		{
			throw new NotSupportedException(tagTunnel.TypeTag);
		}
		List<VarTag> tags = new List<VarTag>();
		IEnumerable<IGrouping<string, TDto>> enumerable = ((tagTunnel.TypeTag == "COM") ? (from x in tunnelTagDtos
			group x by (x as VarIOComTagExcelDto).SiteName) : (from x in tunnelTagDtos
			group x by (x as VarIOCncTagExcelDto).SubTunnelName));
		IOTunnelConfig iOTunnelConfig = tagTunnel.Config.Value.Deserialize<IOTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
		ProtocolInfo tagTunnelProtocol = _protocolCache.GetProtocol(iOTunnelConfig.Protocol);
		foreach (IGrouping<string, TDto> subTunnelTagDtos in enumerable)
		{
			VarTunnel tagSubTunnel = existSubTunnels.FirstOrDefault((VarTunnel x) => x.Name == subTunnelTagDtos.Key && x.ParentId == tagTunnel.Id);
			JsonElement? jsonElement = null;
			if (tagTunnel.TypeTag == "COM")
			{
				string siteNum = (subTunnelTagDtos.First() as VarIOComTagExcelDto).SiteNum;
				Dictionary<string, string> dictionary = ((subTunnelsParameters.TryGetValue(tagTunnel.Name + "_" + subTunnelTagDtos.Key, out string value) && !string.IsNullOrWhiteSpace(value)) ? JsonSerializer.Deserialize<Dictionary<string, string>>(value) : new Dictionary<string, string>());
				jsonElement = JsonSerializer.Deserialize<JsonElement?>(JsonSerializer.Serialize(new IOSubComTunnelConfig
				{
					Address = siteNum,
					Parameters = (dictionary ?? new Dictionary<string, string>())
				}, VariableConsts.VariableConfigSerializerOptions));
			}
			else if (tagTunnel.TypeTag == "CNC")
			{
				string subTunnelType = (subTunnelTagDtos.First() as VarIOCncTagExcelDto).SubTunnelType;
				jsonElement = JsonSerializer.Deserialize<JsonElement?>(JsonSerializer.Serialize(new IOSubCncTunnelConfig
				{
					CncType = subTunnelType
				}, VariableConsts.VariableConfigSerializerOptions));
			}
			if (tagSubTunnel == null)
			{
				tagSubTunnel = await _configService.AddTunnelAsync(new VarTunnel
				{
					Name = subTunnelTagDtos.Key,
					Type = VariableType.IO,
					TypeTag = "SUB",
					ParentId = tagTunnel.Id,
					Config = jsonElement
				});
				await TryAddIntervalsToTunnelAsync(tagSubTunnel, subTunnelTagDtos.Select((TDto x) => x as VarIOTagExcelDto));
			}
			else
			{
				string text = JsonSerializer.Serialize(tagSubTunnel.Config, VariableConsts.VariableConfigSerializerOptions);
				string value2 = JsonSerializer.Serialize(jsonElement, VariableConsts.VariableConfigSerializerOptions);
				if (!text.Equals(value2))
				{
					tagSubTunnel.Config = jsonElement;
					await _configService.UpdateTunnelAsync(tagSubTunnel);
				}
			}
			VarInterval[] tagTunnelIntervals = await _queryService.FindIntervalsAsync(tagSubTunnel.Id);
			foreach (IGrouping<string, TDto> groupTagDtos in from x in subTunnelTagDtos
				group x by x.GroupName)
			{
				VarGroup tagGroup = null;
				if (groupTagDtos.Key != null)
				{
					tagGroup = existGroups.FirstOrDefault((VarGroup x) => x.TunnelId == tagSubTunnel.Id && x.Name == groupTagDtos.Key);
					if (tagGroup == null)
					{
						tagGroup = await _configService.AddGroupAsync(new VarGroup
						{
							TunnelId = tagSubTunnel.Id,
							Name = groupTagDtos.Key
						});
					}
				}
				List<VarIOTagExcelDto> dtos = groupTagDtos.Select((TDto x) => x as VarIOTagExcelDto).ToList();
				tags.AddRange(TryGetEntitiesFromDtos(sheetName, dtos, (VarIOTagExcelDto dto) => dto.ToEntity(tagSubTunnel, tagGroup, tagTunnelProtocol, tagTunnelIntervals.Select((VarInterval x) => x.Interval).ToArray())));
			}
		}
		return tags.ToArray();
	}

	private IEnumerable<TEntity> TryGetEntitiesFromDtos<TDto, TEntity>(string sheetName, IEnumerable<TDto> dtos, Func<TDto, TEntity> funcToEntity) where TDto : VarExcelDto
	{
		List<TEntity> list = new List<TEntity>();
		foreach (TDto dto in dtos)
		{
			try
			{
				list.Add(funcToEntity(dto));
			}
			catch (ArgumentException ex)
			{
				throw new ArgumentException($"表<{sheetName}>第{dto.RowIndex}行出现错误：{ex.Message}");
			}
		}
		return list;
	}

	private async Task TryAddIntervalsToTunnelAsync(VarTunnel newTunnel, IEnumerable<VarIOTagExcelDto> newTunnelTagDtos)
	{
		if (newTunnel.Type != VariableType.IO || !newTunnel.IsEndTunnel())
		{
			return;
		}
		List<int> list = (from x in newTunnelTagDtos
			where x.Interval != null && int.TryParse(x.Interval, out var _)
			select int.Parse(x.Interval)).Distinct().ToList();
		int[] first = new int[3] { 100, 500, 1000 };
		if (list.Count > 3)
		{
			throw new ArgumentException("通道名称<" + newTunnel.Name + ">采集间隔级别上限3个");
		}
		if (list.Count < 3)
		{
			List<int> list2 = first.Except(list).ToList();
			int count = list.Count;
			for (int num = 0; num < 3 - count; num++)
			{
				list.Add(list2[num]);
			}
		}
		IEnumerable<VarInterval> source = from x in list
			orderby x
			select new VarInterval
			{
				Interval = x,
				Enable = true,
				TunnelId = newTunnel.Id
			};
		await _configService.AddIntervalsAsync(source.ToArray());
	}

	private T? GetNullableValue<T>(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return default;
		}
		Type typeFromHandle = typeof(T);
		if (typeFromHandle.IsGenericType && typeFromHandle.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			try
			{
				return (T)Convert.ChangeType(value, typeFromHandle.GetGenericArguments()[0]);
			}
			catch (Exception)
			{
				return default;
			}
		}
		return (T)Convert.ChangeType(value, typeof(T));
	}
}
