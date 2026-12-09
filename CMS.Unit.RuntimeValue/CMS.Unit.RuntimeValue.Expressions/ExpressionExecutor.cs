using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Expression;
using CMS.Framework.Expression.Abstractions;
using CMS.Framework.Variable;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.RuntimeValue.Expressions;

public class ExpressionExecutor : IExpressionExecutor
{
	private static readonly IDictionary<string, ExpressionInfo> ExpressionCache = new ConcurrentDictionary<string, ExpressionInfo>();

	private readonly IServiceScopeFactory _factory;

	private readonly IExpressionInterpreter _expressionInterpreter;

	private readonly IVariableDataCache _variableDataCache;

	private readonly ILogger<ExpressionExecutor> _logger;

	public ExpressionExecutor(IServiceScopeFactory factory, IExpressionInterpreter expressionInterpreter, IVariableDataCache variableDataCache, ILogger<ExpressionExecutor> logger)
	{
		_factory = factory;
		_expressionInterpreter = expressionInterpreter;
		_variableDataCache = variableDataCache;
		_logger = logger;
	}

	public async Task<object?> ExecuteAsync(string expression)
	{
		if (string.IsNullOrWhiteSpace(expression))
		{
			return null;
		}
		if (!ExpressionCache.TryGetValue(expression, out ExpressionInfo value))
		{
			value = await BuildExpressionInfo(expression);
			ExpressionCache[expression] = value;
		}
		ExpressionParameter[] expressionParameters;
		return Execute(value.Expression, value.Parameters, out expressionParameters);
	}

	public string[] DetectVariables(string expression)
	{
		List<string> list = _expressionInterpreter.DetectParameter(expression).ToList();
		string[] functions = _expressionInterpreter.Functions.Select((FunctionDescription f) => f.Name).ToArray();
		list.RemoveAll((string p) => functions.Contains(p, StringComparer.OrdinalIgnoreCase));
		return list.Distinct().ToArray();
	}

	public async Task<(object? result, Dictionary<string, object?>? parameters)> ExecuteAndReturnInfoAsync(string expression)
	{
		if (string.IsNullOrWhiteSpace(expression))
		{
			return (result: null, parameters: null);
		}
		if (!ExpressionCache.TryGetValue(expression, out ExpressionInfo value))
		{
			value = await BuildExpressionInfo(expression);
			ExpressionCache[expression] = value;
		}
		object item = Execute(value.Expression, value.Parameters, out ExpressionParameter[] expressionParameters);
		return (result: item, parameters: expressionParameters?.GroupBy((ExpressionParameter e) => e.Name).ToDictionary((IGrouping<string, ExpressionParameter> k) => k.Key, (IGrouping<string, ExpressionParameter> v) => v.First().Value));
	}

	private object Execute(IExpression expression, string[] originalParameters, out ExpressionParameter[]? expressionParameters)
	{
		expressionParameters = null;
		if (originalParameters.Length == 0)
		{
			return expression.Execute();
		}
		List<ExpressionParameter> list = new List<ExpressionParameter>();
		foreach (string name in originalParameters)
		{
			object value = _variableDataCache.GetEntity(name)?.Value;
			ExpressionParameter item = new ExpressionParameter(name, value);
			list.Add(item);
		}
		expressionParameters = list.ToArray();
		return expression.Execute(expressionParameters);
	}

	private async Task<ExpressionInfo> BuildExpressionInfo(string expression)
	{
		using IServiceScope scope = _factory.CreateScope();
		expression = _expressionInterpreter.PrepareExpression(expression);
		string[] parameterNames = _expressionInterpreter.DetectParameter(expression);
		if (parameterNames.Length == 0)
		{
			IExpression expression2 = _expressionInterpreter.Build(expression, typeof(object));
			return new ExpressionInfo
			{
				Expression = expression2,
				Parameters = parameterNames
			};
		}
		List<VarTag> source = await scope.ServiceProvider.GetRequiredService<IVariableQueryService>().FindTagByNamesAsync(parameterNames.ToList());
		List<ExpressionParameter> list = new List<ExpressionParameter>();
		string[] array = parameterNames;
		foreach (string name in array)
		{
			VarTag varTag = source.FirstOrDefault((VarTag x) => x.Name == name);
			if (varTag == null)
			{
				throw new ArgumentException("变量" + name + "不存在");
			}
			ExpressionParameter item = new ExpressionParameter(name, ToType(varTag.DataType));
			list.Add(item);
		}
		try
		{
			IExpression expression3 = _expressionInterpreter.Build(expression, typeof(object), list.ToArray());
			return new ExpressionInfo
			{
				Expression = expression3,
				Parameters = parameterNames
			};
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "构建表达式失败，表达式：{expression}", expression);
			throw;
		}
	}

	private static Type ToType(VariableDataType dataType)
	{
		if (VariableDataType.Bool.HasFlag(dataType))
		{
			return typeof(bool?);
		}
		if (VariableDataType.DateTimeTypes.HasFlag(dataType))
		{
			return typeof(DateTime?);
		}
		if (VariableDataType.StringTypes.HasFlag(dataType))
		{
			return typeof(string);
		}
		return typeof(decimal?);
	}
}
