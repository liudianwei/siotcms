using System;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Unit.ScheduledTask.Pipelines;

public class TaskExecutionProcessingUnitConfig : IDataProcessingUnitConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type { get; } = "ScheduledTaskExecution";

	public Type HandlerType { get; } = typeof(TaskExecutionProcessingUnit);

	public string GroupName { get; set; } = string.Empty;

	public string ActionDsl { get; }

	public Guid TaskId { get; }

	public TaskExecutionProcessingUnitConfig(string id, string actionDsl, Guid taskId)
	{
		ID = id;
		ActionDsl = actionDsl;
		TaskId = taskId;
	}

	public void Check()
	{
	}
}
