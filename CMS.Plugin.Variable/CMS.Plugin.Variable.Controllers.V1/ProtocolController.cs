using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Framework.Variable.Protocol;
using CMS.Framework.Variable.VariableConfig;
using CMS.Plugin.Variable.Models;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Variable.Controllers.V1;

/// <summary>
/// 协议控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/variable/tunnel/io/[controller]")]
[ApiVersion("1.0")]
public class ProtocolController : ControllerBase
{
	/// <summary>
	/// 协议控制器
	/// </summary>
	public ProtocolController()
	{
	}

	/// <summary>
	/// 获取协议参数
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	[ProducesDefaultResponseType(typeof(ProtocolDto))]
	public IActionResult GetProtocol([FromServices] ProtocolCache protocolCache)
	{
		return Ok(ToProtocolDto(protocolCache.Protocols));
	}

	/// <summary>
	/// 获取通用地址配置布局
	/// </summary>
	/// <returns></returns>
	[HttpPost("getaddressconfiglayout")]
	[ProducesDefaultResponseType(typeof(DesignerUIElements))]
	public IActionResult GetAddressConfigLayout([FromServices] ProtocolCache protocolCache, GetAddressConfigLayoutDto dto)
	{
		DesignerUIElements value = (protocolCache.Protocols.FirstOrDefault((ProtocolInfo e) => e.Name == dto.ProtocalName) ?? throw new ArgumentNullException(dto.ProtocalName)).GetProtocalAddressConfig().Generate(dto.Model, dto.DataType, dto.Address, dto.StrLength, dto.PreviousLayout, dto.Filters);
		return Ok(value);
	}

	/// <summary>
	/// 校验地址格式
	/// </summary>
	/// <returns></returns>
	[HttpPost("validateaddress")]
	public IActionResult ValidateAddress([FromServices] ProtocolCache protocolCache, ValidateAddressConfigDto dto)
	{
		if (dto.Layout == null)
		{
			throw new ArgumentNullException("Layout");
		}
		dto.Layout.Restore(dto.Filters).Validate(out string error);
		return Ok(new
		{
			error = error,
			validated = string.IsNullOrEmpty(error),
			address = dto.Layout.GetDisplayAddress(dto.DataType),
			strLength = dto.Layout.FirstOrDefault((DesignerUIElement e) => e.IsStrLength)?.valueRule.defaultValue
		});
	}

	/// <summary>
	/// 批量添加外部变量
	/// </summary>
	/// <returns></returns>
	[HttpPost("io/batchadd")]
	[ProducesDefaultResponseType(typeof(VarBatchAddResponse))]
	public async Task<IActionResult> BatchAdd([FromServices] ProtocolCache protocolCache, [FromServices] IVariableQueryService queryService, VarBatchAddIODto dto)
	{
		ProtocolInfo protocal = protocolCache.Protocols.FirstOrDefault((ProtocolInfo e) => e.Name == dto.ProtocalName);
		if (protocal == null)
		{
			throw new ArgumentNullException(dto.ProtocalName);
		}
		if (dto.Template == null)
		{
			throw new ArgumentNullException("Template");
		}
		if (!dto.Template.Config.HasValue)
		{
			throw new ArgumentNullException("Config");
		}
		VarBatchAddResponse response = new VarBatchAddResponse();
		VarTag[] dbTags = await queryService.FindTagListAsync();
		dto.Process(dbTags, out int maxSort, out HashSet<string> names, out long number, out string leftPart);
		IOVariableConfig iOVariableConfig = dto.Template.Config.Value.Deserialize<IOVariableConfig>(VariableConsts.VariableConfigSerializerOptions);
		IEnumerable<string> source = protocal.GetProtocalAddressConfig().GenerateAddresses(dto.Model, dto.DataType, iOVariableConfig.Address, dto.StrLength, dto.Number);
		string templateJson = JsonSerializer.Serialize(dto.Template);
		response.Tags = source.Select((string e) =>
		{
			VarTagUpdateWithHistoricDTO varTagUpdateWithHistoricDTO = JsonSerializer.Deserialize<VarTagUpdateWithHistoricDTO>(templateJson);
			JsonElement? config = varTagUpdateWithHistoricDTO.Config;
			IOVariableConfig iOVariableConfig2 = (config.HasValue ? config.GetValueOrDefault().Deserialize<IOVariableConfig>(VariableConsts.VariableConfigSerializerOptions) : null);
			iOVariableConfig2.Address = e;
			varTagUpdateWithHistoricDTO.Config = JsonSerializer.SerializeToElement(iOVariableConfig2, VariableConsts.VariableConfigSerializerOptions);
			varTagUpdateWithHistoricDTO.Sort = ++maxSort;
			while (true)
			{
				varTagUpdateWithHistoricDTO.Name = $"{leftPart}{++number}";
				if (!names.Contains(varTagUpdateWithHistoricDTO.Name))
				{
					break;
				}
				response.ConflictTagNames.Add(varTagUpdateWithHistoricDTO.Name);
			}
			return varTagUpdateWithHistoricDTO;
		});
		return Ok(response);
	}

