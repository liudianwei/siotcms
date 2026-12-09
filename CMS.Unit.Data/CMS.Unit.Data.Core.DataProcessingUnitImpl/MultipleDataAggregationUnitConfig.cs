using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models.Metadata;

namespace CMS.Unit.Data.Core.DataProcessingUnitImpl;

public class MultipleDataAggregationUnitConfig : IDataProcessingUnitConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "MultipleDataAggregation";

	public string GroupName { get; set; }

	public Type HandlerType => typeof(MultipleDataAggregationUnit);

	public MetadataBasicInfo MetadataInfo { get; set; }

	public List<DataAggregationConfigItem> DataAggregationConfigItems { get; set; }

	public string AggregationTable { get; set; }

	public string DatabaseName { get; set; }

	public MultipleDataAggregationUnitConfig(string id, MetadataBasicInfo metadataInfo, List<DataAggregationConfigItem> dataAggregationConfigItems, string aggregationTable, string databaseName)
	{
		ID = id;
		MetadataInfo = metadataInfo;
		DataAggregationConfigItems = dataAggregationConfigItems;
		AggregationTable = aggregationTable;
		DatabaseName = databaseName;
		GroupName = string.Empty;
	}

	public void Check()
	{
	}
}
