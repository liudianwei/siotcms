using System;
using System.Threading.Tasks;
using CMS.Supervisor.Services;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace CMS.Supervisor.Api;

/// <summary>
/// 前端日志收集 Hub。前端连接此 Hub 后，服务端可通过 IHubContext 推送 "CollectFrontendLog" 事件。
/// </summary>
public class FrontendLogHub : Hub
{
	private readonly IFrontendLogCollectorService _collector;

	private readonly ILogger<FrontendLogHub> _logger;

	public FrontendLogHub(IFrontendLogCollectorService collector, ILogger<FrontendLogHub> logger)
	{
		_collector = collector;
		_logger = logger;
	}

	public override Task OnConnectedAsync()
	{
		_collector.OnClientConnected();
		string text = Context.GetHttpContext()?.Connection.RemoteIpAddress?.ToString() ?? "unknown";
		_logger.LogInformation("前端日志 Hub 已连接 | ConnectionId: {ConnectionId} | IP: {Ip}", Context.ConnectionId, text);
		return base.OnConnectedAsync();
	}

	public override Task OnDisconnectedAsync(Exception? exception)
	{
		_collector.OnClientDisconnected();
		if (exception == null)
		{
			_logger.LogInformation("前端日志 Hub 已断开 | ConnectionId: {ConnectionId}", Context.ConnectionId);
		}
		else
		{
			_logger.LogWarning(exception, "前端日志 Hub 异常断开 | ConnectionId: {ConnectionId}", Context.ConnectionId);
		}
		return base.OnDisconnectedAsync(exception);
	}
}
