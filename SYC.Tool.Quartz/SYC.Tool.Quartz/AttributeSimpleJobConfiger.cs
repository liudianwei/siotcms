using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Quartz;
using SYC.Tool.Quartz.Annotations;
using Structing.Quartz;
using Structing.Quartz.Annotations;

namespace SYC.Tool.Quartz;

public class AttributeSimpleJobConfiger : SimpleJobConfiger
{
	protected override Task<ConfigResults> EndConfigTriggerAsync(IJobTriggerScheduleJobContext context, IQuartzSchedule schedule)
	{
		SYC.Tool.Quartz.Annotations.QuartzTriggerIdentityAttribute customAttribute = context.JobType.GetCustomAttribute<SYC.Tool.Quartz.Annotations.QuartzTriggerIdentityAttribute>();
		if (customAttribute != null)
		{
			context.TriggerBuilder.WithIdentity(customAttribute.Identity, customAttribute.Group);
		}
		return base.EndConfigTriggerAsync(context, schedule);
	}

	protected override IQuartzSchedule GetSchedule(IJobTriggerScheduleJobContext context)
	{
		SYC.Tool.Quartz.Annotations.QuartzScheduleTypeAttribute customAttribute = context.JobType.GetCustomAttribute<SYC.Tool.Quartz.Annotations.QuartzScheduleTypeAttribute>();
		if (customAttribute == null)
		{
			throw new ArgumentException($"Type {context.JobType} doest not has attribute {typeof(SYC.Tool.Quartz.Annotations.QuartzScheduleTypeAttribute)}");
		}
		QuartzScheduleBase quartzScheduleBase = null;
		if (customAttribute.ScheduleType == SYC.Tool.Quartz.Annotations.QuartzScheduleTypes.Cron)
		{
			quartzScheduleBase = SimpleJobConfiger.Cron((context.JobType.GetCustomAttribute<SYC.Tool.Quartz.Annotations.QuartzCronAttribute>() ?? throw new InvalidOperationException($"Type {context.JobType} select {SYC.Tool.Quartz.Annotations.QuartzScheduleTypes.Cron} but not has attribute {typeof(SYC.Tool.Quartz.Annotations.QuartzCronAttribute)}")).Cron);
		}
		else
		{
			if (customAttribute.ScheduleType != SYC.Tool.Quartz.Annotations.QuartzScheduleTypes.Simple)
			{
				throw new NotSupportedException(customAttribute.ScheduleType.ToString());
			}
			SYC.Tool.Quartz.Annotations.QuartzIntervalAttribute? quartzIntervalAttribute = context.JobType.GetCustomAttribute<SYC.Tool.Quartz.Annotations.QuartzIntervalAttribute>() ?? throw new InvalidOperationException($"Type {context.JobType} select {SYC.Tool.Quartz.Annotations.QuartzScheduleTypes.Simple} but not has attribute {typeof(SYC.Tool.Quartz.Annotations.QuartzIntervalAttribute)}");
			int? repeatCount = 1;
			SYC.Tool.Quartz.Annotations.QuartzRepeatCountAttribute customAttribute2 = context.JobType.GetCustomAttribute<SYC.Tool.Quartz.Annotations.QuartzRepeatCountAttribute>();
			if (customAttribute2 != null)
			{
				repeatCount = ((!customAttribute2.Forevery) ? new int?(customAttribute2.Count) : ((int?)null));
			}
			quartzScheduleBase = SimpleJobConfiger.Simple(quartzIntervalAttribute.Interval, repeatCount);
			SYC.Tool.Quartz.Annotations.QuartzDelayStartAttribute customAttribute3 = context.JobType.GetCustomAttribute<SYC.Tool.Quartz.Annotations.QuartzDelayStartAttribute>();
			if (customAttribute3 != null)
			{
				quartzScheduleBase.StartAt = DateTime.Now.Add(customAttribute3.Delay);
			}
			SYC.Tool.Quartz.Annotations.QuartzJobIdentityAttribute customAttribute4 = context.JobType.GetCustomAttribute<SYC.Tool.Quartz.Annotations.QuartzJobIdentityAttribute>();
			if (customAttribute4 != null)
			{
				quartzScheduleBase.Identity = customAttribute4.Identity;
				quartzScheduleBase.Group = customAttribute4.Group;
			}
			SYC.Tool.Quartz.Annotations.QuartzCalendarNameAttribute customAttribute5 = context.JobType.GetCustomAttribute<SYC.Tool.Quartz.Annotations.QuartzCalendarNameAttribute>();
			if (customAttribute5 != null)
			{
				quartzScheduleBase.CalendarName = customAttribute5.CalendarName;
			}
		}
		SYC.Tool.Quartz.Annotations.QuartzJobIdentityAttribute customAttribute6 = context.JobType.GetCustomAttribute<SYC.Tool.Quartz.Annotations.QuartzJobIdentityAttribute>();
		if (customAttribute6 != null)
		{
			quartzScheduleBase.Identity = customAttribute6.Identity;
			quartzScheduleBase.Group = customAttribute6.Group;
		}
		SYC.Tool.Quartz.Annotations.QuartzPriorityAttribute customAttribute7 = context.JobType.GetCustomAttribute<SYC.Tool.Quartz.Annotations.QuartzPriorityAttribute>();
		if (customAttribute7 != null)
		{
			quartzScheduleBase.Priority = customAttribute7.Priority;
		}
		IEnumerable<SYC.Tool.Quartz.Annotations.QuartzJobDataAttribute> customAttributes = context.JobType.GetCustomAttributes<SYC.Tool.Quartz.Annotations.QuartzJobDataAttribute>();
		if (customAttributes != null)
		{
			IDictionary map = (from x in customAttributes
				group x by x.Name).ToDictionary((IGrouping<string, SYC.Tool.Quartz.Annotations.QuartzJobDataAttribute> x) => x.Key, (IGrouping<string, SYC.Tool.Quartz.Annotations.QuartzJobDataAttribute> x) => x.Last().Value);
			quartzScheduleBase.JobDataMap = new JobDataMap(map);
		}
		return quartzScheduleBase;
	}
}
