using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.ScheduledTask.Abstractions;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.ScheduledTask.Pipelines;

public class UpdateLogDataPool : DataPoolBase<UpdateLogDataPoolConfig>
{
	private readonly IScheduledLogService _scheduledLogService;

	private readonly ILogger<UpdateLogDataPool> _logger;

	public UpdateLogDataPool(UpdateLogDataPoolConfig config, IScheduledLogService scheduledLogService, ILogger<UpdateLogDataPool> logger)
		: base(config, (ILogger<DataPoolBase<UpdateLogDataPoolConfig>>)logger)
	{
		_scheduledLogService = scheduledLogService;
		_logger = logger;
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	protected override void Process(List<DataMessage> messages)
	{
		messages.ForEach(UpdateLog);
	}

	private void UpdateLog(DataMessage message)
	{
		DateTime now = DateTime.Now;
		Dictionary<string, object> flowDynamicParamMap = message.GetFlowDynamicParamMap();
		if (!flowDynamicParamMap.TryGetValue("ScheduledTaskPipelineLogId", out var value) || !(value is Guid guid))
		{
			_logger.LogWarning("计划任务日志ID不存在或类型不正确");
			return;
		}
		bool success = true;
		if (flowDynamicParamMap.TryGetValue("ScheduledTaskPipelineExecutionStatus", out var value2) && value2 is bool)
		{
			success = (bool)value2;
		}
		try
		{
			_scheduledLogService.UpdateAsync(guid, now, success);
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "更新计划任务日志失败,日志ID: {LogId}", guid);
		}
	}
}
