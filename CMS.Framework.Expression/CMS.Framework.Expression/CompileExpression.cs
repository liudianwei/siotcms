using System;
using System.Linq;
using CMS.Framework.Expression.Abstractions;

namespace CMS.Framework.Expression;

public class CompileExpression : IExpression
{
	private readonly Func<object?[], object> _func;

	private readonly ExpressionParameter[] _params;

	public string Source { get; private set; }

	public CompileExpression(string source, Func<object?[], object> func, ExpressionParameter[] @params)
	{
		_func = func;
		_params = @params;
		Source = source;
	}

	public object Execute(params ExpressionParameter[] parameters)
	{
		object[] arg = _params.Select((ExpressionParameter x) => parameters.First((ExpressionParameter p) => p.Name == x.Name).Value).ToArray();
		return _func(arg);
	}
}
