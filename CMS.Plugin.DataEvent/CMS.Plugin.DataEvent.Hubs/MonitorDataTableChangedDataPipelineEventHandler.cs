using CMS.EventBus.Abstractions;
using CMS.Framework.DataPipline;

namespace CMS.Plugin.DataEvent.Hubs;

public class MonitorDataTableChangedDataPipelineEventHandler : IIntegrationEventHandlerSync<DataPipelineEvent>, IIntegrationEventHandlerSync, IIntegrationEventHandler<DataPipelineEvent>, IIntegrationEventHandler
{
	private readonly MonitorDataTableChangedDispatcher _monitorDataTableChangedDispatcher;

	public MonitorDataTableChangedDataPipelineEventHandler(MonitorDataTableChangedDispatcher monitorDataTableChangedDispatcher)
	{
		_monitorDataTableChangedDispatcher = monitorDataTableChangedDispatcher;
	}

	public void HandleSync(DataPipelineEvent @event)
	{
		if ((object)@event != null && @event.Topic?.StartsWith("TableChanged#") == true)
		{
			string tableId = @event.Topic.Substring(13);
			_monitorDataTableChangedDispatcher.AddChangedTableId(tableId);
		}
	}
}
