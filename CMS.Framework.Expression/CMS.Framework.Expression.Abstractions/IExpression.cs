namespace CMS.Framework.Expression.Abstractions;

public interface IExpression
{
	string Source { get; }

	object Execute(params ExpressionParameter[] parameters);
}
