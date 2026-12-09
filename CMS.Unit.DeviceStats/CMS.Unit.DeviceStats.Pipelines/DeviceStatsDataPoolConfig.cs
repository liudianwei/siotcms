using System;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models.Metadata;

namespace CMS.Unit.DeviceStats.Pipelines;

public class DeviceStatsDataPoolConfig : IDataPoolConfig, IDataPipelinePartsConfig
{
	public Type HandlerType => typeof(DeviceStatsDataPool);

	public string ID { get; set; }

	public string Type => "DeviceStatsDataPool";

	public string GroupName { get; set; }

	public MetadataBasicInfo MetadataBasicInfo { get; set; }

	public DeviceStatsDataPoolConfig(string id, string groupName, MetadataBasicInfo metadataInfo = null)
	{
		ID = id;
		GroupName = groupName;
		MetadataBasicInfo = metadataInfo;
	}

	public void Check()
	{
	}
}
