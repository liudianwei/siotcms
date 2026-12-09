using System;
using System.Threading.Tasks;
using CMS.Framework.Models.Hub;
using Quartz;

namespace CMS.Plugin.DataEvent.Hubs;

public class CallInterval : CallbackInfo
{
	public IScheduler Scheduler { get; set; }

	public CallIntervalRequest Request { get; set; }

	public async Task StartAsync()
	{
		IJobDetail jobDetail = JobBuilder.Create<CallIntervalJob>().UsingJobData(new JobDataMap { [CallIntervalJob.RequestKey] = this }).WithIdentity(CallbackId)
			.Build();
		ITrigger trigger = TriggerBuilder.Create().StartAt(Request.StartTime).EndAt(Request.EndTime)
			.WithSimpleSchedule((SimpleScheduleBuilder builder) =>
			{
				switch (Request.IntervalType)
				{
				case CallIntervalTypes.Second:
					builder.WithInterval(TimeSpan.FromSeconds(Request.Interval));
					break;
				case CallIntervalTypes.Minute:
					builder.WithInterval(TimeSpan.FromMinutes(Request.Interval));
					break;
				case CallIntervalTypes.Hour:
					builder.WithInterval(TimeSpan.FromHours(Request.Interval));
					break;
				case CallIntervalTypes.Day:
					builder.WithInterval(TimeSpan.FromDays(Request.Interval));
					break;
				}
				builder.RepeatForever();
			})
			.Build();
		await Scheduler.ScheduleJob(jobDetail, trigger);
	}

	public async Task StopAsync()
	{
		await Scheduler.DeleteJob(new JobKey(CallbackId));
	}
}
