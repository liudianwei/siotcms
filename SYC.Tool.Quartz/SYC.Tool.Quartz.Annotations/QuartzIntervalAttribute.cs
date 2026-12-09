using System;

namespace SYC.Tool.Quartz.Annotations;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public sealed class QuartzIntervalAttribute : Attribute
{
	public TimeSpan Interval { get; }

	public QuartzIntervalAttribute(TimeTypes timeType, int count)
	{
		Interval = TimeHelper.GetTime(timeType, count);
	}

	public QuartzIntervalAttribute(string intervalStr)
	{
		Interval = TimeSpan.Parse(intervalStr);
	}
}
