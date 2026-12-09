using System;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models.Metadata;

namespace CMS.Unit.ScheduledTask.Pipelines;

public class UpdateLogDataPoolConfig : IDataPoolConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type { get; } = "ScheduledTaskUpdateLog";

	public Type HandlerType { get; } = typeof(UpdateLogDataPool);

	public string GroupName { get; set; } = string.Empty;

	public MetadataBasicInfo? MetadataBasicInfo { get; set; }

	public UpdateLogDataPoolConfig(string id, MetadataBasicInfo? metadataBasicInfo = null)
	{
		ID = id;
		MetadataBasicInfo = metadataBasicInfo;
	}

	public void Check()
	{
	}
}
