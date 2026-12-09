using System;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Unit.Data.Core.DataSourceImpl;

public class TableCompleteDataSourceConfig : IDataSourceConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "TableComplete";

	public Type HandlerType => typeof(TableCompleteDataSource);

	public string MetadataInfoID { get; set; }

	public TableCompleteDataSourceConfig(string id, string metadataInfoID)
	{
		ID = id;
		MetadataInfoID = metadataInfoID;
	}

	public void Check()
	{
	}
}
