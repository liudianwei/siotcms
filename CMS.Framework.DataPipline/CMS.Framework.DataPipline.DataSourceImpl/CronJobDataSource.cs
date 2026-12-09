using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.Logging;
using Quartz;

namespace CMS.Framework.DataPipline.DataSourceImpl;

public class CronJobDataSource : DataSourceBase<CronJobDataSourceConfig>, IRunningControl
{
	private class InnerJob : IJob
	{
		private readonly IExpressionExecutor _expressionExecutor;

		private readonly CronJobDataSourceFactory _cronJobDataSourceFactory;

		private readonly ILogger<InnerJob> _logger;

		public InnerJob(IExpressionExecutor expressionExecutor, CronJobDataSourceFactory cronJobDataSourceFactory, ILogger<InnerJob> logger)
		{
			_expressionExecutor = expressionExecutor;
			_cronJobDataSourceFactory = cronJobDataSourceFactory;
			_logger = logger;
		}

		public async Task Execute(IJobExecutionContext context)
		{
			string id = context.JobDetail.JobDataMap.GetString("ID");
			CronJobDataSource dataSource = _cronJobDataSourceFactory.Get(id);
			string expression = dataSource.Config.Expression;
			if (!string.IsNullOrWhiteSpace(expression))
			{
				bool.TryParse((await _expressionExecutor.ExecuteAsync(expression)).ToString(), out var result);
				if (!result)
				{
					return;
				}
			}
			DataMessage dataMessage = new DataMessage(dataSource.Config);
			dataMessage.AddProcessFlowInfo(dataSource);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (dataSource.Config.Parameters != null)
			{
				foreach (var (key, value) in dataSource.Config.Parameters)
				{
					dictionary.Add(key, value);
				}
			}
			dataMessage.UpdateProcessFlowInfo(dataSource, new ProcessFlowPayload
			{
				Data = dictionary
			});
			if (_logger.IsEnabled(LogLevel.Trace))
			{
				_logger.LogTrace("【" + dataSource.ID + "】Invoked," + dataMessage.ToJsonString());
			}
			dataSource.PublishDataMessage(dataMessage);
		}
	}

	private readonly IScheduler _scheduler;

	private readonly CronJobDataSourceFactory _cronJobDataSourceFactory;

	public CronJobDataSource(CronJobDataSourceConfig config, PubSubClient pubSubClient, IScheduler scheduler, CronJobDataSourceFactory cronJobDataSourceFactory)
		: base(config, pubSubClient)
	{
		_scheduler = scheduler;
		_cronJobDataSourceFactory = cronJobDataSourceFactory;
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public new void Start()
	{
		base.Start();
		_cronJobDataSourceFactory.Add(this);
		JobKey key = new JobKey(Config.ID);
		IJobDetail jobDetail = JobBuilder.Create<InnerJob>().WithIdentity(key).UsingJobData("ID", ID)
			.Build();
		DateTime dateTime = DateTime.UtcNow.AddSeconds(10.0);
		DateTimeOffset startTimeUtc = new DateTimeOffset(dateTime);
		TriggerKey key2 = new TriggerKey(Config.ID + "_trigger");
		ITrigger trigger = TriggerBuilder.Create().WithIdentity(key2).StartAt(startTimeUtc)
			.WithCronSchedule(Config.CronExpression)
			.Build();
		_scheduler.ScheduleJob(jobDetail, trigger).GetAwaiter().GetResult();
	}

	public new void Stop()
	{
		JobKey jobKey = new JobKey(Config.ID);
		_scheduler.DeleteJob(jobKey).GetAwaiter().GetResult();
		_cronJobDataSourceFactory.Remove(ID);
		base.Stop();
	}
}
