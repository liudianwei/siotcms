using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.EventBus.Abstractions;
using CMS.Framework.DataPipline;
using CMS.Framework.Models.Hub;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Quartz.Util;
using SYC.Threading;

namespace CMS.Plugin.DataEvent.Hubs;

/// <summary>
/// 监视数据表变化的分发器.
/// </summary>
public class MonitorDataTableChangedDispatcher : ConnectionDispatcher<MonitorDataTableChangedCallbackInfo>
{
	private readonly IHubContext<DataEventHub> _hub;

	private readonly ILogger<MonitorDataTableChangedDispatcher> _logger;

	private readonly IEventBus _eventBus;

	private List<string> ChangedTableIds = new List<string>();

	private object SyncRoot { get; } = new object();

	/// <summary>
	///
	/// </summary>
	/// <param name="eventBus"></param>
	/// <param name="hub"></param>
	/// <param name="logger"></param>
	public MonitorDataTableChangedDispatcher(IEventBus eventBus, IHubContext<DataEventHub> hub, ILogger<MonitorDataTableChangedDispatcher> logger)
	{
		_eventBus = eventBus;
		_hub = hub;
		_logger = logger;
		_eventBus.Subscribe<DataPipelineEvent, MonitorDataTableChangedDataPipelineEventHandler>();
		int num = 1000;
		_logger.LogInformation($"监视数据表变化线程开始推送，推送间隔：{num}ms");
		new BackgroundThreadHelper(TimeSpan.FromMilliseconds(num), () =>
		{
			FlushThreadFuncAsync().GetAwaiter().GetResult();
		}).Start();
	}

	/// <summary>
	/// 添加新的监听
	/// </summary>
	/// <param name="request"></param>
	/// <param name="connectionId"></param>
	/// <param name="callbackId"></param>
	public void Add(MonitorDataTableChangedRequest request, string connectionId, string callbackId)
	{
		lock (SyncRoot)
		{
			LogTrace(connectionId, callbackId, "添加");
			Add(new MonitorDataTableChangedCallbackInfo
			{
				CallbackId = callbackId,
				ConnectionId = connectionId,
				Request = request
			});
		}
	}

	/// <summary>
	/// 移除监听.
	/// </summary>
	/// <param name="connectionId"></param>
	/// <param name="callbackId"></param>
	public void Remove(string connectionId, string? callbackId)
	{
		lock (SyncRoot)
		{
			LogTrace(connectionId, callbackId, "移除");
			RemoveAll((MonitorDataTableChangedCallbackInfo e) => e.ConnectionId == connectionId && (callbackId.IsNullOrWhiteSpace() || e.CallbackId == callbackId));
		}
	}

	/// <summary>
	/// 添加变更的表标识.
	/// </summary>
	/// <param name="tableId"></param>
	public void AddChangedTableId(string tableId)
	{
		if (tableId.IsNullOrWhiteSpace())
		{
			return;
		}
		lock (SyncRoot)
		{
			if (!ChangedTableIds.Contains(tableId))
			{
				LogTrace(null, null, "数据表变更：" + tableId);
				ChangedTableIds.Add(tableId);
			}
		}
	}

	private async Task FlushThreadFuncAsync()
	{
		try
		{
			List<string> list;
			lock (SyncRoot)
			{
				list = ChangedTableIds.ToList();
				ChangedTableIds.Clear();
			}
			if (list.Count <= 0)
			{
				return;
			}
			List<MonitorDataTableChangedCallbackInfo> callbackInfos = this.ToList();
			if (callbackInfos.Count <= 0)
			{
				return;
			}
			foreach (string item in list)
			{
				foreach (MonitorDataTableChangedCallbackInfo item2 in callbackInfos.Where((MonitorDataTableChangedCallbackInfo e) => e.Request.Contains(item)))
				{
					var anon = new
					{
						ChangedTableIds = list,
						SendTime = DateTime.Now
					};
					LogTrace(item2.ConnectionId, item2.CallbackId, anon);
					await _hub.Clients.Client(item2.ConnectionId).SendAsync(item2.CallbackId, anon);
				}
			}
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "监视数据表推送出现异常");
		}
	}

	private void LogTrace(string? connectionId, string? callBackId, object? message)
	{
		if (_logger.IsEnabled(LogLevel.Trace))
		{
			bool flag = ((message == null || message is string) ? true : false);
			string value = ((!flag) ? JsonConvert.SerializeObject(message) : message?.ToString());
			_logger.LogTrace($"ConnectionId:{connectionId}, CallBackId:{callBackId} Message:{value}");
		}
	}
}
