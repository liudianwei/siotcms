using System;
using System.Collections.Generic;

namespace CMS.Framework.Expression.Abstractions;

public interface IExpressionInterpreter
{
	IReadOnlyCollection<FunctionDescription> Functions { get; }

	string[] DetectParameter(string expression);

	string PrepareExpression(string expression);

	ExpressionVerifyResult VerifyExpression(string expression, Type returnType, params ExpressionParameter[] parameters);

	IExpression Build<T>(string expression, params ExpressionParameter[] parameters);

	IExpression Build(string expression, Type returnType, params ExpressionParameter[] parameters);
}
