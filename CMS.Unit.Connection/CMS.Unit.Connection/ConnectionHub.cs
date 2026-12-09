using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;

namespace CMS.Unit.Connection;

public class ConnectionHub : Hub
{
	public static string ON_RECEIVE_STATUS_CHANGED = string.Empty;

	[HubMethodName("on")]
	public Task On(OnClientInputs input)
	{
		ON_RECEIVE_STATUS_CHANGED = input.CallbackId;
		return Task.CompletedTask;
	}

	[HubMethodName("off")]
	public Task Off(OffClientInputs input)
	{
		ON_RECEIVE_STATUS_CHANGED = string.Empty;
		return Task.CompletedTask;
	}
}
