using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.RuntimeVariable.Hubs;

public class VariablesHub : Hub
{
	public const string VariablesChangeHubName = "variablesChange";

	public const string VariablesKeepAliveHubName = "variablesKeepAlive";

	private readonly SendVariableChangedCache _sendCache;

	private readonly SendVariableChangedService _sendService;

	private readonly ClientInfoService _clientInfoService;

	private readonly IVariableQueryService _queryService;

	private readonly IVariableDataCachePool _cachePool;

	private readonly IVariableSessionService _sessionService;

	private readonly ILogger _logger;

	private static ConcurrentDictionary<string, string?> _clientStartTimeCache = new ConcurrentDictionary<string, string>();

	public VariablesHub(IVariableQueryService queryService, IVariableDataCachePool cachePool, ILogger<VariablesHub> logger, SendVariableChangedCache sendCache, ClientInfoService clientInfoService, IVariableSessionService sessionService, SendVariableChangedService sendService)
	{
		_logger = logger;
		_sendCache = sendCache;
		_clientInfoService = clientInfoService;
		_sessionService = sessionService;
		_sendService = sendService;
		_queryService = queryService;
		_cachePool = cachePool;
	}

	public override async Task OnConnectedAsync()
	{
		string clientId = GetClientId();
		string clientStartTime = GetClientStartTime();
		string connectionId = Context.ConnectionId;
		_logger.LogInformation("Client connected: {clientId}, {clientStartTime}, {connectionId}", clientId, clientStartTime, connectionId);
		if (!string.IsNullOrWhiteSpace(clientId))
		{
			if (!_clientStartTimeCache.TryGetValue(clientId, out string value) || string.IsNullOrWhiteSpace(value) || value != clientStartTime)
			{
				VarTag[] source = await _queryService.FindTagListAsync();
				await _sendService.SendInitValuesAsync(source.Select((VarTag x) => x.ToInfo()), clientId, connectionId);
			}
			_clientStartTimeCache.AddOrUpdate(clientId, clientStartTime, (string key, string? oldValue) => clientStartTime);
			_sendCache.AddClientConnection(clientId, connectionId);
			UpdateClientInfo(clientId);
		}
		await base.OnConnectedAsync();
	}

	public override Task OnDisconnectedAsync(Exception? exception)
	{
		string clientId = GetClientId();
		string connectionId = Context.ConnectionId;
		_logger.LogInformation("Client disconnected: {clientId}, {connectionId}", clientId, connectionId);
		if (!string.IsNullOrWhiteSpace(clientId) && !string.IsNullOrWhiteSpace(connectionId))
		{
			_sendCache.RemoveClientConnection(clientId, connectionId);
		}
		return base.OnDisconnectedAsync(exception);
	}

	[HubMethodName("variablesKeepAlive")]
	public async Task<bool> OnReceivedVariableKeepAliveAsync(VariableHubCaller caller)
	{
		if (caller.Type == null || !caller.Caller.HasValue)
		{
			_logger.LogWarning("OnReceivedVariableKeepAliveAsync called with null caller.");
			return false;
		}
		try
		{
			long? viewId = caller.Caller.Value;
			SessionIdentity sessionIdentity = new SessionIdentity(SessionType.View, null, null, viewId);
			string value = default;
			if ((caller.Args?.TryGetValue("variables", out value) ?? false) && !string.IsNullOrEmpty(value))
			{
				string[] variables = value.Split(';', StringSplitOptions.RemoveEmptyEntries);
				return (await _sessionService.HeartbeatAsync(sessionIdentity, variables)).IsActive;
			}
			return (await _sessionService.HeartbeatAsync(sessionIdentity)).IsActive;
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error in OnReceivedVariableKeepAliveAsync: {message}", ex.Message);
			return false;
		}
	}

	private void UpdateClientInfo(string clientId)
	{
		IPAddress iPAddress = Context.GetHttpContext()?.Connection.RemoteIpAddress;
		if (iPAddress == null)
		{
			return;
		}
		string ip = string.Empty;
		if (iPAddress.IsIPv4MappedToIPv6)
		{
			ip = iPAddress.MapToIPv4().ToString();
		}
		else
		{
			AddressFamily addressFamily = iPAddress.AddressFamily;
			if ((addressFamily == AddressFamily.InterNetwork || addressFamily == AddressFamily.InterNetworkV6) ? true : false)
			{
				ip = iPAddress.ToString();
			}
		}
		_clientInfoService.UpdateClientIP(clientId, ip);
	}

	private string? GetClientId()
	{
		return ClientInfoService.GetHttpContextClientId(Context.GetHttpContext());
	}

	private string? GetClientStartTime()
	{
		return ClientInfoService.GetHttpContextClientStartTime(Context.GetHttpContext());
	}
}
