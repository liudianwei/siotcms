using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.Framework.AspNetCore.Models.SignalR;
using CMS.Plugin.DataEvent.Hubs;
using CMS.Unit.Alarm.Abstractions.Event;
using CMS.Unit.Alarm.Abstractions.Services;
using CMS.Unit.DataEvent;
using CMS.Unit.StaticStore;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using SYC.Plugin;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.DataEvent;

[EnableApplicationPart]
public class DataEventPlugin : PluginEntry
{
	private IServiceProvider provider;

	public override void Register(IRegisteContext context)
	{
		context.Services.AddSingleton<DataEventManager>();
		context.Services.AddTransient<SendToClientEventDataUnit>();
		context.Services.AddTransient<SendToClientEventDataUnit>();
		context.Services.AddScoped<EventStoreService<ConfigDbContext>>();
		context.Services.AddSingleton<MonitorDataTableChangedDispatcher>();
		context.Services.AddSingleton<MonitorDataTableChangedDataPipelineEventHandler>();
		context.Services.AddSingleton(new SignalREntrity(typeof(DataEventHub), "/hubs/v1/dataevent"));
		context.Services.AddScoped<CallIntervalJob>();
		base.Register(context);
	}

	public override Task ReadyAsync(IReadyContext context)
	{
		provider = context.Provider;
		context.GetRequiredService<VariableAlarmEventHandler>().OnVariableAlarmEvent += OnAlarmHandlerVariableAlarmEvent;
		return base.ReadyAsync(context);
	}

	private async void OnAlarmHandlerVariableAlarmEvent(VariableAlarmEvent obj)
	{
		using IServiceScope scope = provider.CreateScope();
		List<AlarmCallbackInfo> list = null;
		lock (AlarmConnectionDispatcher.Instance.SyncRoot)
		{
			list = AlarmConnectionDispatcher.Instance.Where((AlarmCallbackInfo x) => x.Request.State == obj.TriggerState && x.Request.AlarmPointID == obj.AlarmPointID).ToList();
		}
		IHubContext<DataEventHub> ctx = scope.ServiceProvider.GetRequiredService<IHubContext<DataEventHub>>();
		if (list.Count != 0)
		{
			foreach (AlarmCallbackInfo item2 in list)
			{
				await ctx.Clients.Client(item2.ConnectionId).SendAsync(item2.CallbackId, new
				{
					triggerState = (int)obj.TriggerState
				});
			}
		}
		IAlarmDataOperator @operator = scope.ServiceProvider.GetRequiredService<IAlarmDataOperator>();
		AlarmsConnectionDispatcher.Instance.SyncRoot.Wait();
		try
		{
			HashSet<string> set = new HashSet<string>();
			foreach (AlarmsCallbackInfo item in AlarmsConnectionDispatcher.Instance)
			{
				if (!Enumerable.Contains(item.Request.AlarmPointIDs, obj.AlarmPointID))
				{
					continue;
				}
				if (item.Request.All)
				{
					if (item.Request.AlarmPointIDs.All((string x) => item.Request.State == @operator.GetAlarmTriggerState(x)))
					{
						await ctx.Clients.Client(item.ConnectionId).SendAsync(item.CallbackId, new
						{
							isAll = true,
							isAny = false
						});
					}
				}
				else if (obj.TriggerState == item.Request.State && set.Add(item.CallbackId))
				{
					await ctx.Clients.Client(item.ConnectionId).SendAsync(item.CallbackId, new
					{
						isAll = false,
						isAny = true
					});
				}
			}
		}
		finally
		{
			AlarmsConnectionDispatcher.Instance.SyncRoot.Release();
		}
	}
}
