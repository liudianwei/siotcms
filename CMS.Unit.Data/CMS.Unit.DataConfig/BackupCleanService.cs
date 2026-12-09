using System;
using System.Threading.Tasks;
using CMS.Unit.DataConfig.Jobs;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using Structing.Quartz;
using Structing.Quartz.Annotations;

namespace CMS.Unit.DataConfig;

public class BackupCleanService
{
	public IServiceProvider Provider { get; }

	public BackupCleanService(IServiceProvider provider)
	{
		Provider = provider;
	}

	public async Task<IQuartzScheduleResult> StartBackupJobAsync(BackupInput input)
	{
		await StopJobAsync(input);
		BackupJobConfig jobConfiger = new BackupJobConfig(input);
		return await QuartzScheduleHelper.ScheduleAsync(Provider, jobConfiger, new InstanceQuartzScheduleArgs
		{
			JobConfiger = jobConfiger,
			JobType = typeof(BackupJob),
			Replace = true
		});
	}

	public Task<bool> StopJobAsync(TableJobInputIdentity input)
	{
		return Provider.GetRequiredService<IScheduler>().DeleteJob(new JobKey(input.Key));
	}

	public async Task<IQuartzScheduleResult> StartCleanJobAsync(CleanInput input)
	{
		await StopJobAsync(input);
		CleanJobConfig jobConfiger = new CleanJobConfig(input);
		return await QuartzScheduleHelper.ScheduleAsync(Provider, jobConfiger, new InstanceQuartzScheduleArgs
		{
			JobConfiger = jobConfiger,
			JobType = typeof(CleanJob),
			Replace = true
		});
	}
}
