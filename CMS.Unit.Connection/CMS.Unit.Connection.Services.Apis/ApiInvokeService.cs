using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using CMS.Framework.DataPipline;
using CMS.Framework.Exceptions;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiServiceConfigs;
using CMS.Unit.Connection.Models.Dtos.Apis.Executions;
using CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;
using CMS.Unit.Connection.Models.Dtos.Apis.ParameterAttributes;
using CMS.Unit.Connection.Models.Enums.Apis;
using CMS.Unit.Connection.Repository.Abstractions.Apis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Polly;
using Polly.Retry;
using RestSharp;

namespace CMS.Unit.Connection.Services.Apis;

public class ApiInvokeService : IApiInvokeService
{
	private readonly IServiceProvider _serviceProvider;

	private readonly IApiServiceConfigService _apiServiceConfigService;

	private readonly IApiConfigService _apiConfigService;

	private readonly IApiParameterService _apiParameterService;

	private readonly IApiInvokedLogWriter _apiInvokedLogWriter;

	private readonly ILogger<ApiInvokeService> _logger;

	public ApiInvokeService(IApiServiceConfigService apiServiceConfigService, IApiConfigService apiConfigService, IApiParameterService apiParameterService, IServiceProvider serviceProvider, ILogger<ApiInvokeService> logger, IApiInvokedLogWriter apiInvokedLogWriter)
	{
		_serviceProvider = serviceProvider;
		_logger = logger;
		_apiInvokedLogWriter = apiInvokedLogWriter;
		_apiServiceConfigService = apiServiceConfigService;
		_apiConfigService = apiConfigService;
		_apiParameterService = apiParameterService;
	}

