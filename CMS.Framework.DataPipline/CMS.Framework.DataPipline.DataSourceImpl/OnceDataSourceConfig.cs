using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.DataSourceImpl;

public class OnceDataSourceConfig : IDataSourceConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type { get; } = "OnceDataSource";

	public Type HandlerType { get; } = typeof(OnceDataSource);

	public int Delay { get; }

	public IDictionary<string, object>? Parameters { get; }

	public OnceDataSourceConfig(string id, int delay = 0, IDictionary<string, object?>? parameters = null)
	{
		ID = id;
		Delay = delay;
		Parameters = parameters;
	}

	public void Check()
	{
	}
}
