using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.Connection.Abstractions;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Connection.DataProcessingUnitImpl;

public class ConnectionServiceUnit : DataProcessingUnitBase<ConnectionServiceUnitConfig>
{
	private readonly IConnectionService _connectionService;

	protected override void Process(List<DataMessage> messages)
	{
		messages.ForEach((DataMessage p) =>
		{
			(bool, string) result = _connectionService.ActionAsync(Config.ConnectionItemId, Config.TableItemId, Config.TableItemAction, isBackground: true, isTest: false).GetAwaiter().GetResult();
			p.UpdateProcessFlowInfo(this, new ProcessFlowPayload
			{
				Data = new Dictionary<string, object> { { "Result", result } }
			});
		});
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public ConnectionServiceUnit(ConnectionServiceUnitConfig config, IConnectionService connectionService, ILogger<ConnectionServiceUnit> logger)
		: base(config, (ILogger<DataProcessingUnitBase<ConnectionServiceUnitConfig>>)logger)
	{
		_connectionService = connectionService ?? throw new ArgumentNullException("connectionService");
	}
}
