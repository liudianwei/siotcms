using System;

namespace SYC.Tool.Quartz.Annotations;

[Flags]
public enum QuartzScheduleTypes
{
	Simple = 0,
	Cron = 1
}
