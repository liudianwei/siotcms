using System;

namespace SYC.Tool.Quartz.Annotations;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public sealed class QuartzDelayStartAttribute : Attribute
{
	public TimeSpan Delay { get; }

	public QuartzDelayStartAttribute(TimeTypes timeType, int count)
	{
		Delay = TimeHelper.GetTime(timeType, count);
	}

	public QuartzDelayStartAttribute(string intervalStr)
	{
		Delay = TimeSpan.Parse(intervalStr);
	}
}
