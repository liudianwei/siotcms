using System;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models.Metadata;

namespace CMS.Unit.DataEvent;

public abstract class EventDataUnitConfig : IDataProcessingUnitConfig, IDataPipelinePartsConfig
{
	public const string EventType = "DataEvent";

	public string ID { get; set; } = Guid.NewGuid().ToString();

	public string Type { get; set; } = "DataEvent";

	public string GroupName { get; set; }

	public MetadataBasicInfo MetadataBasicInfo { get; set; }

	public abstract Type HandlerType { get; }

	public string ReturnVariable { get; set; }

	public void Check()
	{
	}
}
