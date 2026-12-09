using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.ScheduledTask.Abstractions;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.ScheduledTask.Pipelines;

public class TaskExecutionProcessingUnit : DataProcessingUnitBase<TaskExecutionProcessingUnitConfig>
{
	private readonly ITaskExecutor _taskExecutor;

	private new readonly ILogger<TaskExecutionProcessingUnit> _logger;

	public TaskExecutionProcessingUnit(TaskExecutionProcessingUnitConfig config, ITaskExecutor taskExecutor, ILogger<TaskExecutionProcessingUnit> logger)
		: base(config, (ILogger<DataProcessingUnitBase<TaskExecutionProcessingUnitConfig>>)logger)
	{
		_taskExecutor = taskExecutor;
		_logger = logger;
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	protected override void Process(List<DataMessage> messages)
	{
		messages.ForEach(ProcessTask);
	}

	private void ProcessTask(DataMessage message)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object> { { "ScheduledTaskPipelineExecutionStatus", true } };
		try
		{
			_taskExecutor.ExecuteAsync(Config.TaskId, Config.ActionDsl).GetAwaiter().GetResult();
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "执行计划任务{Id}失败", Config.TaskId);
			dictionary["ScheduledTaskPipelineExecutionStatus"] = false;
		}
		dictionary["Tracks"] = _taskExecutor.Tracks;
		ProcessFlowPayload payload = new ProcessFlowPayload
		{
			Data = dictionary
		};
		message.UpdateProcessFlowInfo(this, payload);
	}
}
