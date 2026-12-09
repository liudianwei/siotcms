using CMS.Framework.Expression.Abstractions;

namespace CMS.Unit.RuntimeValue.Expressions;

public class ExpressionInfo
{
	public IExpression Expression { get; set; }

	public string[] Parameters { get; set; }
}
