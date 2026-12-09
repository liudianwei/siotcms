using System;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class EnvironmentUnitConfig : IDataProcessingUnitConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "Environment";

	public string GroupName { get; set; }

	public Type HandlerType => typeof(EnvironmentUnit);

	public EnvironmentUnitConfig(string id)
	{
		ID = id;
	}

	public void Check()
	{
	}
}
