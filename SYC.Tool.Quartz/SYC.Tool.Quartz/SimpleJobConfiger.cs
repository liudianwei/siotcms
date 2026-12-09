using System;
using System.Threading.Tasks;
using Quartz;
using Structing.Quartz;
using Structing.Quartz.Annotations;

namespace SYC.Tool.Quartz;

public abstract class SimpleJobConfiger : IJobConfiger
{
	private static readonly Task<ConfigResults> skip = Task.FromResult(ConfigResults.Skip);

	private static readonly Task<ConfigResults> @continue = Task.FromResult(ConfigResults.Continue);

	public virtual Task ComplatedAsync(IComplatedScheduleJobContext context)
	{
		return Task.CompletedTask;
	}

	public Task<ConfigResults> ConfigKeyAsync(IJobKeyScheduleJobContext context)
	{
		if (IsRequestRecovery(context))
		{
			context.JobBuilder.RequestRecovery();
		}
		QuartzJobIdentity identity = GetIdentity(context);
		if (identity != null)
		{
			context.JobBuilder.WithIdentity(identity.Identity, identity.Group);
		}
		string descript = GetDescript(context);
		if (descript != null)
		{
			context.JobBuilder.WithDescription(descript);
		}
		JobDataMap jobMap = GetJobMap(context);
		if (jobMap != null)
		{
			context.JobBuilder.SetJobData(jobMap);
		}
		return EndConfigKeyAsync(context);
	}

	protected virtual Task<ConfigResults> EndConfigKeyAsync(IJobKeyScheduleJobContext context)
	{
		return @continue;
	}

	protected virtual QuartzJobIdentity GetIdentity(IJobKeyScheduleJobContext context)
	{
		return null;
	}

	protected virtual JobDataMap GetJobMap(IJobKeyScheduleJobContext context)
	{
		return null;
	}

	protected virtual string GetDescript(IJobKeyScheduleJobContext context)
	{
		return null;
	}

	protected virtual bool IsRequestRecovery(IJobKeyScheduleJobContext context)
	{
		return true;
	}

	public Task<ConfigResults> ConfigTriggerAsync(IJobTriggerScheduleJobContext context)
	{
		IQuartzSchedule schedule = GetSchedule(context);
		schedule?.Schedule(context, new TriggerBuilderBox(context.TriggerBuilder));
		return EndConfigTriggerAsync(context, schedule);
	}

	protected virtual Task<ConfigResults> EndConfigTriggerAsync(IJobTriggerScheduleJobContext context, IQuartzSchedule schedule)
	{
		if (schedule != null)
		{
			return @continue;
		}
		return skip;
	}

	protected abstract IQuartzSchedule GetSchedule(IJobTriggerScheduleJobContext context);

	public static QuartzSimpleSchedule Simple(TimeSpan interval, int? repeatCount = 1)
	{
		return new QuartzSimpleSchedule
		{
			Interval = interval,
			RepeatCount = (repeatCount ?? 2) - 1,
			RepeatForever = !repeatCount.HasValue
		};
	}

	public static QuartzCronSchedule Cron(string cron)
	{
		return new QuartzCronSchedule
		{
			CronExpression = cron
		};
	}
}
