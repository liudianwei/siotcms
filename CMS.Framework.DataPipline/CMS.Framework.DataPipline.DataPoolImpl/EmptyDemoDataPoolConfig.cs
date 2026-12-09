using System;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models.Metadata;

namespace CMS.Framework.DataPipline.DataPoolImpl;

public class EmptyDemoDataPoolConfig : IDataPoolConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "Empty";

	public string GroupName { get; set; }

	public MetadataBasicInfo MetadataBasicInfo { get; set; }

	public Type HandlerType => typeof(EmptyDemoDataPool);

	public EmptyDemoDataPoolConfig(string id, MetadataBasicInfo metadataInfo = null)
	{
		ID = id;
		MetadataBasicInfo = metadataInfo;
	}

	public void Check()
	{
	}
}
