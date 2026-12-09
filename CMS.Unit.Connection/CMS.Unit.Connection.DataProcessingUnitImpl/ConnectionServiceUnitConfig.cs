using System;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Unit.Connection.Models;

namespace CMS.Unit.Connection.DataProcessingUnitImpl;

public class ConnectionServiceUnitConfig : IDataProcessingUnitConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "ConnectionService";

	public string GroupName { get; set; }

	public Type HandlerType => typeof(ConnectionServiceUnit);

	public long ConnectionItemId { get; set; }

	public long TableItemId { get; set; }

	public TableItemAction TableItemAction { get; set; }

	public ConnectionServiceUnitConfig(string id, long connectionItemId, long tableItemId, TableItemAction tableItemAction)
	{
		ID = id;
		ConnectionItemId = connectionItemId;
		TableItemId = tableItemId;
		TableItemAction = tableItemAction;
	}

	public void Check()
	{
	}
}
