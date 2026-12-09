using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Executions.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public class SetVariableExecutor : ActionExecutorBase
{
	private readonly IExpressionExecutor _expressionExecutor;

	private readonly IVariableTypeDeterminer _variableTypeDeterminer;

	private readonly ILogger<SetVariableExecutor> _logger;

	private readonly ILanguageRoot _languageRoot;

	public SetVariableExecutor(IExpressionExecutor expressionExecutor, IVariableTypeDeterminer variableTypeDeterminer, ILogger<SetVariableExecutor> logger, ILanguageRoot languageRoot)
	{
		_expressionExecutor = expressionExecutor;
		_variableTypeDeterminer = variableTypeDeterminer;
		_logger = logger;
		_languageRoot = languageRoot;
	}

	protected override async Task ExecuteInternalAsync(Node node)
	{
		ActionExecutorTrack track = AppendNewTrack("[调用]系统.设置变量");
		List<Argument> arguments = ExecutorHelper.ValidateArguments(node);
		string name = await GetVariableName(arguments[0]);
		object value = await GetVariableValue(arguments[1]);
		Dictionary<string, object?> values = new Dictionary<string, object> { { name, value } };
		track.SetTitle($"[调用]系统.设置变量(\"{values.First().Key}\":{SerializeObject(values.First().Value)})");
		Guid traceId = Guid.NewGuid();
		track.SetInput(new
		{
			参数 = values,
			TraceId = traceId
		});
		ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>> readWriteResult = await _variableTypeDeterminer.WriteVariableAsync(values, traceId);
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			{ "执行结果", false },
			{
				name,
				ActionExecutorHelper.GetWriteTagResult(track, name, value, _languageRoot, _variableTypeDeterminer, readWriteResult)
			}
		};
		if (ActionExecutorHelper.Successed(readWriteResult))
		{
			dictionary["执行结果"] = true;
		}
		else
		{
			track.Fail();
		}
		track.SetOutput(dictionary);
		ExecutorHelper.LogWriteResult(_logger, readWriteResult, values, traceId);
	}

	private async Task<string> GetVariableName(Argument argument)
	{
		return await ExecutorHelper.DetectVariableName(ExecutorHelper.ValidateExpression(argument), _variableTypeDeterminer.Cache, _expressionExecutor);
	}

	private async Task<object?> GetVariableValue(Argument argument)
	{
		string expression = ExecutorHelper.ValidateExpression(argument);
		return await _expressionExecutor.ExecuteAsync(expression);
	}
}
