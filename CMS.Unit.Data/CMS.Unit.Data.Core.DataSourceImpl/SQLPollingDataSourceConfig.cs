using System;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models.Metadata;

namespace CMS.Unit.Data.Core.DataSourceImpl;

public abstract class SQLPollingDataSourceConfig<TMetadataInfo> : IDataSourceConfig, IDataPipelinePartsConfig where TMetadataInfo : MetadataBasicInfo
{
	public string ID { get; set; }

	public string Type => "MySQL";

	public abstract Type HandlerType { get; }

	public TMetadataInfo MetadataInfo { get; set; }

	public int InvokeInterval { get; set; }

	public SQLPollingDataSourceConfig(string id, TMetadataInfo metadataInfo, int invokeInterval)
	{
		ID = id;
		MetadataInfo = metadataInfo;
		InvokeInterval = invokeInterval;
	}

	public virtual void Check()
	{
	}
}
