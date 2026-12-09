using System;
using System.Threading.Tasks;
using CMS.Project.Abstractions;
using Quartz;

namespace CMS.Unit.Authority.Jobs;

public class ScheduleJobService
{
	private const string ResetLockJobKey = "ResetLockJob";

	private const string ClearLoginFailJobKey = "ClearLoginFailJob";

	private readonly IScheduler _scheduler;

	private readonly IProjectRunner _projectRunner;

	public ScheduleJobService(IScheduler scheduler, IProjectRunner projectRunner)
	{
		_scheduler = scheduler;
		_projectRunner = projectRunner;
		_projectRunner.CurrentStateChanged += OnProjectStateChanged;
	}

	public async Task Start()
	{
		await ScheduleJob<ResetLockJob>("ResetLockJob", "4 * * * * ?");
		await ScheduleJob<ClearLoginFailJob>("ClearLoginFailJob", "5 * * * * ?");
	}

	public async Task Stop()
	{
		await _scheduler.DeleteJob(new JobKey("ResetLockJob"));
		await _scheduler.DeleteJob(new JobKey("ClearLoginFailJob"));
	}

	private void OnProjectStateChanged(ProjectState state)
	{
		switch (state)
		{
		case ProjectState.Started:
			Start();
			break;
		case ProjectState.Stopped:
			Stop();
			break;
		}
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
