using System;

namespace CMS.Framework.Attributes;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class LogExceptionAttribute : Attribute
{
	public bool Handle { get; set; }

	public LogExceptionAttribute(bool handle = true)
	{
		Handle = handle;
	}
}
