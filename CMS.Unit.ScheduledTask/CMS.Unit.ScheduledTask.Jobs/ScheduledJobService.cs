using System;
using System.Threading.Tasks;
using Quartz;

namespace CMS.Unit.ScheduledTask.Jobs;

public class ScheduledJobService
{
	private const string CleanLogJobKey = "CleanLogJob";

	private readonly IScheduler _scheduler;

	public ScheduledJobService(IScheduler scheduler)
	{
		_scheduler = scheduler;
	}

	public async Task StartAsync()
	{
		await ScheduleJob<CleanLogsJob>("CleanLogJob", "15 5 * * * ?");
	}

	public async Task StopAsync()
	{
		await _scheduler.DeleteJob(new JobKey("CleanLogJob"));
	}

	private async Task ScheduleJob<TJob>(string jobKeyTag, string cronExpression) where TJob : IJob
	{
		JobKey key = new JobKey(jobKeyTag);
		IJobDetail jobDetail = JobBuilder.Create<TJob>().WithIdentity(key).Build();
		DateTime dateTime = DateTime.UtcNow.AddSeconds(10.0);
		DateTimeOffset startTimeUtc = new DateTimeOffset(dateTime);
		TriggerKey key2 = new TriggerKey(jobKeyTag + "_trigger");
		ITrigger trigger = TriggerBuilder.Create().WithIdentity(key2).StartAt(startTimeUtc)
			.WithCronSchedule(cronExpression)
			.Build();
		await _scheduler.ScheduleJob(jobDetail, trigger);
	}
}
