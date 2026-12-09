using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Framework.DataPipline;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.ScheduledTask.Executions.Models;
using CMS.Unit.ScheduledTask.Models.Consts;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public static class ExecutorHelper
{
	public static List<Argument> ValidateArguments(Node node, int argumentSize = 1)
	{
		List<Argument> arguments = node.Arguments;
		if (arguments == null || arguments.Count < argumentSize)
		{
			throw new ValidationException("节点 " + node.Id + " 的参数配置不正确");
		}
		return arguments;
	}

	public static string ValidateExpression(Argument argument)
	{
		string? expression = argument.Expression;
		if (string.IsNullOrWhiteSpace(expression))
		{
			throw new ValidationException("参数 " + argument.Id + " 的表达式配置不正确");
		}
		return expression;
	}

	public static T GetArgumentExpressionValue<T>(Argument argument, ILogger? logger = null)
	{
		string text = ValidateExpression(argument);
		T val;
		try
		{
			val = JsonSerializer.Deserialize<T>(text, PluginConsts.CamelCaseJsonSerializerOptions);
		}
		catch (Exception exception)
		{
			logger?.LogError(exception, "解析参数 {Id} 的表达式失败：{Expression}", argument.Id, text);
			throw;
		}
		if (val == null)
		{
			throw new ValidationException("解析参数 " + argument.Id + " 的表达式失败");
		}
		return val;
	}

	public static void LogWriteResult(ILogger logger, ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>? result, IDictionary<string, object?> values, Guid traceId)
	{
		if (result == null)
		{
			string text = string.Join(", ", values.Select((KeyValuePair<string, object> kv) => $"{kv.Key}={kv.Value}"));
			logger.LogWarning("TraceId={TraceId}，变量 {Kvs} 设置失败，没有返回下发结果", traceId, text);
			return;
		}
		if (result.Code == ReadWriteCodeResult.Success)
		{
			string text2 = string.Join(", ", values.Select((KeyValuePair<string, object> kv) => $"{kv.Key}={kv.Value}"));
			logger.LogInformation("TraceId={TraceId}，变量 {Kvs} 设置成功", traceId, text2);
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, object> value3 in values)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(", ");
			}
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
			handler.AppendFormatted(value3.Key);
			handler.AppendLiteral("=");
			handler.AppendFormatted<object>(value3.Value);
			stringBuilder3.Append(ref handler);
			string value = (result.Content.TryGetValue(value3.Key, out var value2) ? value2.ToString() : "?");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(1, 1, stringBuilder2);
			handler.AppendLiteral("|");
			handler.AppendFormatted(value);
			stringBuilder4.Append(ref handler);
		}
		logger.LogWarning("TraceId={TraceId}，变量下发结果：{Result}", traceId, stringBuilder);
	}

	public static void LogReadResult(ILogger logger, ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>? result, List<string> names, Guid traceId)
	{
		if (result == null)
		{
			string text = string.Join(", ", names);
			logger.LogWarning("TraceId={TraceId}，变量 {Kvs} 读取失败，没有返回下发结果", traceId, text);
			return;
		}
		if (result.Code == ReadWriteCodeResult.Success)
		{
			string text2 = string.Join(", ", result.Content.Select((KeyValuePair<string, IVariableValue> kv) => $"{kv.Key}={kv.Value?.Value ?? ""}"));
			logger.LogInformation("TraceId={TraceId}，变量读取成功： {Kvs}", traceId, text2);
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string name in names)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(", ");
			}
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(1, 1, stringBuilder2);
			handler.AppendFormatted(name);
			handler.AppendLiteral("=");
			stringBuilder3.Append(ref handler);
			string value = "";
			string value2 = "?";
			if (result.Content.TryGetValue(name, out IVariableValue value3))
			{
				value = value3?.Value?.ToString() ?? "";
				value2 = value3?.DataQuality?.ToString() ?? "?";
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
			handler.AppendFormatted(value);
			handler.AppendLiteral("|");
			handler.AppendFormatted(value2);
			stringBuilder4.Append(ref handler);
		}
		logger.LogWarning("TraceId={TraceId}，变量读取结果：{Result}", traceId, stringBuilder);
	}

	public static async Task<string> DetectVariableName(string expression, IVariableDataCache variableDataCache, IExpressionExecutor expressionExecutor)
	{
		if (expression.Length >= 2)
		{
			expression = JsonSerializer.Deserialize<string>(expression) ?? expression;
		}
		if (variableDataCache.Raws.ContainsKey(expression))
		{
			return expression;
		}
		string? text = ObjectConverter.ToString(await expressionExecutor.ExecuteAsync(expression));
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new ArgumentException("变量名表达式 " + expression + " 计算为空");
		}
		return text;
	}
}
