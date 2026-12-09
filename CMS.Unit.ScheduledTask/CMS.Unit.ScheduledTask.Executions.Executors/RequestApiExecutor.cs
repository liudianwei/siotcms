using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis.Executions;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Executions.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public class RequestApiExecutor : ActionExecutorBase
{
	private class Config
	{
		public Guid NodeGuid { get; set; }
	}

	private readonly IApiInvokeService _apiInvokeService;

	private readonly ILogger<RequestApiExecutor> _logger;

	private readonly ILanguageRoot _languageRoot;

	private readonly IVariableTypeDeterminer _variableTypeDeterminer;

	public RequestApiExecutor(IApiInvokeService apiInvokeService, ILogger<RequestApiExecutor> logger, IVariableTypeDeterminer variableTypeDeterminer, ILanguageRoot languageRoot)
	{
		_apiInvokeService = apiInvokeService;
		_logger = logger;
		_languageRoot = languageRoot;
		_variableTypeDeterminer = variableTypeDeterminer;
	}

	protected override async Task ExecuteInternalAsync(Node node)
	{
		ActionExecutorTrack track = AppendNewTrack("[调用]系统.请求API");
		List<Argument> arguments = node.Arguments;
		if (arguments == null || arguments.Count < 1)
		{
			throw new ArgumentException("节点 " + node.Id + " 的参数配置不正确");
		}
		Guid apiId = GetApiId(arguments[0]);
		ClientModeAPIHandleResult clientModeAPIHandleResult = await _apiInvokeService.InvokeAsync(apiId);
		track.SetTitle("[调用]系统.请求API(\"" + clientModeAPIHandleResult.InterfaceName + "\")");
		track.SetInput(new { clientModeAPIHandleResult.Url, clientModeAPIHandleResult.Method, clientModeAPIHandleResult.RequestHeaders, clientModeAPIHandleResult.RequestBody });
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			{ "执行结果", false },
			{ "响应结果", clientModeAPIHandleResult.ResponseBody }
		};
		if (clientModeAPIHandleResult.StatusCode >= 200 && clientModeAPIHandleResult.StatusCode <= 299)
		{
			dictionary["执行结果"] = true;
		}
		else
		{
			track.Fail();
		}
		foreach (KeyValuePair<string, object> writtenVariable in clientModeAPIHandleResult.WrittenVariables)
		{
			dictionary.Add(writtenVariable.Key, ActionExecutorHelper.GetWriteTagResult(track, writtenVariable.Key, writtenVariable.Value, _languageRoot, _variableTypeDeterminer, clientModeAPIHandleResult.WriteResult));
		}
		track.SetOutput(dictionary);
	}

	private Guid GetApiId(Argument argument)
	{
		return ExecutorHelper.GetArgumentExpressionValue<Config>(argument, _logger).NodeGuid;
	}
}
