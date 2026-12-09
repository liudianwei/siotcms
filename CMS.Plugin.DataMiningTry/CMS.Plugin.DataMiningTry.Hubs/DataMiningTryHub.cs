using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;

namespace CMS.Plugin.DataMiningTry.Hubs;

public class DataMiningTryHub : Hub
{
	public static readonly string OnRecrivedDataMiningRecord = "OnRecrivedDataMiningRecord";

	private static readonly ConcurrentDictionary<string, HashSet<string>> joins = new ConcurrentDictionary<string, HashSet<string>>();

	public async Task Join(string sessionId)
	{
		await Groups.AddToGroupAsync(Context.ConnectionId, sessionId);
		joins.AddOrUpdate(Context.ConnectionId, (string x) => new HashSet<string>(), (string k, HashSet<string> o) =>
		{
			o.Add(sessionId);
			return o;
		});
	}

	public async Task Leave(string sessionId)
	{
		joins.AddOrUpdate(Context.ConnectionId, (string x) => new HashSet<string>(), (string k, HashSet<string> o) =>
		{
			o.Remove(sessionId);
			return o;
		});
		await Groups.RemoveFromGroupAsync(Context.ConnectionId, sessionId);
	}

	public async Task Clear()
	{
		if (!joins.TryRemove(Context.ConnectionId, out HashSet<string> value))
		{
			return;
		}
		foreach (string item in value)
		{
			await Groups.RemoveFromGroupAsync(Context.ConnectionId, item);
		}
	}

	public override async Task OnDisconnectedAsync(Exception? exception)
	{
		await Clear();
		await base.OnDisconnectedAsync(exception);
	}
}
