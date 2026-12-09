using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class DemoUnitConfig : IDataProcessingUnitConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "Demo";

	public string GroupName { get; set; }

	public Type HandlerType => typeof(DemoUnit);

	public Dictionary<string, object> TestData { get; set; }

	public DemoUnitConfig(string id, Dictionary<string, object> testData)
	{
		ID = id;
		TestData = testData ?? new Dictionary<string, object>();
	}

	public void Check()
	{
	}
}
