using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Ao.ObjectDesign.Message;
using CMS.Environment;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Builder;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.Models.Hub;
using CMS.Unit.Alarm.Abstractions.Services;
using CMS.Unit.Alarm.Models;
using CMS.Unit.DataEvent;
using Microsoft.AspNetCore.SignalR;
using Quartz;

namespace CMS.Plugin.DataEvent.Hubs;

public class DataEventHub : Hub
{
	private readonly DataEventManager dataEventManager;

	private readonly DataPipelineFactory dataPipelineFactory;

	private readonly DataPipelineBuilder dataPipelineBuilder;

	private readonly IScheduler scheduler;

	private readonly IAlarmDataOperator alarmDataOperator;

	private readonly AppEnvironment appEnvironment;

	private readonly MonitorDataTableChangedDispatcher _monitorDataTableChangedDispatcher;

	private static readonly JsonSerializerOptions options = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	public DataEventHub(DataEventManager dataEventManager, DataPipelineFactory dataPipelineFactory, DataPipelineBuilder dataPipelineBuilder, IScheduler scheduler, IAlarmDataOperator alarmDataOperator, AppEnvironment appEnvironment, MonitorDataTableChangedDispatcher monitorDataTableChangedDispatcher)
	{
		this.dataEventManager = dataEventManager;
		this.dataPipelineFactory = dataPipelineFactory;
		this.dataPipelineBuilder = dataPipelineBuilder;
		this.scheduler = scheduler;
		this.alarmDataOperator = alarmDataOperator;
		this.appEnvironment = appEnvironment;
		_monitorDataTableChangedDispatcher = monitorDataTableChangedDispatcher;
	}

	public async Task ClearExpressionEvent()
	{
		await dataEventManager.RemoveUserAsync(Context.ConnectionId);
	}

	public async Task StopExpressionEvent(string id)
	{
		ExpressionConnectionDispatcher.Instance.Slim.Wait();
		try
		{
			ExpressionCallbackInfo entity = ExpressionConnectionDispatcher.Instance.FirstOrDefault((ExpressionCallbackInfo x) => x.ConnectionId == Context.ConnectionId && x.CallbackId == id);
			if (entity != null)
			{
				EventIdentity eventIdentity = new EventIdentity(Context.ConnectionId, id);
				await dataEventManager.StopAsync(new EventIdentity[1] { eventIdentity });
				ExpressionConnectionDispatcher.Instance.Remove(entity);
			}
		}
		finally
		{
			ExpressionConnectionDispatcher.Instance.Slim.Release();
		}
	}

	public void BeginAlarmEvent(BeginAlarmRequest request, string callbackId)
	{
		lock (AlarmConnectionDispatcher.Instance.SyncRoot)
		{
			AlarmConnectionDispatcher.Instance.Add(new AlarmCallbackInfo
			{
				CallbackId = callbackId,
				ConnectionId = Context.ConnectionId,
				Request = request
			});
		}
	}

	public void StopAlarmEvent(string callbackId)
	{
		lock (AlarmConnectionDispatcher.Instance.SyncRoot)
		{
			AlarmConnectionDispatcher.Instance.RemoveAll((AlarmCallbackInfo x) => x.CallbackId == callbackId && x.ConnectionId == Context.ConnectionId);
		}
	}

	public void BeginAlarmsEvent(BeginAlarmsRequest request, string callbackId)
	{
		AlarmsConnectionDispatcher.Instance.SyncRoot.Wait();
		try
		{
			AlarmsConnectionDispatcher.Instance.Add(new AlarmsCallbackInfo
			{
				CallbackId = callbackId,
				ConnectionId = Context.ConnectionId,
				Request = request
			});
		}
		finally
		{
			AlarmsConnectionDispatcher.Instance.SyncRoot.Release();
		}
	}

