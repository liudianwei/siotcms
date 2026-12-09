using System;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models.Metadata;

namespace CMS.Framework.DataPipline.DataPoolImpl;

public class DemoDataPoolConfig : IDataPoolConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "Demo";

	public string GroupName { get; set; }

	public MetadataBasicInfo MetadataBasicInfo { get; set; }

	public Type HandlerType => typeof(DemoDataPool);

	public DemoDataPoolConfig(string id, MetadataBasicInfo metadataInfo = null)
	{
		ID = id;
		MetadataBasicInfo = metadataInfo;
	}

	public void Check()
	{
	}
}
