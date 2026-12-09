using System;
using System.Collections.Generic;
using System.Linq;
using Autofac;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Plugin.DataEvent.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.DataEvent;

public class SendToClientEventDataUnit : DataProcessingUnitBase<SendToClientEventDataUnitConfig>, IDisposable
{
	private readonly ILifetimeScope scope;

	public SendToClientEventDataUnit(SendToClientEventDataUnitConfig config, ILifetimeScope scope, ILogger<SendToClientEventDataUnit> logger)
		: base(config, (ILogger<DataProcessingUnitBase<SendToClientEventDataUnitConfig>>)logger)
	{
		this.scope = scope;
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public void Dispose()
	{
		scope.Dispose();
		GC.SuppressFinalize(this);
	}

	protected override async void Process(List<DataMessage> messages)
	{
		IHubContext<DataEventHub> hub = scope.Resolve<IHubContext<DataEventHub>>();
		ExpressionConnectionDispatcher.Instance.Slim.Wait();
		try
		{
			List<ExpressionCallbackInfo> list = ExpressionConnectionDispatcher.Instance.Where((ExpressionCallbackInfo x) => x.CallbackId == Config.Identity.Id).ToList();
			foreach (ExpressionCallbackInfo item in list)
			{
				await hub.Clients.Client(item.ConnectionId).SendAsync(item.CallbackId, new OnReceivedExpressionEventArgs
				{
					Id = item.Request.Id
				});
			}
		}
		finally
		{
			ExpressionConnectionDispatcher.Instance.Slim.Release();
		}
	}
}
