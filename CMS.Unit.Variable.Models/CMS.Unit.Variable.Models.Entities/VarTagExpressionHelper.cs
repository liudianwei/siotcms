using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using CMS.Framework.Expression.Abstractions;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;

namespace CMS.Unit.Variable.Models.Entities;

public class VarTagExpressionHelper
{
	public IExpressionInterpreter ExpressionInterpreter { get; set; }

	public Dictionary<string, VarTag> Tags { get; }

	public VarTagExpressionHelper(IExpressionInterpreter interpreter, Dictionary<string, VarTag> tags)
	{
		ExpressionInterpreter = interpreter;
		Tags = tags;
	}

	public bool TryBuild(string name, string expression, out VarTagExpressionTree? tree)
	{
		tree = new VarTagExpressionTree(name, expression);
		HashSet<string> refTag = new HashSet<string>();
		if (!Build(refTag, tree))
		{
			tree = null;
			return false;
		}
		return true;
	}

	private bool Build(HashSet<string> refTag, VarTagExpressionTree tree)
	{
		if (!refTag.Add(tree.Name))
		{
			return false;
		}
		foreach (string item in ParseExpression(tree.Expression))
		{
			if (Tags.TryGetValue(item, out VarTag value) && value.Type == VariableType.Expression)
			{
				ExpressionVariableConfig expressionVariableConfig = value.Config.Value.Deserialize<ExpressionVariableConfig>(VariableConsts.VariableConfigSerializerOptions);
				VarTagExpressionTree varTagExpressionTree = new VarTagExpressionTree(value.Name, expressionVariableConfig.Expression);
				tree.RefTags.Add(varTagExpressionTree);
				if (!Build(refTag, varTagExpressionTree))
				{
					return false;
				}
			}
			else
			{
				tree.RefTags.Add(new VarTagExpressionTree(item));
			}
		}
		return true;
	}

	private List<string> ParseExpression(string expressionValue)
	{
		string expression = ExpressionInterpreter.PrepareExpression(expressionValue);
		return ExpressionInterpreter.DetectParameter(expression).ToList();
	}
}
