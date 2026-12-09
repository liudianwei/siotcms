using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.ScheduledTask.Abstractions;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.ScheduledTask.Pipelines;

public class StartLogProcessingUnit : DataProcessingUnitBase<StartLogProcessingUnitConfig>
{
	private readonly IScheduledLogService _scheduledLogService;

	private new readonly ILogger<StartLogProcessingUnit> _logger;

	public StartLogProcessingUnit(StartLogProcessingUnitConfig config, IScheduledLogService scheduledLogService, ILogger<StartLogProcessingUnit> logger)
		: base(config, (ILogger<DataProcessingUnitBase<StartLogProcessingUnitConfig>>)logger)
	{
		_scheduledLogService = scheduledLogService;
		_logger = logger;
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	protected override void Process(List<DataMessage> messages)
	{
		messages.ForEach((DataMessage message) =>
		{
			Guid guid = Guid.NewGuid();
			CreateLog(message, guid);
			Dictionary<string, object> data = new Dictionary<string, object> { { "ScheduledTaskPipelineLogId", guid } };
			ProcessFlowPayload payload = new ProcessFlowPayload
			{
				Data = data
			};
			message.UpdateProcessFlowInfo(this, payload);
		});
	}

	private void CreateLog(DataMessage message, Guid logId)
	{
		Dictionary<string, object> flowDynamicParamMap = message.GetFlowDynamicParamMap();
		bool frequent = false;
		if (flowDynamicParamMap.TryGetValue("RepeatedTaskProcessingUnitFrequent", out object value) && value is bool)
		{
			frequent = (bool)value;
		}
		Guid scheduledTaskId = Config.ScheduledTaskId;
		try
		{
			_scheduledLogService.CreateAsync(logId, scheduledTaskId, DateTime.Now, frequent).GetAwaiter().GetResult();
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "创建日志记录失败，日志ID: {LogId}, 任务ID: {TaskId}", logId, scheduledTaskId);
		}
	}
}
