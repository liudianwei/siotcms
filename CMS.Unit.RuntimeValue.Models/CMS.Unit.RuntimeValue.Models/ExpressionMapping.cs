using System.Collections.Generic;
using CMS.Framework.Expression.Abstractions;
using CMS.Framework.Variable;

namespace CMS.Unit.RuntimeValue.Models;

public record ExpressionMapping
{
	public VariableInfo Tag { get; }

	public IExpression Expression { get; }

	public IReadOnlyList<string> Variables { get; }

	public ExpressionMapping(VariableInfo tag, IExpression expression, IReadOnlyList<string> variables)
	{
		Tag = tag;
		Expression = expression;
		Variables = variables;
	}
}