	public async Task<ClientModeAPIHandleResult> InvokeAsync(ApiServiceConfigDto serviceCfg, ApiConfigDto apiCfg, ApiParametersAllDto paramCfgs, bool isDebug = false, IParameterValueResolver? parameterValueResolver = null)
	{
		if (parameterValueResolver == null)
		{
			parameterValueResolver = _serviceProvider.GetRequiredService<VariableParameterValueResolver>();
		}
		RestClient restClient = CreateRestClient(serviceCfg);
		RetryPolicy<RetryResult<RestResponse>> retryPolicy = CreateRetryPolicy(serviceCfg, apiCfg);
		RestRequest request = await GenerateRequest(apiCfg, paramCfgs, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
		ClientModeAPIHandleResult result = CreateResult(serviceCfg, apiCfg);
		result.Url = request.Resource;
		RetryResult<RestResponse> retryResult = null;
		try
		{
			retryPolicy.Execute(() =>
			{
				RestResponse restResponse = restClient.Execute(request);
				retryResult = new RetryResult<RestResponse>
				{
					Source = restResponse,
					Result = ((!restResponse.IsSuccessful) ? RetryResultType.False : RetryResultType.True)
				};
				if (retryResult.Result != RetryResultType.True)
				{
					_logger.LogError($"{serviceCfg.Name}-{apiCfg.Name} 接口请求失败 respond:{restResponse.ToJsonString()}");
				}
				return retryResult;
			});
		}
		catch (OperationCanceledException exception)
		{
			_logger.LogError(exception, serviceCfg.Name + "-" + apiCfg.Name + " 接口请求发生异常");
			result = UpdateResult(result, retryResult?.Source);
			result.IsSuccess = false;
			result.NetworkError = true;
			_apiInvokedLogWriter.Insert(result);
			return result;
		}
		result = UpdateResult(result, retryResult?.Source);
		if (retryResult.Result != RetryResultType.True)
		{
			result.IsSuccess = false;
			_apiInvokedLogWriter.Insert(result);
			return result;
		}
		IDictionary<string, object> dictionary = null;
		try
		{
			dictionary = ResolveResponse(retryResult, apiCfg);
		}
		catch (Exception exception2)
		{
			_logger.LogError(exception2, serviceCfg.Name + "-" + apiCfg.Name + " 解析响应数据发生异常");
		}
		if (dictionary == null || dictionary.Count == 0)
		{
			result.IsSuccess = true;
			_apiInvokedLogWriter.Insert(result);
			return result;
		}
		Dictionary<string, string> dictionary2 = (from p in ExpandParamTree(paramCfgs.ResponseBodyTree)
			where !string.IsNullOrEmpty(p.Value)
			group p by p.Value).ToDictionary((IGrouping<string, ApiParameterTreeNodeDto> p) => p.Key, (IGrouping<string, ApiParameterTreeNodeDto> p) => p.First().TreePath);
		Dictionary<string, object?> variableValueMap = new Dictionary<string, object>();
		foreach (KeyValuePair<string, string> item in dictionary2)
		{
			if (dictionary.TryGetValue(item.Value, out var value))
			{
				variableValueMap.Add(item.Key, value);
			}
		}
		if (variableValueMap.Count > 0)
		{
			ClientModeAPIHandleResult clientModeAPIHandleResult = result;
			clientModeAPIHandleResult.WriteResult = await parameterValueResolver.RecordResponseAndReturnWriteResultAsync(variableValueMap).ConfigureAwait(continueOnCapturedContext: false);
		}
		result.IsSuccess = true;
		result.WrittenVariables = variableValueMap;
		_apiInvokedLogWriter.Insert(result);
		return result;
	}

	private ClientModeAPIHandleResult CreateResult(ApiServiceConfigDto serviceCfg, ApiConfigDto apiCfg)
	{
		return new ClientModeAPIHandleResult
		{
			RequestTime = DateTime.Now,
			ServiceName = serviceCfg.Name,
			ServiceId = serviceCfg.Id,
			InterfaceName = apiCfg.Name,
			InterfaceId = apiCfg.Id,
			Method = apiCfg.Method.ToString(),
			Url = serviceCfg.Url + apiCfg.Url,
			RequestContentType = apiCfg.RequestContentType
		};
	}

	private ClientModeAPIHandleResult UpdateResult(ClientModeAPIHandleResult result, RestResponse? response)
	{
		result.ResponseTime = DateTime.Now;
		if (response == null)
		{
			result.IsSuccess = false;
			return result;
		}
		result.RequestHeaders = (from p in response.Request.Parameters
			where p.Type == ParameterType.HttpHeader
			group p by p.Name).ToDictionary((IGrouping<string, Parameter> p) => p.Key, (IGrouping<string, Parameter> p) => p.Last().Value);
		result.RequestContentType = (result.RequestHeaders.TryGetValue("Content-Type", out object value) ? value.ToString() : string.Empty);
		Parameter parameter = response.Request.Parameters.FirstOrDefault((Parameter p) => p.Type == ParameterType.RequestBody);
		if (parameter != null && parameter.Value is Dictionary<string, object> obj)
		{
			result.RequestBody = obj.ToJsonString();
		}
		else if (response.Request.Parameters.Any((Parameter p) => p.Type == ParameterType.RequestBody && string.IsNullOrEmpty(p.Name)))
		{
			result.RequestBody = response.Request.Parameters.First((Parameter p) => p.Type == ParameterType.RequestBody && string.IsNullOrEmpty(p.Name)).Value?.ToString() ?? string.Empty;
		}
		else
		{
			result.RequestBody = (from p in response.Request.Parameters
				where p.Type == ParameterType.RequestBody || p.Type == ParameterType.GetOrPost
				group p by p.Name).ToDictionary((IGrouping<string, Parameter> p) => p.Key, (IGrouping<string, Parameter> p) => p.First().Value).ToJsonString();
		}
		result.ErrorMessage = response.ErrorMessage ?? string.Empty;
		result.Url = response.ResponseUri?.ToString() ?? result.Url;
		result.StatusCode = (int)response.StatusCode;
		result.ResponseHeaders = response.Headers?.GroupBy((HeaderParameter p) => p.Name).ToDictionary((IGrouping<string, HeaderParameter> p) => p.Key, (IGrouping<string, HeaderParameter> p) => p.First().Value);
		result.ResponseContentType = response.ContentType ?? string.Empty;
		result.ResponseBody = response.Content ?? string.Empty;
		result.ResponseBytesLength = response.RawBytes?.Length ?? 0;
		return result;
	}

	public async Task<ClientModeAPIHandleResult> InvokeAsync(Guid apiId, IParameterValueResolver? parameterValueResolver = null)
	{
		ApiConfigDto apiCfg = (await _apiConfigService.GetListAsync().ConfigureAwait(continueOnCapturedContext: false)).FirstOrDefault((ApiConfigDto p) => p.Id == apiId);
		if (apiCfg == null)
		{
			throw new CMSArgumentException($"未找到ID为{apiId}的服务接口");
		}
		ApiServiceConfigDto serviceCfg = (await _apiServiceConfigService.GetListAsync().ConfigureAwait(continueOnCapturedContext: false)).FirstOrDefault((ApiServiceConfigDto p) => p.Id == apiCfg.ApiServiceId);
		if (serviceCfg == null)
		{
			throw new CMSArgumentException($"未找到ID为{apiCfg.ApiServiceId}的服务配置");
		}
		ApiParametersAllDto paramCfgs = await _apiParameterService.GetAllByApiAsync(apiCfg.Id).ConfigureAwait(continueOnCapturedContext: false);
		return await InvokeAsync(serviceCfg, apiCfg, paramCfgs, isDebug: false, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
	}

	private IDictionary<string, object?>? ResolveResponse(RetryResult<RestResponse> retryResult, ApiConfigDto apiCfg)
	{
		string content = retryResult.Source.Content;
		if (apiCfg.ResponseContentType?.ToLower() == "application/json")
		{
			return ParseJsonToPathValueDictionary(content);
		}
		if (apiCfg.ResponseContentType?.ToLower() == "application/xml")
		{
			return ParseXmlToPathValueDictionary(content);
		}
		return null;
	}

	private RestClient CreateRestClient(ApiServiceConfigDto serviceCfg)
	{
		return new RestClient(new RestClientOptions(new Uri(serviceCfg.Url))
		{
			MaxTimeout = (int)TimeSpan.FromSeconds(serviceCfg.TimeoutDuration).TotalMilliseconds
		});
	}

	private RetryPolicy<RetryResult<RestResponse>> CreateRetryPolicy(ApiServiceConfigDto serviceCfg, ApiConfigDto apiCfg)
	{
		return Policy.HandleResult((RetryResult<RestResponse> r) => r.Result == RetryResultType.False).WaitAndRetry(serviceCfg.RetryCount, (int _) => TimeSpan.FromMilliseconds(100.0), (DelegateResult<RetryResult<RestResponse>> _, TimeSpan waitTime) =>
		{
			string value = DateTime.Now.Add(waitTime).ToString("yyyy-MM-dd HH:mm:ss");
			_logger.LogInformation($"{serviceCfg.Name} {apiCfg.Name} 接口请求失败，下一次重试将在{value}执行");
		});
	}

	private async Task<RestRequest> GenerateRequest(ApiConfigDto apiCfg, ApiParametersAllDto paramCfgs, IParameterValueResolver parameterValueResolver)
	{
		RestRequest request = ((string.IsNullOrEmpty(apiCfg.Url) || !(apiCfg.Url != "/")) ? new RestRequest() : new RestRequest(apiCfg.Url));
		request.Method = GetMethod(apiCfg.Method);
		foreach (GlobalParameterDto p in paramCfgs.GlobalParameters.Where((GlobalParameterDto globalParameterDto) => globalParameterDto.Enabled))
		{
			if (p.Position == ParameterPosition.Header)
			{
				if (!paramCfgs.RequestHeaders.Any((ApiParameterDto header) => p.Name.Equals(header.Name, StringComparison.InvariantCultureIgnoreCase) && !header.Disabled))
				{
					await AddHeaderParam(request, p, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			else if (p.Position == ParameterPosition.Query)
			{
				if (!paramCfgs.QueryParameters.Any((ApiParameterDto param) => p.Name.Equals(param.Name, StringComparison.InvariantCultureIgnoreCase) && !param.Disabled))
				{
					await AddQueryParam(request, p, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			else if (p.Position == ParameterPosition.Path && !paramCfgs.PathVariables.Any((ApiParameterDto param) => p.Name.Equals(param.Name, StringComparison.InvariantCultureIgnoreCase) && !param.Disabled))
			{
				await AddPathParam(request, p, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		foreach (ApiParameterDto item in paramCfgs.RequestHeaders.Where((ApiParameterDto apiParameterDto) => !apiParameterDto.Disabled))
		{
			await AddHeaderParam(request, item, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
		}
		foreach (ApiParameterDto item2 in paramCfgs.QueryParameters.Where((ApiParameterDto apiParameterDto) => !apiParameterDto.Disabled))
		{
			await AddQueryParam(request, item2, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
		}
		foreach (ApiParameterDto item3 in paramCfgs.PathVariables.Where((ApiParameterDto apiParameterDto) => !apiParameterDto.Disabled))
		{
			await AddPathParam(request, item3, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
		}
		await FillBodyParameters(request, apiCfg, paramCfgs, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
		return request;
	}

	private Method GetMethod(HttpMethod method)
	{
		return method switch
		{
			HttpMethod.Get => Method.Get, 
			HttpMethod.Post => Method.Post, 
			HttpMethod.Put => Method.Put, 
			HttpMethod.Delete => Method.Delete, 
			_ => throw new NotSupportedException($"不支持的HttpMethod：{method}"), 
		};
	}

	private async Task AddHeaderParam(RestRequest request, ParameterBaseDto p, IParameterValueResolver parameterValueResolver)
	{
		if (!string.IsNullOrEmpty(p.Value))
		{
			object obj = await parameterValueResolver.ResolveRequestAsync(p.Value).ConfigureAwait(continueOnCapturedContext: false);
			if (obj != null)
			{
				request.AddHeader(p.Name, obj.ToString());
			}
		}
	}

	private async Task AddQueryParam(RestRequest request, ParameterBaseDto p, IParameterValueResolver parameterValueResolver)
	{
		if (!string.IsNullOrEmpty(p.Value))
		{
			object obj = await parameterValueResolver.ResolveRequestAsync(p.Value).ConfigureAwait(continueOnCapturedContext: false);
			if (obj != null)
			{
				request.AddQueryParameter(p.Name, obj.ToString());
			}
		}
	}

	private async Task AddPathParam(RestRequest request, ParameterBaseDto p, IParameterValueResolver parameterValueResolver)
	{
		if (!string.IsNullOrEmpty(p.Value))
		{
			object obj = await parameterValueResolver.ResolveRequestAsync(p.Value).ConfigureAwait(continueOnCapturedContext: false);
			if (obj != null)
			{
				request.AddUrlSegment(p.Name, obj.ToString());
			}
		}
	}

	private async Task FillBodyParameters(RestRequest request, ApiConfigDto apiCfg, ApiParametersAllDto paramCfgs, IParameterValueResolver parameterValueResolver)
	{
		if (string.IsNullOrEmpty(apiCfg.RequestContentType))
		{
			return;
		}
		switch (apiCfg.RequestContentType.ToLower())
		{
		case "application/x-www-form-urlencoded":
			(await FillBodyParameters(paramCfgs, includeGlobal: true, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false)).Where((KeyValuePair<string, object> kv) => kv.Value != null).ToList().ForEach((KeyValuePair<string, object> kv) =>
			{
				request.AddParameter(kv.Key, kv.Value.ToString(), ParameterType.GetOrPost);
			});
			break;
		case "multipart/form-data":
			request.AlwaysMultipartFormData = true;
			(await FillBodyParameters(paramCfgs, includeGlobal: true, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false)).Where((KeyValuePair<string, object> kv) => kv.Value != null).ToList().ForEach((KeyValuePair<string, object> kv) =>
			{
				request.AddParameter(kv.Key, kv.Value.ToString(), ParameterType.GetOrPost);
			});
			break;
		case "application/json":
		{
			IDictionary<string, object> dictionary3 = await FillBodyParameters(paramCfgs, includeGlobal: false, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
			if (dictionary3.Any())
			{
				request.AddJsonBody(dictionary3.Values.First().ToJsonString());
			}
			break;
		}
		case "text/plain":
		{
			IDictionary<string, object> dictionary2 = await FillBodyParameters(paramCfgs, includeGlobal: false, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
			if (dictionary2.Any())
			{
				string value = dictionary2.Values.FirstOrDefault()?.ToString() ?? string.Empty;
				request.AddParameter("text/plain", value, ParameterType.RequestBody);
			}
			break;
		}
		case "application/xml":
		{
			IDictionary<string, object> dictionary = await FillBodyParameters(paramCfgs, includeGlobal: false, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
			if (dictionary.Any())
			{
				List<string> attributesNameList = (from p in (from p in ExpandParamTree(paramCfgs.RequestBodyTree)
						where p.AttributesEnabled
						select p).SelectMany((ApiParameterTreeNodeDto p) => p.Attributes)
					select p.Name).ToList();
				Dictionary<string, string> rootAttributes = GetRootAttributes(dictionary);
				string text = ToXml(dictionary, attributesNameList, rootAttributes);
				text = "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + text;
				request.AddXmlBody(text);
			}
			break;
		}
		default:
			throw new NotSupportedException("不支持的RequestContentType:" + apiCfg.RequestContentType);
		}
	}

	private async Task<IDictionary<string, object?>> FillBodyParameters(ApiParametersAllDto paramCfgs, bool includeGlobal, IParameterValueResolver parameterValueResolver)
	{
		Dictionary<string, object?> result = new Dictionary<string, object>();
		if (includeGlobal)
		{
			foreach (GlobalParameterDto globalParameter in paramCfgs.GlobalParameters)
			{
				if (globalParameter.Enabled && globalParameter.Position == ParameterPosition.Body)
				{
					await FillBodyParameterValue(result, globalParameter, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
		}
		await FillBodyParameters(paramCfgs.RequestBodyTree.ToList(), result, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
		return result;
	}

	private async Task FillBodyParameters(List<ApiParameterTreeNodeDto> bodyTree, Dictionary<string, object?> bodyObject, IParameterValueResolver parameterValueResolver)
	{
		foreach (ApiParameterTreeNodeDto p in bodyTree)
		{
			if (p.Name == "ITEMS")
			{
				await FillBodyParameters(p.Children.ToList(), bodyObject, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
			}
			else if (p.DataType == "object")
			{
				Dictionary<string, object?> childrenValueObject = new Dictionary<string, object>();
				bodyObject[p.Name] = childrenValueObject;
				await FillBodyParameters(p.Children.ToList(), childrenValueObject, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
				if (!p.AttributesEnabled)
				{
					continue;
				}
				foreach (ParameterAttributeDto attribute in p.Attributes)
				{
					await FillBodyParameterValue(childrenValueObject, attribute, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			else if (p.DataType == "array" && p.Children.First().DataType == "object")
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				bodyObject[p.Name] = new List<Dictionary<string, object>> { dictionary };
				await FillBodyParameters(p.Children.ToList(), dictionary, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
			}
			else if (!(p.DataType == "array") || (!(p.Children.First().DataType == "string") && !(p.Children.First().DataType == "int") && !(p.Children.First().DataType == "float") && !(p.Children.First().DataType == "boolean")))
			{
				await FillBodyParameterValue(bodyObject, p, parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				List<object> list = new List<object>();
				bodyObject[p.Name] = list;
				await FillBodyParameterValue(list, p.Children.First(), parameterValueResolver).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	private async Task FillBodyParameterValue(Dictionary<string, object?> bodyObject, ParameterAttributeDto p, IParameterValueResolver parameterValueResolver)
	{
		string value = p.Value;
		if (!string.IsNullOrEmpty(value))
		{
			object obj = await parameterValueResolver.ResolveRequestAsync(value).ConfigureAwait(continueOnCapturedContext: false);
			if (obj != null)
			{
				bodyObject[p.Name] = obj;
			}
		}
	}

	private async Task FillBodyParameterValue(List<object> bodyObject, ApiParameterTreeNodeDto p, IParameterValueResolver parameterValueResolver)
	{
		string value = p.Value;
		if (!string.IsNullOrEmpty(value))
		{
			object obj = await parameterValueResolver.ResolveRequestAsync(value).ConfigureAwait(continueOnCapturedContext: false);
			if (obj != null)
			{
				bodyObject.Add(ConvertValue(obj, p.DataType));
			}
		}
	}

	private async Task FillBodyParameterValue(Dictionary<string, object?> bodyObject, ParameterBaseDto p, IParameterValueResolver parameterValueResolver)
	{
		object obj = null;
		string value = p.Value;
		if (!string.IsNullOrEmpty(value))
		{
			obj = await parameterValueResolver.ResolveRequestAsync(value).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (obj != null || p.Required)
		{
			bodyObject[p.Name] = ConvertValue(obj, p.DataType);
		}
	}

	private Dictionary<string, string> GetRootAttributes(IDictionary<string, object?> bodyObject4)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (bodyObject4.Count == 0)
		{
			return dictionary;
		}
		if (bodyObject4.First().Value is Dictionary<string, object> dictionary2)
		{
			foreach (KeyValuePair<string, object> item in dictionary2)
			{
				if (item.Key.StartsWith("xmlns:"))
				{
					dictionary.Add(item.Key, item.Value.ToString());
				}
			}
		}
		return dictionary;
	}

	private string ToXml(IDictionary<string, object?> bodyObject, List<string> attributesNameList, Dictionary<string, string> rootAttributes)
	{
		KeyValuePair<string, object> keyValuePair = bodyObject.First();
		XmlDocument doc = new XmlDocument();
		string[] array = keyValuePair.Key.Split(':');
		XmlElement element;
		if (array.Length > 1)
		{
			string text = null;
			if (keyValuePair.Value is Dictionary<string, object> dictionary)
			{
				foreach (KeyValuePair<string, object> item in dictionary)
				{
					if (item.Key.StartsWith("xmlns"))
					{
						text = item.Value.ToString();
						break;
					}
				}
			}
			if (text == null)
			{
				string key = "xmlns:" + array[0];
				if (rootAttributes.TryGetValue(key, out string value))
				{
					text = value;
				}
			}
			element = doc.CreateElement(array[0], array[1], text);
		}
		else
		{
			element = doc.CreateElement(keyValuePair.Key);
		}
		if (keyValuePair.Value is Dictionary<string, object> dictionary2)
		{
			foreach (KeyValuePair<string, object> item2 in dictionary2)
			{
				if (attributesNameList.Contains(item2.Key))
				{
					element.SetAttribute(item2.Key, item2.Value?.ToString() ?? string.Empty);
					continue;
				}
				string innerXml = ToXml(new Dictionary<string, object> { { item2.Key, item2.Value } }, attributesNameList, rootAttributes);
				XmlDocumentFragment xmlDocumentFragment = doc.CreateDocumentFragment();
				xmlDocumentFragment.InnerXml = innerXml;
				element.AppendChild(xmlDocumentFragment);
			}
		}
		else if (keyValuePair.Value is List<Dictionary<string, object>> list)
		{
			foreach (Dictionary<string, object> item3 in list)
			{
				foreach (KeyValuePair<string, object> item4 in item3)
				{
					if (attributesNameList.Contains(item4.Key))
					{
						element.SetAttribute(item4.Key, item4.Value?.ToString() ?? string.Empty);
						continue;
					}
					string innerXml2 = ToXml(new Dictionary<string, object> { { item4.Key, item4.Value } }, attributesNameList, rootAttributes);
					XmlDocumentFragment xmlDocumentFragment2 = doc.CreateDocumentFragment();
					xmlDocumentFragment2.InnerXml = innerXml2;
					element.AppendChild(xmlDocumentFragment2);
				}
			}
		}
		else if (keyValuePair.Value is List<object> list2)
		{
			list2.ForEach((object listItem) =>
			{
				XmlDocumentFragment xmlDocumentFragment3 = doc.CreateDocumentFragment();
				xmlDocumentFragment3.InnerXml = listItem.ToString() ?? string.Empty;
				element.AppendChild(xmlDocumentFragment3);
			});
		}
		else
		{
			string value2 = keyValuePair.Value?.ToString() ?? string.Empty;
			if (IsCDataValue(value2, out string content))
			{
				XmlCDataSection newChild = doc.CreateCDataSection(content);
				element.AppendChild(newChild);
			}
			else
			{
				element.InnerText = keyValuePair.Value?.ToString() ?? string.Empty;
			}
		}
		doc.AppendChild(element);
		return doc.OuterXml;
	}

	private bool IsCDataValue(string? value, out string? content)
	{
		content = null;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string text = value.Trim();
		int num;
		if (text.StartsWith("<![CDATA["))
		{
			num = (text.EndsWith("]]>") ? 1 : 0);
			if (num != 0)
			{
				content = text.Substring(9, text.Length - 12);
			}
		}
		else
		{
			num = 0;
		}
		return (byte)num != 0;
	}

	private List<ApiParameterTreeNodeDto> ExpandParamTree(IEnumerable<ApiParameterTreeNodeDto> treeRoots, string parentPath = "")
	{
		List<ApiParameterTreeNodeDto> list = new List<ApiParameterTreeNodeDto>();
		foreach (ApiParameterTreeNodeDto treeRoot in treeRoots)
		{
			string currentPath = (string.IsNullOrEmpty(parentPath) ? treeRoot.Name : (parentPath + "." + treeRoot.Name));
			if (treeRoot.DataType == "array")
			{
				list.AddRange(ExpandParamTree(treeRoot.Children, currentPath));
				continue;
			}
			if (treeRoot.Name == "ITEMS")
			{
				treeRoot.TreePath = parentPath + "[0]";
				list.Add(treeRoot);
				list.AddRange(ExpandParamTree(treeRoot.Children, parentPath + "[0]"));
				continue;
			}
			List<ApiParameterTreeNodeDto> collection = ExpandParamTree(treeRoot.Children, currentPath);
			list.AddRange(collection);
			treeRoot.TreePath = currentPath;
			treeRoot.Attributes.ToList().ForEach((ParameterAttributeDto attr) =>
			{
				attr.TreePath = currentPath + "." + attr.Name;
			});
			list.Add(treeRoot);
		}
		return list;
	}

	private IDictionary<string, object?> ParseJsonToPathValueDictionary(string json)
	{
		JToken token = JToken.Parse(json);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		JsonToDictionary(token, "ROOT", dictionary);
		return dictionary;
	}

	private void JsonToDictionary(JToken token, string prefix, Dictionary<string, object?> dict)
	{
		switch (token.Type)
		{
		case JTokenType.Object:
		{
			foreach (JProperty item in token.Children<JProperty>())
			{
				JsonToDictionary(item.Value, JoinPrefix(prefix, item.Name), dict);
			}
			break;
		}
		case JTokenType.Array:
		{
			int num = 0;
			{
				foreach (JToken item2 in token.Children())
				{
					JsonToDictionary(item2, JoinPrefix(prefix, $"[{num}]", needDot: false), dict);
					num++;
				}
				break;
			}
		}
		default:
			dict.Add(prefix, ((JValue)token).Value);
			break;
		}
	}

	private string JoinPrefix(string prefix, string name, bool needDot = true)
	{
		if (needDot)
		{
			if (!string.IsNullOrEmpty(prefix))
			{
				return prefix + "." + name;
			}
			return name;
		}
		if (!string.IsNullOrEmpty(prefix))
		{
			return prefix + name;
		}
		return name;
	}

	private IDictionary<string, object?> ParseXmlToPathValueDictionary(string xmlValue)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xmlValue);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		ParseXmlNode(xmlDocument.DocumentElement, xmlDocument.DocumentElement.Name, dictionary);
		return dictionary;
	}

	private void ParseXmlNode(XmlNode node, string prefix, Dictionary<string, object?> dict)
	{
		if (node.Attributes != null)
		{
			foreach (XmlAttribute attribute in node.Attributes)
			{
				string key = JoinPrefix(prefix, attribute.Name);
				dict.Add(key, attribute.Value);
			}
		}
		if (node.HasChildNodes)
		{
			Dictionary<string, List<XmlNode>> dictionary = (from XmlNode n in node.ChildNodes
				group n by n.Name).ToDictionary((IGrouping<string, XmlNode> g) => g.Key, (IGrouping<string, XmlNode> g) => g.ToList());
			{
				foreach (string key2 in dictionary.Keys)
				{
					List<XmlNode> list = dictionary[key2];
					for (int num = 0; num < list.Count; num++)
					{
						if (list[num].HasChildNodes)
						{
							string prefix2 = ((list.Count > 1) ? JoinPrefix(prefix, $"{list[num].Name}[{num}]") : JoinPrefix(prefix, list[num].Name ?? ""));
							ParseXmlNode(list[num], prefix2, dict);
						}
						else
						{
							ParseXmlNode(list[num], prefix, dict);
						}
					}
				}
				return;
			}
		}
		dict.Add(prefix, node.InnerText);
	}

	private object? ConvertValue(object? value, string dataType)
	{
		if ("Int".ToLower() == dataType.ToLower())
		{
			return ObjectConverter.ToInt(value);
		}
		if ("Float".ToLower() == dataType.ToLower())
		{
			return ObjectConverter.ToDecimal(value);
		}
		if ("Boolean".ToLower() == dataType.ToLower())
		{
			return ObjectConverter.ToBool(value);
		}
		return ObjectConverter.ToString(value);
	}
}
