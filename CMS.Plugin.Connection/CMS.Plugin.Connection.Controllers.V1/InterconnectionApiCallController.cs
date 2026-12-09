using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CMS.Plugin.Interconnection.DTO;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiServiceConfigs;
using CMS.Unit.Connection.Models.Dtos.Apis.Executions;
using CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;
using CMS.Unit.Connection.Models.Entities.Apis;
using CMS.Unit.Connection.Models.Enums.Apis;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Connection.Controllers.V1;

/// <summary>
/// API接口调用控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/InterconnectionAPICall")]
[ApiVersion("1.0")]
public class InterconnectionApiCallController : ControllerBase
{
	private readonly IApiServiceConfigService _apiServiceConfigService;

	private readonly IApiConfigService _apiConfigService;

	private readonly IApiParameterService _apiParameterService;

	private readonly IApiInvokeService _apiInvokeService;

	private readonly IMapper _mapper;

	private readonly IApiInvokedLogQueryService _apiInvokedLogQueryService;

	public InterconnectionApiCallController(IApiServiceConfigService apiServiceConfigService, IApiConfigService apiConfigService, IApiParameterService apiParameterService, IApiInvokeService apiInvokeService, IMapper mapper, IApiInvokedLogQueryService apiInvokedLogQueryService)
	{
		_apiConfigService = apiConfigService ?? throw new ArgumentNullException("apiConfigService");
		_apiServiceConfigService = apiServiceConfigService ?? throw new ArgumentNullException("apiServiceConfigService");
		_apiParameterService = apiParameterService ?? throw new ArgumentNullException("apiParameterService");
		_apiInvokeService = apiInvokeService ?? throw new ArgumentNullException("apiInvokeService");
		_mapper = mapper ?? throw new ArgumentNullException("mapper");
		_apiInvokedLogQueryService = apiInvokedLogQueryService;
	}

	/// <summary>
	/// 调用接口互联服务接口
	/// </summary>
	/// <param name="dto"></param>
	/// <returns></returns>
	[HttpPost]
	[ProducesResponseType(typeof(ClientModeAPIHandleResult), 200)]
	public async Task<IActionResult> Invoke(InvokeRequest dto)
	{
		ApiConfigDto apiCfg = (await _apiConfigService.GetListAsync()).FirstOrDefault((ApiConfigDto p) => p.Id == dto.ApiID);
		if (apiCfg == null)
		{
			return NotFound($"未找到ID为{dto.ApiID}的服务接口");
		}
		if ((await _apiServiceConfigService.GetListAsync()).FirstOrDefault((ApiServiceConfigDto p) => p.Id == apiCfg.ApiServiceId) == null)
		{
			return NotFound($"未找到ID为{apiCfg.ApiServiceId}的服务配置");
		}
		return Ok(await _apiInvokeService.InvokeAsync(dto.ApiID));
	}

	/// <summary>
	/// 调试接口互联服务接口
	/// </summary>
	/// <param name="dto">调试参数</param>
	/// <returns></returns>
	[HttpPost("debug")]
	[ProducesResponseType(typeof(ClientModeAPIHandleResult), 200)]
	public async Task<IActionResult> Debug(ApiDebugDto dto)
	{
		ApiConfigDto apiCfg = (await _apiConfigService.GetListAsync()).FirstOrDefault((ApiConfigDto p) => p.Id == dto.Id);
		if (apiCfg == null)
		{
			return NotFound($"未找到ID为{dto.Id}的服务接口");
		}
		ApiServiceConfigDto apiServiceCfg = (await _apiServiceConfigService.GetListAsync()).FirstOrDefault((ApiServiceConfigDto p) => p.Id == apiCfg.ApiServiceId);
		if (apiServiceCfg == null)
		{
			return NotFound($"未找到ID为{apiCfg.ApiServiceId}的服务配置");
		}
		ApiConfigUpdateDto source = _mapper.Map<ApiConfigUpdateDto>(dto);
		ApiConfig source2 = _mapper.Map<ApiConfig>(source);
		apiCfg = _mapper.Map<ApiConfigDto>(source2);
		ApiParametersAllDto apiParametersAllDto = await _apiParameterService.GetAllByApiAsync(apiCfg.Id);
		apiParametersAllDto.QueryParameters = FromList(dto.QueryParameters, ParameterPosition.Query);
		apiParametersAllDto.PathVariables = FromList(dto.PathVariables, ParameterPosition.Path);
		apiParametersAllDto.RequestHeaders = FromList(dto.RequestHeaders, ParameterPosition.Header);
		apiParametersAllDto.RequestBodyTree = FromTree(dto.RequestBodyTree, ParameterPosition.Body);
		apiParametersAllDto.GlobalParameters = _mapper.Map<IEnumerable<GlobalParameterDto>>(dto.GlobalParameters);
		return Ok(await _apiInvokeService.InvokeAsync(apiServiceCfg, apiCfg, apiParametersAllDto, isDebug: true));
	}

	/// <summary>
	/// 查询调用日志
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpPost("querylog")]
	[ProducesResponseType(typeof(List<ClientModeAPIHandleResult>), 200)]
	public async Task<IActionResult> QueryLog(QueryLogRequest request)
	{
		return Ok(await _apiInvokedLogQueryService.QueryAsync(request.Method, request.IsSuccess, request.GetBeginTimeAsDateTime(), request.GetEndTimeAsDateTime(), request.Keyword));
	}

	private List<ApiParameterDto> FromList(IEnumerable<ApiParameterImportDto>? debugDtos, ParameterPosition position, bool isRequest = true)
	{
		List<ApiParameterDto> list = new List<ApiParameterDto>();
		if (debugDtos == null || !debugDtos.Any())
		{
			return list;
		}
		foreach (ApiParameterImportDto debugDto in debugDtos)
		{
			ApiParameterDto apiParameterDto = _mapper.Map<ApiParameterDto>(debugDto);
			apiParameterDto.Position = position;
			apiParameterDto.Request = isRequest;
			list.Add(apiParameterDto);
		}
		return list;
	}

	private List<ApiParameterTreeNodeDto> FromTree(IEnumerable<ApiParameterDebugDto> debugDtos, ParameterPosition position, bool isRequest = true)
	{
		List<ApiParameterTreeNodeDto> list = new List<ApiParameterTreeNodeDto>();
		if (debugDtos == null || !debugDtos.Any())
		{
			return list;
		}
		foreach (ApiParameterDebugDto debugDto in debugDtos)
		{
			ApiParameterTreeNodeDto apiParameterTreeNodeDto = _mapper.Map<ApiParameterTreeNodeDto>(debugDto);
			apiParameterTreeNodeDto.Position = position;
			apiParameterTreeNodeDto.Request = isRequest;
			apiParameterTreeNodeDto.Children = FromTree(debugDto.Children, position, isRequest);
			list.Add(apiParameterTreeNodeDto);
		}
		return list;
	}
}
