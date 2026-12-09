using System;
using System.Threading.Tasks;
using Structing.Quartz;
using Structing.Quartz.Annotations;

namespace CMS.Unit.DataConfig.Jobs;

[ConfigJob(typeof(BackupJob), CreateFromProvider = true)]
public class CleanJobConfig : SimpleJobConfiger
{
	public CleanInput Input { get; }

	public CleanJobConfig(CleanInput input)
	{
		Input = input ?? throw new ArgumentNullException("input");
	}

	protected override Task<ConfigResults> EndConfigKeyAsync(IJobKeyScheduleJobContext context)
	{
		context.JobBuilder.WithIdentity(Input.Key);
		return base.EndConfigKeyAsync(context);
	}

	protected override IQuartzSchedule GetSchedule(IJobTriggerScheduleJobContext context)
	{
		context.TriggerBuilder.StartAt(Input.StartAt);
		context.JobDetail.JobDataMap.Add("clean.input", Input);
		if (string.IsNullOrEmpty(Input.Cron))
		{
			return SimpleJobConfiger.Simple(Input.Interval, Input.RepeatCount);
		}
		return SimpleJobConfiger.Cron(Input.Cron);
	}
}
