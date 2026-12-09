using System;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.DataSourceImpl;

public class SIOTListeningLiteDataSourceConfig : IDataSourceConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "SIOTListening";

	public Type HandlerType => typeof(SIOTListeningLiteDataSource);

	public string[] Variables { get; set; }

	public SIOTListeningLiteDataSourceConfig(string id, string[] variables)
	{
		ID = id;
		Variables = variables ?? throw new ArgumentNullException("variables");
	}

	public void Check()
	{
	}
}
