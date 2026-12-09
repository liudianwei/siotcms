using System.Collections.Generic;

namespace CMS.Unit.Variable.Models.Entities;

public class VarTagExpressionTree
{
	public string Name { get; }

	public string? Expression { get; }

	public List<VarTagExpressionTree> RefTags { get; }

	public VarTagExpressionTree(string name, string? expression = null)
	{
		Name = name;
		Expression = expression;
		RefTags = new List<VarTagExpressionTree>(0);
	}
}