	public void StopAlarmsEvent(string callbackId)
	{
		AlarmsConnectionDispatcher.Instance.SyncRoot.Wait();
		try
		{
			AlarmsConnectionDispatcher.Instance.RemoveAll((AlarmsCallbackInfo x) => x.CallbackId == callbackId && x.ConnectionId == Context.ConnectionId);
		}
		finally
		{
			AlarmsConnectionDispatcher.Instance.SyncRoot.Release();
		}
	}

	public async Task BeginExpressionEvent(BeginExpressionRequest request, string callbackId)
	{
		ExpressionConnectionDispatcher.Instance.Slim.Wait();
		try
		{
			EventIdentity key = new EventIdentity(Context.ConnectionId, callbackId);
			if (dataEventManager.Bodys.ContainsKey(key))
			{
				await StopExpressionEvent(callbackId);
			}
			IDataEventBody<EventIdentity, DataPipeline, DataMessage, DataEventRequest> body = await dataEventManager.CreateAsync(new MyDataEventRequest(new EventIdentity(Context.ConnectionId, callbackId), dataPipelineFactory, dataPipelineBuilder)
			{
				Expression = request.Expression,
				ConditionDetail = request.Condition
			});
			await body.StartAsync();
			ExpressionConnectionDispatcher.Instance.Add(new ExpressionCallbackInfo
			{
				CallbackId = callbackId,
				ConnectionId = Context.ConnectionId,
				DataEventBody = (DataEventBody)body,
				Request = request
			});
		}
		finally
		{
			ExpressionConnectionDispatcher.Instance.Slim.Release();
		}
	}

	public async Task StopInterval(string callbackId)
	{
		await CallIntervalDispatcher.Instance.Slim.WaitAsync();
		try
		{
			CallInterval callInterval = CallIntervalDispatcher.Instance.FirstOrDefault((CallInterval x) => x.CallbackId == callbackId);
			if (callInterval != null)
			{
				await callInterval.StopAsync();
			}
		}
		finally
		{
			CallIntervalDispatcher.Instance.Slim.Release();
		}
	}

	public async Task BeginInterval(CallIntervalRequest request, string callbackId)
	{
		await CallIntervalDispatcher.Instance.Slim.WaitAsync();
		try
		{
			CallInterval inter = new CallInterval
			{
				CallbackId = callbackId,
				ConnectionId = Context.ConnectionId,
				Request = request,
				Scheduler = scheduler
			};
			await inter.StartAsync();
			CallIntervalDispatcher.Instance.Add(inter);
		}
		finally
		{
			CallIntervalDispatcher.Instance.Slim.Release();
		}
	}

	public void BeginMonitorDataTable(MonitorDataTableChangedRequest request, string callbackId)
	{
		_monitorDataTableChangedDispatcher.Add(request, Context.ConnectionId, callbackId);
	}

	public void StopMonitorDataTable(string? callbackId)
	{
		_monitorDataTableChangedDispatcher.Remove(Context.ConnectionId, callbackId);
	}

	public override async Task OnDisconnectedAsync(Exception? exception)
	{
		lock (AlarmConnectionDispatcher.Instance.SyncRoot)
		{
			AlarmConnectionDispatcher.Instance.RemoveAll((AlarmCallbackInfo x) => x.ConnectionId == Context.ConnectionId);
		}
		lock (AlarmsConnectionDispatcher.Instance.SyncRoot)
		{
			AlarmsConnectionDispatcher.Instance.RemoveAll((AlarmsCallbackInfo x) => x.ConnectionId == Context.ConnectionId);
		}
		ExpressionConnectionDispatcher.Instance.Slim.Wait();
		try
		{
			List<ExpressionCallbackInfo> removes = ExpressionConnectionDispatcher.Instance.Where((ExpressionCallbackInfo x) => x.ConnectionId == Context.ConnectionId).ToList();
			foreach (ExpressionCallbackInfo item in removes)
			{
				item.DataEventBody.Dispose();
			}
			ExpressionConnectionDispatcher.Instance.RemoveAll((ExpressionCallbackInfo x) => removes.Contains(x));
		}
		finally
		{
			ExpressionConnectionDispatcher.Instance.Slim.Release();
		}
		await CallIntervalDispatcher.Instance.Slim.WaitAsync();
		try
		{
			List<CallInterval> removes2 = CallIntervalDispatcher.Instance.Where((CallInterval x) => x.ConnectionId == Context.ConnectionId).ToList();
			foreach (CallInterval item2 in removes2)
			{
				await item2.StopAsync();
			}
			CallIntervalDispatcher.Instance.RemoveAll((CallInterval x) => removes2.Contains(x));
		}
		finally
		{
			CallIntervalDispatcher.Instance.Slim.Release();
		}
		StopMonitorDataTable(null);
		await base.OnDisconnectedAsync(exception);
	}

