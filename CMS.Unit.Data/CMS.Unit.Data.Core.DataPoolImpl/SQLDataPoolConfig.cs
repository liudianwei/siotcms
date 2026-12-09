using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models.Metadata;
using CMS.Unit.Data.Core.DataProcessingUnitImpl;
using CMS.Unit.Debugs.Abstractions;

namespace CMS.Unit.Data.Core.DataPoolImpl;

public abstract class SQLDataPoolConfig<TMetadataInfo> : IDataPoolConfig, IDataPipelinePartsConfig, IDataDebugConfig where TMetadataInfo : MetadataBasicInfo
{
	public string ID { get; set; }

	public abstract string Type { get; }

	public string GroupName { get; set; }

	public MetadataBasicInfo MetadataBasicInfo { get; set; }

	public abstract Type HandlerType { get; }

	public bool ClearBeforeInsert { get; set; }

	public TMetadataInfo MetadataInfo { get; set; }

	public List<DataAggregationConfigItem>? DataAggregationConfigItems { get; set; }

	public Guid TableId { get; private set; }

	public string TableName { get; private set; }

	protected SQLDataPoolConfig(string id, TMetadataInfo metadataInfo, List<DataAggregationConfigItem>? dataAggregationConfigItems = null)
	{
		ID = id;
		MetadataBasicInfo = metadataInfo;
		MetadataInfo = metadataInfo;
		DataAggregationConfigItems = dataAggregationConfigItems;
		ClearBeforeInsert = dataAggregationConfigItems != null;
		GroupName = string.Empty;
	}

	public void Check()
	{
	}

	public void EnableDataDebug(Guid tableId, string tableName)
	{
		TableId = tableId;
		TableName = tableName;
	}
}
