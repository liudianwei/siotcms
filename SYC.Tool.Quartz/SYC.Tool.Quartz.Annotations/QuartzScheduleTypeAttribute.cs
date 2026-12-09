using System;

namespace SYC.Tool.Quartz.Annotations;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
public sealed class QuartzScheduleTypeAttribute : Attribute
{
	public QuartzScheduleTypes ScheduleType { get; }

	public QuartzScheduleTypeAttribute(QuartzScheduleTypes scheduleType)
	{
		ScheduleType = scheduleType;
	}
}
