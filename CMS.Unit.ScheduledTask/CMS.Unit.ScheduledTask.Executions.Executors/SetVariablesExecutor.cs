using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Framework.Variable;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Executions.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public class SetVariablesExecutor : ActionExecutorBase
{
	private class Config
	{
		public string Name { get; set; } = string.Empty;

		public string Value { get; set; } = string.Empty;
	}

	private readonly IExpressionExecutor _expressionExecutor;

	private readonly IVariableTypeDeterminer _variableTypeDeterminer;

	private readonly ILogger<SetVariablesExecutor> _logger;

	private readonly ILanguageRoot _languageRoot;

	public SetVariablesExecutor(IExpressionExecutor expressionExecutor, IVariableTypeDeterminer variableTypeDeterminer, ILogger<SetVariablesExecutor> logger, ILanguageRoot languageRoot)
	{
		_expressionExecutor = expressionExecutor;
		_variableTypeDeterminer = variableTypeDeterminer;
		_logger = logger;
		_languageRoot = languageRoot;
	}

	protected override async Task ExecuteInternalAsync(Node node)
	{
		ActionExecutorTrack track = AppendNewTrack("[调用]系统.批量设置变量)");
		List<Argument> list = ExecutorHelper.ValidateArguments(node);
		Dictionary<string, object?> values = await GetVariableValues(list[0]);
		if (values.Count == 0)
		{
			string text = "节点 " + node.Id + " 未配置任何变量，跳过执行";
			_logger.LogWarning(text);
			track.SetWarningOutput(text);
			return;
		}
		var array = values.Select((KeyValuePair<string, object> e) => new
		{
			name = e.Key,
			value = e.Value
		}).ToArray();
		track.SetTitle("[调用]系统.批量设置变量(\"" + SerializeObject(array) + ")");
		Guid traceId = Guid.NewGuid();
		track.SetInput(new
		{
			参数 = array,
			TraceId = traceId
		});
		ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>> readWriteResult = await _variableTypeDeterminer.WriteVariableAsync(values, traceId);
		Dictionary<string, object> dictionary = new Dictionary<string, object> { { "执行结果", false } };
		if (readWriteResult != null && readWriteResult.Code == ReadWriteCodeResult.Success)
		{
			Dictionary<string, VarValueCheckResult>? checkResults = readWriteResult.CheckResults;
			if (checkResults != null && checkResults.All((KeyValuePair<string, VarValueCheckResult> e) => e.Value.Succeed))
			{
				dictionary["执行结果"] = true;
				goto IL_0264;
			}
		}
		track.Fail();
		goto IL_0264;
		IL_0264:
		foreach (KeyValuePair<string, object> item in values)
		{
			dictionary.Add(item.Key, ActionExecutorHelper.GetWriteTagResult(track, item.Key, item.Value, _languageRoot, _variableTypeDeterminer, readWriteResult));
		}
		track.SetOutput(dictionary);
		ExecutorHelper.LogWriteResult(_logger, readWriteResult, values, traceId);
	}

	private async Task<Dictionary<string, object?>> GetVariableValues(Argument argument)
	{
		Dictionary<string, object?> values = new Dictionary<string, object>();
		List<Config> argumentExpressionValue = ExecutorHelper.GetArgumentExpressionValue<List<Config>>(argument, _logger);
		if (argumentExpressionValue.Count == 0)
		{
			return values;
		}
		foreach (Config config in argumentExpressionValue)
		{
			string variableName = await ExecutorHelper.DetectVariableName(config.Name, _variableTypeDeterminer.Cache, _expressionExecutor);
			if (string.IsNullOrWhiteSpace(variableName))
			{
				throw new ArgumentException($"参数 {argument.Id} 的变量名表达式 {config.Name} 计算为空");
			}
			values[variableName] = await _expressionExecutor.ExecuteAsync(config.Value);
		}
		return values;
	}
}
