using System;
using System.Threading.Tasks;
using CMS.Framework.Models.Hub;
using Microsoft.AspNetCore.SignalR;

namespace CMS.Plugin.Scripts.Hubs;

public class ScriptHub : Hub
{
	public const string OnReceivedCollector = "ReceivedCollector";

	public void StopScriptEvent(string callbackId)
	{
		lock (ScriptConnectionDispatcher.Instance.SyncRoot)
		{
			ScriptConnectionDispatcher.Instance.RemoveAll((ScriptCallbackInfo x) => x.CallbackId == callbackId && x.ConnectionId == Context.ConnectionId);
		}
	}

	public void BeginScriptEvent(string callbackId)
	{
		lock (ScriptConnectionDispatcher.Instance.SyncRoot)
		{
			ScriptConnectionDispatcher.Instance.Add(new ScriptCallbackInfo
			{
				CallbackId = callbackId,
				ConnectionId = Context.ConnectionId
			});
		}
	}

	public override Task OnDisconnectedAsync(Exception? exception)
	{
		lock (ScriptConnectionDispatcher.Instance.SyncRoot)
		{
			ScriptConnectionDispatcher.Instance.RemoveAll((ScriptCallbackInfo x) => x.ConnectionId == Context.ConnectionId);
		}
		return base.OnDisconnectedAsync(exception);
	}

	[HubMethodName("on")]
	public async Task On(OffClientInputs input)
	{
		if (string.Equals("ReceivedCollector", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			BeginScriptEvent(input.CallbackId);
		}
	}

	[HubMethodName("off")]
	public async Task Off(OffClientInputs input)
	{
		if (string.Equals("ReceivedCollector", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			StopScriptEvent(input.CallbackId);
		}
	}
}