	/// <summary>
	/// 批量添加非外部变量
	/// </summary>
	/// <returns></returns>
	[HttpPost("inner/batchadd")]
	[ProducesDefaultResponseType(typeof(VarBatchAddResponse))]
	public async Task<IActionResult> BatchAdd([FromServices] IVariableQueryService queryService, VarBatchAddDto dto)
	{
		if (dto.Template == null)
		{
			throw new ArgumentNullException("Template");
		}
		if (!dto.Template.Config.HasValue)
		{
			throw new ArgumentNullException("Config");
		}
		VarBatchAddResponse response = new VarBatchAddResponse();
		dto.Process(await queryService.FindTagListAsync(), out int maxSort, out HashSet<string> names, out long number, out string leftPart);
		string templateJson = JsonSerializer.Serialize(dto.Template);
		response.Tags = Enumerable.Range(0, dto.Number).Select((int e) =>
		{
			VarTagUpdateWithHistoricDTO varTagUpdateWithHistoricDTO = JsonSerializer.Deserialize<VarTagUpdateWithHistoricDTO>(templateJson);
			varTagUpdateWithHistoricDTO.Sort = ++maxSort;
			while (true)
			{
				varTagUpdateWithHistoricDTO.Name = $"{leftPart}{++number}";
				if (!names.Contains(varTagUpdateWithHistoricDTO.Name))
				{
					break;
				}
				response.ConflictTagNames.Add(varTagUpdateWithHistoricDTO.Name);
			}
			return varTagUpdateWithHistoricDTO;
		});
		return Ok(response);
	}

	/// <summary>
	/// 批量更新内部变量
	/// </summary>
	/// <returns></returns>
	[HttpPost("inner/batchupdate")]
	[ProducesDefaultResponseType(typeof(List<VarTagUpdateWithHistoricDTO>))]
	public IActionResult BatchUpdate(InnerVarBatchUpdateDto dto)
	{
		return Ok(dto.Process().ClientVariables);
	}

	/// <summary>
	/// 批量更新映射变量
	/// </summary>
	/// <returns></returns>
	[HttpPost("mapping/batchupdate")]
	[ProducesDefaultResponseType(typeof(List<VarTagUpdateWithHistoricDTO>))]
	public IActionResult BatchUpdate(MappingVarBatchUpdateDto dto)
	{
		return Ok(dto.Process().ClientVariables);
	}

	/// <summary>
	/// 批量更新逻辑变量
	/// </summary>
	/// <returns></returns>
	[HttpPost("expression/batchupdate")]
	[ProducesDefaultResponseType(typeof(List<VarTagUpdateWithHistoricDTO>))]
	public IActionResult BatchUpdate(ExpressionVarBatchUpdateDto dto)
	{
		return Ok(dto.Process().ClientVariables);
	}

	/// <summary>
	/// 批量更新外部变量
	/// </summary>
	[HttpPost("io/batchupdate")]
	[ProducesDefaultResponseType(typeof(List<VarTagUpdateWithHistoricDTO>))]
	public IActionResult BatchUpdate([FromServices] ProtocolCache protocolCache, IOVarBatchUpdateDto dto)
	{
		return Ok(dto.SetContext(protocolCache).Process().ClientVariables);
	}

	/// <summary>
	/// 批量更新CMS站点变量
	/// </summary>
	[HttpPost("share/batchupdate")]
	[ProducesDefaultResponseType(typeof(List<VarTagUpdateWithHistoricDTO>))]
	public IActionResult BatchUpdate(ShareVarBatchUpdateDto dto)
	{
		return Ok(dto.Process().ClientVariables);
	}

	private ProtocolDto ToProtocolDto(ProtocolInfo[] protocols)
	{
		ProtocolDto protocolDto = new ProtocolDto();
		List<ProtocolTypeItem> list = (protocolDto.Tree = new List<ProtocolTypeItem>());
		protocolDto.Infos = protocols.ToDictionary((ProtocolInfo x) => x.Key, (ProtocolInfo x) => x);
		foreach (ProtocolInfo protocol in protocols)
		{
			ProtocolTypeItem protocolTypeItem = list.FirstOrDefault((ProtocolTypeItem x) => x.Type == protocol.DeviceType);
			if (protocolTypeItem == null)
			{
				protocolTypeItem = new ProtocolTypeItem();
				protocolTypeItem.Type = protocol.DeviceType;
				list.Add(protocolTypeItem);
			}
			ProtocolSuppiler[] suppilers = protocol.Suppilers;
			foreach (ProtocolSuppiler suppiler in suppilers)
			{
				ProtocolSuppilerItem protocolSuppilerItem = protocolTypeItem.Suppilers.FirstOrDefault((ProtocolSuppilerItem x) => x.Key == suppiler.Key);
				if (protocolSuppilerItem == null)
				{
					protocolSuppilerItem = new ProtocolSuppilerItem();
					protocolSuppilerItem.Name = suppiler.Name;
					protocolSuppilerItem.Key = suppiler.Key;
					protocolTypeItem.Suppilers.Add(protocolSuppilerItem);
				}
				ProtocolSuppilerModel[] models = suppiler.Models;
				foreach (ProtocolSuppilerModel model in models)
				{
					ProtocolModelItem protocolModelItem = protocolSuppilerItem.Models.FirstOrDefault((ProtocolModelItem x) => x.Key == model.Key);
					if (protocolModelItem == null)
					{
						protocolModelItem = new ProtocolModelItem();
						protocolModelItem.Name = model.Name;
						protocolModelItem.Key = model.Key;
						protocolSuppilerItem.Models.Add(protocolModelItem);
					}
					ProtocolItem protocolItem = protocolModelItem.Protocols.FirstOrDefault((ProtocolItem x) => x.Key == protocol.Key);
					if (protocolItem == null)
					{
						protocolItem = new ProtocolItem();
						protocolItem.Name = protocol.Name;
						protocolItem.Key = protocol.Key;
						protocolItem.IsShow = protocol.IsSubProtocal;
						protocolItem.SupportDesc = protocol.SupportDesc;
						protocolItem.Index = $"{suppiler.Key}::{model.Key}::{protocol.Key}";
						protocolModelItem.Protocols.Add(protocolItem);
					}
				}
			}
		}
		return protocolDto;
	}
}
