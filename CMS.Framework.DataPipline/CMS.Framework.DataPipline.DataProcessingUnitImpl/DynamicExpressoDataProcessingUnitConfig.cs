using System;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public abstract class DynamicExpressoDataProcessingUnitConfig : IDataProcessingUnitConfig, IDataPipelinePartsConfig
{
	public abstract string ID { get; set; }

	public abstract string Type { get; }

	public abstract string GroupName { get; set; }

	public abstract Type HandlerType { get; }

	public string LastValueShareKey { get; set; }

	public DynamicExpressoDataProcessingUnitConfig(string lastValueShareKey)
	{
		LastValueShareKey = (string.IsNullOrEmpty(lastValueShareKey) ? Guid.NewGuid().ToString() : lastValueShareKey);
	}

	public abstract void Check();
}
