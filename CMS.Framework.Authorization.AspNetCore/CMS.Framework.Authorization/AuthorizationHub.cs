using System;
using System.Net;
using System.Threading.Tasks;
using CMS.Framework.Authorization.Enums;
using Microsoft.AspNetCore.SignalR;

namespace CMS.Framework.Authorization;

public class AuthorizationHub : Hub
{
	private readonly IAuthorizationInfoService _authorizationInfoService;

	public AuthorizationHub(IAuthorizationInfoService authorizationInfoService)
	{
		_authorizationInfoService = authorizationInfoService;
	}

	[HubMethodName("on")]
	public Task On(OnClientInputs input)
	{
		return Task.CompletedTask;
	}

	[HubMethodName("off")]
	public Task Off(OffClientInputs input)
	{
		return Task.CompletedTask;
	}

	public override Task OnConnectedAsync()
	{
		Connected();
		return base.OnConnectedAsync();
	}

	public override Task OnDisconnectedAsync(Exception? exception)
	{
		Disconnected();
		return base.OnDisconnectedAsync(exception);
	}

	private void Connected()
	{
		IPAddress iPAddress = Context.GetHttpContext()?.Connection.RemoteIpAddress;
		if (iPAddress != null)
		{
			_authorizationInfoService.Access(iPAddress, VisitType.WebSocket);
		}
	}

	private void Disconnected()
	{
		IPAddress iPAddress = Context.GetHttpContext()?.Connection.RemoteIpAddress;
		if (iPAddress != null)
		{
			_authorizationInfoService.Offline(iPAddress, VisitType.WebSocket);
		}
	}
}
