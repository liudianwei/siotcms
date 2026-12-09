using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using CMS.Framework.Expression.Abstractions;
using DynamicExpresso;

namespace CMS.Framework.Expression;

public class DynamicExpressoInterpreter : IExpressionInterpreter
{
	private readonly bool _compile;

	private readonly Interpreter _interpreter;

	private readonly IReadOnlyDictionary<string, Identifier> _identifiers;

	private readonly IReadOnlyDictionary<string, ReferenceType> _knownTypes;

	private readonly IReadOnlyCollection<FunctionDescription> _expressionFunctions;

	private readonly IReadOnlyDictionary<string, IExpressionFunctionProvider> _expressionFunctionsMap;

	private static readonly Regex FunctionDetectionRegex = new Regex("(?<name>\\w+)\\s*\\(", RegexOptions.Compiled);

	public IReadOnlyCollection<FunctionDescription> Functions => _expressionFunctions;

	public DynamicExpressoInterpreter(Interpreter interpreter, IReadOnlyCollection<FunctionDescription> expressionFunctions, IReadOnlyDictionary<string, IExpressionFunctionProvider> expressionFunctionsMap, bool compile = false)
	{
		_interpreter = interpreter;
		_expressionFunctions = expressionFunctions;
		_expressionFunctionsMap = expressionFunctionsMap;
		_compile = compile;
		_identifiers = interpreter.Identifiers.ToDictionary((Identifier x) => x.Name, (Identifier x) => x);
		_knownTypes = interpreter.ReferencedTypes.ToDictionary((ReferenceType x) => x.Name, (ReferenceType x) => x);
	}

	public string[] DetectParameter(string expression)
	{
		List<string> list = new List<string>();
		list.AddRange(new DynamicExpressoDetector(_identifiers, _knownTypes).DetectIdentifiers(expression).UnknownIdentifiers);
		list.AddRange(DetectContextFunctionsParameter(expression));
		return list.Distinct().ToArray();
	}

	public string PrepareExpression(string expression)
	{
		expression = ReplaceContextFunctions(expression);
		return expression;
	}

	public ExpressionVerifyResult VerifyExpression(string expression, Type returnType, params ExpressionParameter[] parameters)
	{
		Parameter[] interpreterParameters = GetInterpreterParameters(parameters);
		return DynamicExpressoExpressionValidator.Verify(_interpreter, expression, returnType, interpreterParameters);
	}

	public IExpression Build<T>(string expression, params ExpressionParameter[] parameters)
	{
		return Build(expression, typeof(T), parameters);
	}

	public IExpression Build(string expression, Type returnType, params ExpressionParameter[] parameters)
	{
		if (!_compile)
		{
			return BuildDynamicExpressoExpression(expression, returnType, parameters);
		}
		return BuildCompileExpression(expression, returnType, parameters);
	}

	private Parameter[] GetInterpreterParameters(ExpressionParameter[] parameters)
	{
		return parameters.Select((ExpressionParameter x) => new Parameter(x.Name, x.Type, x.Value)).ToArray();
	}

	private string[] DetectContextFunctionsParameter(string expression)
	{
		if (_expressionFunctionsMap.Count == 0)
		{
			return Array.Empty<string>();
		}
		List<(string Name, string CallSegment, int Position, int Index)> list = ExtractFunctions(expression);
		List<string> list2 = new List<string>();
		foreach (var item in list)
		{
			if (_expressionFunctionsMap.ContainsKey(item.Name))
			{
				string[] collection = _expressionFunctionsMap[item.Name].DetectFunctionParameter(item.Name, item.CallSegment);
				list2.AddRange(collection);
			}
		}
		return list2.Distinct().ToArray();
	}

	private string ReplaceContextFunctions(string expression)
	{
		if (_expressionFunctionsMap.Count == 0)
		{
			return expression;
		}
		List<(string, string, int, int)> list = ExtractFunctions(expression);
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (var item3 in list)
		{
			if (_expressionFunctionsMap.ContainsKey(item3.Item1))
			{
				string text = _expressionFunctionsMap[item3.Item1].PrepareFunction(item3.Item1, item3.Item2);
				if (text != null)
				{
					dictionary[item3.Item4] = text;
				}
			}
		}
		foreach (KeyValuePair<int, string> item4 in dictionary)
		{
			(string, string, int, int) tuple = list[item4.Key];
			string item = tuple.Item1;
			string text2 = item4.Value + item.Substring(tuple.Item1.Length);
			int item2 = tuple.Item3;
			expression = expression.Substring(0, item2) + text2 + expression.Substring(item2 + item.Length);
			int num = text2.Length - item.Length;
			for (int i = tuple.Item4 + 1; i < list.Count; i++)
			{
				list[i] = (list[i].Item1, list[i].Item2, list[i].Item3 + num, list[i].Item4);
			}
		}
		return expression;
	}

	private IExpression BuildDynamicExpressoExpression(string expression, Type returnType, params ExpressionParameter[] parameters)
	{
		Parameter[] interpreterParameters = GetInterpreterParameters(parameters);
		Lambda lambda = _interpreter.Parse(expression, returnType, interpreterParameters);
		return new DynamicExpressoExpression(expression, lambda);
	}

	private IExpression BuildCompileExpression(string expression, Type returnType, params ExpressionParameter[] parameters)
	{
		Parameter[] interpreterParameters = GetInterpreterParameters(parameters);
		Lambda lambda = _interpreter.Parse(expression, returnType, interpreterParameters);
		ParameterExpression parameterExpression = System.Linq.Expressions.Expression.Parameter(typeof(object[]));
		List<System.Linq.Expressions.Expression> list = new List<System.Linq.Expressions.Expression>();
		int num = 0;
		foreach (Parameter declaredParameter in lambda.DeclaredParameters)
		{
			list.Add(System.Linq.Expressions.Expression.Convert(System.Linq.Expressions.Expression.ArrayIndex(parameterExpression, System.Linq.Expressions.Expression.Constant(num)), declaredParameter.Type));
			num++;
		}
		Func<object[], object> func = System.Linq.Expressions.Expression.Lambda<Func<object[], object>>(System.Linq.Expressions.Expression.Convert(System.Linq.Expressions.Expression.Invoke(System.Linq.Expressions.Expression.Lambda(lambda.Expression, lambda.DeclaredParameters.Select((Parameter x) => x.Expression)), list), typeof(object)), new ParameterExpression[1] { parameterExpression }).Compile();
		return new CompileExpression(expression, func, parameters);
	}

	private static List<(string Name, string CallSegment, int Position, int Index)> ExtractFunctions(string input)
	{
		List<(string, string, int, int)> list = new List<(string, string, int, int)>();
		MatchCollection matchCollection = FunctionDetectionRegex.Matches(input);
		int num = 0;
		foreach (Match item in matchCollection)
		{
			string value = item.Groups["name"].Value;
			int index = item.Index;
			string text = ExtractFunctionCall(input.Substring(item.Index));
			if (!string.IsNullOrEmpty(text))
			{
				list.Add((value, text, index, num));
				num++;
			}
		}
		return list;
	}

	private static string ExtractFunctionCall(string input)
	{
		int num = 0;
		for (int i = 0; i < input.Length; i++)
		{
			if (input[i] == '(')
			{
				num++;
			}
			if (input[i] == ')')
			{
				num--;
			}
			if (num == 0 && input[i] == ')')
			{
				return input.Substring(0, i + 1);
			}
		}
		return string.Empty;
	}
}
