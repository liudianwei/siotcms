using System;

namespace SYC.Tool.Quartz.Annotations;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public class QuartzJobIdentityAttribute : Attribute
{
	public string Identity { get; set; }

	public string Group { get; set; }
}
