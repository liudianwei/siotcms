using System;
using System.Collections.Concurrent;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace CMS.Unit.RuntimeValue.Abstractions;

public class ClientInfoService
{
	private readonly ConcurrentDictionary<string, ClientInfo> _clientInfos;

	public event EventHandler<ClientChangedEventArgs>? ClientAdded;

	public event EventHandler<ClientChangedEventArgs>? ClientChanged;

	public ClientInfoService()
	{
		_clientInfos = new ConcurrentDictionary<string, ClientInfo>();
	}

	public ClientInfo GetClientInfo(string id)
	{
		if (_clientInfos.TryGetValue(id, out ClientInfo value))
		{
			return value;
		}
		string text = id.Split('_')[0];
		string text2;
		if (text == "desktop")
		{
			text2 = "Desktop";
		}
		else
		{
			text2 = ((!(text == "browser")) ? text : "Web");
		}
		string type = text2;
		ClientInfo newInfo = new ClientInfo(id, type);
		newInfo = _clientInfos.AddOrUpdate(id, newInfo, (string key, ClientInfo oldInfo) => newInfo);
		RaiseClientAdded(newInfo);
		return newInfo;
	}

	public ClientInfo[] GetAllClientInfo()
	{
		return _clientInfos.Values.ToArray();
	}

	public void UpdateClientIP(string id, string ip)
	{
		ClientInfo clientInfo = GetClientInfo(id);
		clientInfo.IP = ip;
		RaiseClientChanged(clientInfo);
	}

	public void UpdateClientLogin(string id, string user, string userName, string userRole, string? userPhoneNumber, string? userEmail, string? userCardNumber)
	{
		ClientInfo clientInfo = GetClientInfo(id);
		clientInfo.LoginUser = user;
		clientInfo.LoginUserName = userName;
		clientInfo.LoginUserRole = userRole;
		clientInfo.LoginUserPhoneNumber = userPhoneNumber;
		clientInfo.LoginUserEmail = userEmail;
		clientInfo.LoginUserCardNumber = userCardNumber;
		clientInfo.LastLoginTime = DateTime.Now;
		RaiseClientChanged(clientInfo);
	}

	public static string? GetHttpContextClientId(HttpContext context)
	{
		if (context.Request.QueryString.HasValue && context.Request.Query.ContainsKey("clientId"))
		{
			return context.Request.Query["clientId"];
		}
		if (context.Request.Headers.TryGetValue("X-Client-Id", out var value) && !string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		if (context.Request.Cookies.TryGetValue("clientId", out string value2) && !string.IsNullOrWhiteSpace(value2))
		{
			return value2;
		}
		return null;
	}

	public static string? GetHttpContextClientStartTime(HttpContext context)
	{
		if (context.Request.QueryString.HasValue && context.Request.Query.ContainsKey("startTime"))
		{
			return context.Request.Query["startTime"];
		}
		if (context.Request.Headers.TryGetValue("X-Start-Time", out var value) && !string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		if (context.Request.Cookies.TryGetValue("startTime", out string value2) && !string.IsNullOrWhiteSpace(value2))
		{
			return value2;
		}
		return null;
	}

	private void RaiseClientAdded(ClientInfo info)
	{
		ClientAdded?.Invoke(this, new ClientChangedEventArgs(info));
	}

	private void RaiseClientChanged(ClientInfo info)
	{
		ClientChanged?.Invoke(this, new ClientChangedEventArgs(info));
	}
}
