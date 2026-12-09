using System;

namespace CMS.Plugin.Interaction.Attributes;

[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false)]
public class ToolParameterAttribute : Attribute
{
	public string Description { get; }

	public bool Required { get; set; } = true;

	public ToolParameterAttribute(string description)
	{
		Description = description;
	}
}
