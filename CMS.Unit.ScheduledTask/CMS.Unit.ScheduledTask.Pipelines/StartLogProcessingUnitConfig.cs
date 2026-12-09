using System;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Unit.ScheduledTask.Pipelines;

public class StartLogProcessingUnitConfig : IDataProcessingUnitConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type { get; } = "ScheduledTaskStartLog";

	public Type HandlerType { get; } = typeof(StartLogProcessingUnit);

	public string GroupName { get; set; } = string.Empty;

	public Guid ScheduledTaskId { get; }

	public StartLogProcessingUnitConfig(string id, Guid scheduledTaskId)
	{
		ID = id;
		ScheduledTaskId = scheduledTaskId;
	}

	public void Check()
	{
	}
}
