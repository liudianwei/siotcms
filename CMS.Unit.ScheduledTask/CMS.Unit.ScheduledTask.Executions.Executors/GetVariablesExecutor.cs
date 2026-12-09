using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Executions.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public class GetVariablesExecutor : ActionExecutorBase
{
	private readonly IVariableTypeDeterminer _variableTypeDeterminer;

	private readonly ILogger<GetVariablesExecutor> _logger;

	private readonly ILanguageRoot _languageRoot;

	public GetVariablesExecutor(IVariableTypeDeterminer variableTypeDeterminer, ILogger<GetVariablesExecutor> logger, ILanguageRoot languageRoot)
	{
		_variableTypeDeterminer = variableTypeDeterminer;
		_logger = logger;
		_languageRoot = languageRoot;
	}

	protected override async Task ExecuteInternalAsync(Node node)
	{
		ActionExecutorTrack track = AppendNewTrack("[调用]系统.主动读变量");
		List<Argument> list = ExecutorHelper.ValidateArguments(node);
		List<string> variableNames = ExecutorHelper.GetArgumentExpressionValue<List<string>>(list[0]);
		if (variableNames.Count == 0)
		{
			string text = "读取变量节点 " + node.Id + " 未设置变量名.";
			track.SetWarningOutput(text);
			_logger.LogWarning(text);
			return;
		}
		Guid traceId = Guid.NewGuid();
		track.SetTitle("[调用]系统.主动读变量(" + SerializeObject(variableNames) + ")");
		track.SetInput(new
		{
			参数 = variableNames,
			TraceId = traceId
		});
		ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await _variableTypeDeterminer.ReadVariableAsync(variableNames, traceId);
		Dictionary<string, object> dictionary = new Dictionary<string, object> { { "执行结果", false } };
		if (ActionExecutorHelper.Successed(readWriteResult))
		{
			dictionary["执行结果"] = true;
		}
		else
		{
			track.Fail();
		}
		foreach (string item in variableNames)
		{
			dictionary.Add(item, ActionExecutorHelper.GetReadTagResult(track, item, _languageRoot, _variableTypeDeterminer, readWriteResult));
		}
		track.SetOutput(dictionary);
		ExecutorHelper.LogReadResult(_logger, readWriteResult, variableNames, traceId);
	}
}
