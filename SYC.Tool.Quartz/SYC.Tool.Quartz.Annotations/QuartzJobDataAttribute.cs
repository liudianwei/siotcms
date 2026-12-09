using System;

namespace SYC.Tool.Quartz.Annotations;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
public sealed class QuartzJobDataAttribute : Attribute
{
	public string Name { get; set; }

	public object Value { get; set; }

	public QuartzJobDataAttribute()
	{
	}

	public QuartzJobDataAttribute(string name, object value)
	{
		Name = name;
		Value = value;
	}
}
