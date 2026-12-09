using System;

namespace CMS.Framework.Expression.Attributes;

[AttributeUsage(AttributeTargets.Parameter)]
public class ParameterDescriptionAttribute : Attribute
{
	public string? Comment { get; }

	public ParameterDescriptionAttribute(string? comment = null)
	{
		Comment = comment;
	}
}
