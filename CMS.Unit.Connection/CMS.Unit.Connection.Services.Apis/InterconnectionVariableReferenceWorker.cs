using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CMS.Framework.DataPipline.DataSourceImpl;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiServiceConfigs;
using CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;
using CMS.Unit.Connection.Models.Enums.Apis;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.Connection.Services.Apis;

public class InterconnectionVariableReferenceWorker : IVariableReferenceWorker
{
	private const string 接口互联 = "接口互联";

	private const string Query参数 = "Query参数";

	private const string Path参数 = "Path参数";

	private const string Body参数 = "Body参数";

	private const string Header参数 = "Header参数";

	private readonly IApiParameterService _apiParameterService;

	private readonly IGlobalParameterService _globalParameterService;

	private readonly IApiServiceConfigService _apiServiceConfigService;

	private readonly IApiConfigService _apiConfigService;

	private readonly IMapper _mapper;

	public InterconnectionVariableReferenceWorker(IApiParameterService apiParameterService, IGlobalParameterService globalParameterService, IApiServiceConfigService apiServiceConfigService, IApiConfigService apiConfigService, IMapper mapper)
	{
		_apiParameterService = apiParameterService ?? throw new ArgumentNullException("apiParameterService");
		_globalParameterService = globalParameterService ?? throw new ArgumentNullException("globalParameterService");
		_apiServiceConfigService = apiServiceConfigService ?? throw new ArgumentNullException("apiServiceConfigService");
		_apiConfigService = apiConfigService ?? throw new ArgumentNullException("apiConfigService");
		_mapper = mapper ?? throw new ArgumentNullException("mapper");
	}

	public string GetModuleName()
	{
		return "接口互联";
	}

	public List<string> GetReferenceTypeList()
	{
		return new List<string> { "Query参数", "Path参数", "Body参数", "Header参数" };
	}

	public async Task<List<VariableReferenceRecord>> FindVariableReference(List<string> variablenNames)
	{
		List<VariableReferenceRecord> result = new List<VariableReferenceRecord>();
		IEnumerable<ApiParameterDto> allParam = await _apiParameterService.GetListAsync().ConfigureAwait(continueOnCapturedContext: false);
		IEnumerable<GlobalParameterDto> allGlobalParam = await _globalParameterService.GetListAsync().ConfigureAwait(continueOnCapturedContext: false);
		IEnumerable<ApiConfigDto> allAPI = await _apiConfigService.GetListAsync().ConfigureAwait(continueOnCapturedContext: false);
		IEnumerable<ApiServiceConfigDto> allAPIService = await _apiServiceConfigService.GetListAsync().ConfigureAwait(continueOnCapturedContext: false);
		variablenNames.ForEach((string variablenName) =>
		{
			IEnumerable<VariableReferenceRecord> collection = allParam.Where((ApiParameterDto p) => TriggerExpressionHelper.ContainsVariable(p.Value, variablenName)).Select((ApiParameterDto p) =>
			{
				ApiConfigDto matchAPI = allAPI.FirstOrDefault((ApiConfigDto x) => x.Id == p.ApiId);
				ApiServiceConfigDto apiServiceConfigDto = allAPIService.FirstOrDefault((ApiServiceConfigDto x) =>
				{
					Guid id = x.Id;
					Guid? guid = matchAPI?.ApiServiceId;
					return id == guid;
				});
				return new VariableReferenceRecord
				{
					ModuleName = "接口互联",
					GroupName = apiServiceConfigDto?.Name,
					Type = GetParamType(p.Position),
					LocationDescription = matchAPI.Name + " - " + p.Name
				};
			});
			IEnumerable<VariableReferenceRecord> collection2 = allGlobalParam.Where((GlobalParameterDto p) => TriggerExpressionHelper.ContainsVariable(p.Value, variablenName)).Select((GlobalParameterDto p) =>
			{
				ApiServiceConfigDto apiServiceConfigDto = allAPIService.FirstOrDefault((ApiServiceConfigDto x) => x.Id == p.ApiServiceId);
				return new VariableReferenceRecord
				{
					ModuleName = "接口互联",
					GroupName = apiServiceConfigDto?.Name,
					Type = GetParamType(p.Position),
					LocationDescription = "全局参数 - " + p.Name
				};
			});
			result.AddRange(collection);
			result.AddRange(collection2);
		});
		return result;
	}

	private string GetParamType(ParameterPosition position)
	{
		return position switch
		{
			ParameterPosition.Header => "Header参数", 
			ParameterPosition.Path => "Path参数", 
			ParameterPosition.Query => "Query参数", 
			ParameterPosition.Body => "Body参数", 
			_ => string.Empty, 
		};
	}

	public async Task RedirectVariableReference(Dictionary<string, string> variablenNamePairs)
	{
		IEnumerable<ApiParameterDto> allParam = await _apiParameterService.GetListAsync().ConfigureAwait(continueOnCapturedContext: false);
		IEnumerable<GlobalParameterDto> allGlobalParam = await _globalParameterService.GetListAsync().ConfigureAwait(continueOnCapturedContext: false);
		List<ApiParameterDto> parameterDtos = new List<ApiParameterDto>();
		List<GlobalParameterDto> apiServiceConfigDtos = new List<GlobalParameterDto>();
		variablenNamePairs.ToList().ForEach((KeyValuePair<string, string> kv) =>
		{
			List<ApiParameterDto> list = allParam.Where((ApiParameterDto p) => TriggerExpressionHelper.ContainsVariable(p.Value, kv.Key)).ToList();
			list.ForEach((ApiParameterDto p) =>
			{
				p.Value = TriggerExpressionHelper.ReplaceVariables(p.Value, kv.Key, kv.Value);
			});
			List<GlobalParameterDto> list2 = allGlobalParam.Where((GlobalParameterDto p) => TriggerExpressionHelper.ContainsVariable(p.Value, kv.Key)).ToList();
			list2.ForEach((GlobalParameterDto p) =>
			{
				p.Value = TriggerExpressionHelper.ReplaceVariables(p.Value, kv.Key, kv.Value);
			});
			parameterDtos.AddRange(list);
			apiServiceConfigDtos.AddRange(list2);
		});
		List<ApiParameterUpdateDto> dtos = _mapper.Map<List<ApiParameterUpdateDto>>(parameterDtos);
		await _apiParameterService.UpdateManyAsync(dtos).ConfigureAwait(continueOnCapturedContext: false);
		List<GlobalParameterUpdateDto> dtos2 = _mapper.Map<List<GlobalParameterUpdateDto>>(allGlobalParam);
		await _globalParameterService.UpdateManyAsync(dtos2).ConfigureAwait(continueOnCapturedContext: false);
	}
}
