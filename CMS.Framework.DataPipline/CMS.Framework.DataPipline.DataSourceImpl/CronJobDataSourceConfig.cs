using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.DataSourceImpl;

public class CronJobDataSourceConfig : IDataSourceConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "CronJob";

	public Type HandlerType => typeof(CronJobDataSource);

	public string CronExpression { get; }

	public string? Expression { get; }

	public IDictionary<string, object>? Parameters { get; }

	public CronJobDataSourceConfig(string id, string cronExpression, string? expression = null, IDictionary<string, object>? parameters = null)
	{
		ID = id;
		CronExpression = cronExpression;
		Expression = expression;
		Parameters = parameters;
	}

	public void Check()
	{
	}
}
