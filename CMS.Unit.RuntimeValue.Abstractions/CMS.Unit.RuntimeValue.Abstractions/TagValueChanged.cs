using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.RuntimeValue.Abstractions;

public record TagValueChanged
{
	public string Name { get; set; }

	public IVariableValue? Old { get; set; }

	public IVariableValue? New { get; set; }

	public TagValueChanged()
	{
	}

	public TagValueChanged(string? name, IVariableValue? old, IVariableValue? @new)
	{
		Name = name;
		Old = old;
		New = @new;
	}

	public TagValueChanged Copy()
	{
		return new TagValueChanged(Name, Old, New);
	}
}
