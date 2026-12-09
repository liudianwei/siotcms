using System;
using CMS.Framework.Expression.Abstractions;

namespace CMS.Framework.Expression.Functions;

public class ContextFunctionsProvider : IExpressionFunctionProvider
{
	public string Name { get; } = "this";

	public object GetFunctionContext()
	{
		return new ContextFunctions();
	}

	public string? PrepareFunction(string function, string functionSegment)
	{
		return Name + "." + function;
	}

	public string[] DetectFunctionParameter(string funtion, string functionSegment)
	{
		return Array.Empty<string>();
	}
}
