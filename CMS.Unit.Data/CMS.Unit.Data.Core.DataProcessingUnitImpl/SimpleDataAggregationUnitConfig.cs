using System;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models.Metadata;

namespace CMS.Unit.Data.Core.DataProcessingUnitImpl;

public class SimpleDataAggregationUnitConfig : IDataProcessingUnitConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "SimpleDataAggregation";

	public string GroupName { get; set; }

	public Type HandlerType => typeof(SimpleDataAggregationUnit);

	public MetadataBasicInfo MetadataInfo { get; set; }

	public DataAggregationConfigItem DataAggregationConfigItem { get; set; }

	public SimpleDataAggregationUnitConfig(string id, MetadataBasicInfo metadataInfo, DataAggregationConfigItem dataAggregationConfigItem)
	{
		ID = id;
		MetadataInfo = metadataInfo;
		DataAggregationConfigItem = dataAggregationConfigItem;
		GroupName = string.Empty;
	}

	public void Check()
	{
	}
}
