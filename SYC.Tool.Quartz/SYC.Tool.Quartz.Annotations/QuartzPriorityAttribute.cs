using System;

namespace SYC.Tool.Quartz.Annotations;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public class QuartzPriorityAttribute : Attribute
{
	public int Priority { get; }

	public QuartzPriorityAttribute(int priority)
	{
		Priority = priority;
	}
}