	[HubMethodName("on")]
	public async Task On(OnClientInputs input)
	{
		if (string.Equals("BeginAlarmEvent", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			BeginAlarmRequest beginAlarmRequest = input.Params.Deserialize<BeginAlarmRequest>(options);
			BeginAlarmEvent(beginAlarmRequest, input.CallbackId);
			AlarmTriggerState alarmTriggerState = alarmDataOperator.GetAlarmTriggerState(beginAlarmRequest.AlarmPointID);
			if (beginAlarmRequest.Immediate && alarmTriggerState == beginAlarmRequest.State)
			{
				await Clients.Caller.SendAsync(input.CallbackId, new
				{
					triggerState = (int)beginAlarmRequest.State
				});
			}
		}
		else if (string.Equals("BeginExpressionEvent", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			BeginExpressionRequest request = input.Params.Deserialize<BeginExpressionRequest>(options);
			await BeginExpressionEvent(request, input.CallbackId);
		}
		else if (string.Equals("BeginInterval", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			CallIntervalRequest request2 = input.Params.Deserialize<CallIntervalRequest>(options);
			await BeginInterval(request2, input.CallbackId);
		}
		else if (string.Equals("BeginAlarmsEvent", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			BeginAlarmsRequest req = input.Params.Deserialize<BeginAlarmsRequest>(options);
			BeginAlarmsEvent(req, input.CallbackId);
			if (!req.Immediate)
			{
				return;
			}
			string[] alarmPointIDs = req.AlarmPointIDs;
			foreach (string alarmPointID in alarmPointIDs)
			{
				if (alarmDataOperator.GetAlarmTriggerState(alarmPointID) == req.State)
				{
					await Clients.Caller.SendAsync(input.CallbackId, new
					{
						isAll = req.All,
						isAny = !req.All
					});
				}
			}
		}
		else if (string.Equals("Environment", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			await SendEnvironmentAsync(Context.ConnectionId, input.CallbackId);
		}
		else if (string.Equals("BeginMonitorDataTable", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			MonitorDataTableChangedRequest request3 = input.Params.Deserialize<MonitorDataTableChangedRequest>(options);
			BeginMonitorDataTable(request3, input.CallbackId);
		}
	}

	[HubMethodName("off")]
	public async Task Off(OffClientInputs input)
	{
		if (string.Equals("BeginAlarmEvent", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			StopAlarmEvent(input.CallbackId);
		}
		else if (string.Equals("BeginExpressionEvent", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			await StopExpressionEvent(input.CallbackId);
		}
		else if (string.Equals("BeginInterval", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			await StopInterval(input.CallbackId);
		}
		else if (string.Equals("BeginAlarmsEvent", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			StopAlarmsEvent(input.CallbackId);
		}
		else if (string.Equals("BeginMonitorDataTable", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			StopMonitorDataTable(input.CallbackId);
		}
	}

	private async Task SendEnvironmentAsync(string connectionId, string? callbackId = null)
	{
		await Clients.Client(connectionId).SendAsync(callbackId ?? "Environment", appEnvironment);
	}
}
