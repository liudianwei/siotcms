using System;

namespace CMS.Framework.Expression.Attributes;

[AttributeUsage(AttributeTargets.Method)]
public class FunctionDescriptionAttribute : Attribute
{
	public string Type { get; set; }

	public string? Comment { get; set; }

	public string? Example { get; set; }

	public bool Hidden { get; set; }

	public FunctionDescriptionAttribute(string type)
	{
		Type = type;
	}
}
