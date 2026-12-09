using System;
using System.Collections.Generic;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class ExpressionDescript
{
	public string Left { get; set; }

	public TypeCode? LeftType { get; set; }

	public bool IsConst { get; set; }

	public GetDataRequestOperators Operator { get; set; }

	public List<ExpressionDescript> Right { get; set; }
}
