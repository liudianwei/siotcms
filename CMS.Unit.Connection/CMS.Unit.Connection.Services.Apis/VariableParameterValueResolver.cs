using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Connection.Services.Apis;

public class VariableParameterValueResolver : IParameterValueResolver
{
	private readonly IVariableTypeDeterminer _variableTypeDeterminer;

	private readonly IExpressionExecutor _expressionExecutor;

	private readonly ILogger<VariableParameterValueResolver> _logger;

	public VariableParameterValueResolver(IVariableTypeDeterminer variableTypeDeterminer, IExpressionExecutor expressionExecutor, ILogger<VariableParameterValueResolver> logger)
	{
		_variableTypeDeterminer = variableTypeDeterminer;
		_expressionExecutor = expressionExecutor;
		_logger = logger;
	}

	public async Task<object?> ResolveRequestAsync(string expression)
	{
		return await _expressionExecutor.ExecuteAsync(expression).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task RecordResponseAsync(IReadOnlyDictionary<string, object?> responseValues)
	{
		await RecordResponseAndReturnWriteResultAsync(responseValues).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>?> RecordResponseAndReturnWriteResultAsync(IReadOnlyDictionary<string, object?> responseValues)
	{
		Guid traceId = Guid.NewGuid();
		ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>> result = await _variableTypeDeterminer.WriteVariableAsync(responseValues, traceId).ConfigureAwait(continueOnCapturedContext: false);
		LogWriteResult(result, responseValues, traceId);
		return result;
	}

	private void LogWriteResult(ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>? result, IReadOnlyDictionary<string, object?> values, Guid traceId)
	{
		if (result == null)
		{
			string text = string.Join(", ", values.Select((KeyValuePair<string, object> kv) => $"{kv.Key}={kv.Value}"));
			_logger.LogWarning("TraceId={TraceId}，API互联执行的变量 {Kvs} 设置失败，没有返回下发结果", traceId, text);
			return;
		}
		if (result.Code == ReadWriteCodeResult.Success)
		{
			string text2 = string.Join(", ", values.Select((KeyValuePair<string, object> kv) => $"{kv.Key}={kv.Value}"));
			_logger.LogInformation("TraceId={TraceId}，API互联执行的变量 {Kvs} 设置成功", traceId, text2);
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
		_logger.LogWarning("TraceId={TraceId}，API互联执行的变量下发结果：{Result}", traceId, stringBuilder);
	}
}
