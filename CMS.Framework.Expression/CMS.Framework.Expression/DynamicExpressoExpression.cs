using System.Linq;
using CMS.Framework.Expression.Abstractions;
using DynamicExpresso;

namespace CMS.Framework.Expression;

public class DynamicExpressoExpression : IExpression
{
	private readonly Lambda _lambda;

	public string Source { get; private set; }

	public DynamicExpressoExpression(string source, Lambda lambda)
	{
		_lambda = lambda;
		Source = source;
	}

	public object Execute(params ExpressionParameter[] parameters)
	{
		Parameter[] dynamicExpressoParameters = GetDynamicExpressoParameters(parameters);
		return _lambda.Invoke(dynamicExpressoParameters);
	}

	private Parameter[] GetDynamicExpressoParameters(ExpressionParameter[] parameters)
	{
		return parameters.Select((ExpressionParameter x) => new Parameter(x.Name, x.Type, x.Value)).ToArray();
	}
}
