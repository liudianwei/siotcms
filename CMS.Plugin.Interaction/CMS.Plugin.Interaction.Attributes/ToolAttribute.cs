using System;

namespace CMS.Plugin.Interaction.Attributes;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class ToolAttribute : Attribute
{
	public string Name { get; }

	public string Description { get; }

	public ToolAttribute(string name, string description)
	{
		Name = name;
		Description = description;
	}
}
