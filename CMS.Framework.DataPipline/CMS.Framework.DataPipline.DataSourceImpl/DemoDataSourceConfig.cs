using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.DataSourceImpl;

public class DemoDataSourceConfig : IDataSourceConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "Demo";

	public Type HandlerType => typeof(DemoDataSource);

	public int InvokeInterval { get; set; }

	public Dictionary<string, object> TestData { get; set; }

	public DemoDataSourceConfig(string id, int invokeInterval, Dictionary<string, object> testData)
	{
		ID = id;
		InvokeInterval = invokeInterval;
		TestData = testData ?? new Dictionary<string, object>();
	}

	public void Check()
	{
	}
}
