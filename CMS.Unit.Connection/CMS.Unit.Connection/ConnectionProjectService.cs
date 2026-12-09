using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.DataPipline.Services;
using CMS.Project;
using CMS.Unit.Connection.Abstractions;
using CMS.Unit.Connection.Models;
using CMS.Unit.Connection.Models.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.Connection;

public class ConnectionProjectService : AuthProjectService
{
	public const string ConnectionServiceKey = "connection";

	public override string Key => "connection";

	public override string Description => "互联服务";

	public override int Priority => 300;

	public override async Task StartAsync(IServiceProvider serviceProvider)
	{
		IConnectionService connectionService = serviceProvider.GetRequiredService<IConnectionService>();
		IEnumerable<ConnectionItem> connectionItems = await connectionService.GetConnectionItemsAsync().ConfigureAwait(continueOnCapturedContext: false);
		long[] connectionItemIds = connectionItems.Select((ConnectionItem o) => o.Id).ToArray();
		List<TableItem> tableItems = await connectionService.GetTableItemsAsync(connectionItemIds).ConfigureAwait(continueOnCapturedContext: false);
		long[] tableItemIds = (from o in tableItems
			where o.Status != StatusType.Disabled
			select o.Id).ToArray();
		(await connectionService.GetTableItemTriggersAsync(tableItemIds).ConfigureAwait(continueOnCapturedContext: false)).ForEach((TableItemTrigger item) =>
		{
			TableItem tableItem = tableItems.First((TableItem o) => o.Id == item.TableItemId);
			if (tableItem.Action != null)
			{
				ConnectionItem connectionItem = connectionItems.First((ConnectionItem o) => o.Id == tableItem.ConnectionItemId);
				connectionService.BuildDataPipeline(item, connectionItem.Id, tableItem.Id, tableItem.Action);
			}
		});
		await serviceProvider.GetRequiredService<IOpcUaService>().StartServerAsync().ConfigureAwait(continueOnCapturedContext: false);
		await base.StartAsync(serviceProvider).ConfigureAwait(continueOnCapturedContext: false);
	}

	public override async Task StopAsync(IServiceProvider serviceProvider)
	{
		serviceProvider.GetRequiredService<DataPipelineService>().ReleasePipeline("Connection");
		serviceProvider.GetRequiredService<ExecuteCacheManager>().Reset();
		serviceProvider.GetRequiredService<IOpcUaService>().StopServer();
		await base.StopAsync(serviceProvider).ConfigureAwait(continueOnCapturedContext: false);
	}
}
