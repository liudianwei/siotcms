using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CMS.Framework.Expression.Abstractions;
using DynamicExpresso;

namespace CMS.Framework.Expression;

public class ExpressionInterpreterBuilder
{
	private readonly Interpreter _interpreter;

	private readonly Dictionary<string, IExpressionFunctionProvider> _functionContext = new Dictionary<string, IExpressionFunctionProvider>();

	private readonly Dictionary<string, FunctionDescription> _functionCache = new Dictionary<string, FunctionDescription>();

	private readonly Dictionary<string, FunctionDescription[]> _contextCache = new Dictionary<string, FunctionDescription[]>();

	public ExpressionInterpreterBuilder(IEnumerable<IExpressionFunctionProvider> expressionFunctionProviders)
	{
		_interpreter = new Interpreter();
		_interpreter.SetDefaultNumberType(DefaultNumberType.Decimal);
		InitContext(expressionFunctionProviders);
	}

	protected virtual void InitContext(IEnumerable<IExpressionFunctionProvider> expressionFunctionProviders)
	{
		foreach (IExpressionFunctionProvider expressionFunctionProvider in expressionFunctionProviders)
		{
			try
			{
				SetContext(expressionFunctionProvider);
			}
			catch
			{
			}
		}
	}

	public ExpressionInterpreterBuilder SetFunction(string name, Delegate value)
	{
		FunctionDescription functionDescription = FunctionDescriptionGenerator.GetFunctionDescription(value.GetMethodInfo());
		if (functionDescription == null)
		{
			throw new ArgumentException("value");
		}
		_functionCache[name] = functionDescription;
		_interpreter.SetFunction(name, value);
		return this;
	}

	public ExpressionInterpreterBuilder SetContext(IExpressionFunctionProvider provider)
	{
		object functionContext = provider.GetFunctionContext();
		if (functionContext == null)
		{
			throw new ArgumentException("provider");
		}
		Type type = functionContext.GetType();
		FunctionDescription[] functionDescription = FunctionDescriptionGenerator.GetFunctionDescription(type);
		if (functionDescription.Length == 0)
		{
			throw new ArgumentException("provider");
		}
		FunctionDescription[] array = functionDescription;
		foreach (FunctionDescription functionDescription2 in array)
		{
			_functionContext[functionDescription2.Name] = provider;
		}
		_contextCache[provider.Name] = functionDescription;
		_interpreter.SetVariable(provider.Name, functionContext, type);
		return this;
	}

	public IExpressionInterpreter Build()
	{
		FunctionDescription[] expressionFunctions = _contextCache.SelectMany((KeyValuePair<string, FunctionDescription[]> x) => x.Value).Concat(_functionCache.Values).ToArray();
		return new DynamicExpressoInterpreter(_interpreter, expressionFunctions, _functionContext, compile: true);
	}
}
