using System;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Unit.ScheduledTask.Pipelines;

public class DebugDataProcessingUnitConfig : IDataProcessingUnitConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type { get; } = "DebugData";

	public Type HandlerType { get; } = typeof(DebugDataProcessingUnit);

	public string GroupName { get; set; }

	public Guid TaskId { get; set; }

	public string Name { get; set; }

	public int DataType { get; set; }

	public DebugDataProcessingUnitConfig(string id, Guid taskId, string name, int dataType)
	{
		ID = id;
		TaskId = taskId;
		Name = name;
		DataType = dataType;
	}

	public void Check()
	{
	}
}
