using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.RuntimeValue;

public class InnerVariableBox
{
	internal IVariableValue? value;

	public readonly string Name;

	public readonly VariableInfo Tag;

	public readonly InnerVariableConfig InnerConfig;

	public IVariableValue? Value => value;

	internal InnerVariableBox(string name, VariableInfo tag)
	{
		Name = name;
		Tag = tag;
		InnerConfig = tag.GetConfig<InnerVariableConfig>();
	}
}
