using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Models.Hub;
using CMS.Unit.Peripheral;
using CMS.Unit.Peripheral.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.View.Hubs;

public class PeripheralHub : Hub
{
	private readonly IServiceProvider provider;

	private readonly ILogger<PeripheralHub> logger;

	public PeripheralHub(IServiceProvider provider, ILogger<PeripheralHub> logger)
	{
		this.provider = provider;
		this.logger = logger;
	}

	private async Task BeginPeripheralStatusAsync(BeginPeripheralStatusInputs input)
	{
		PeripheralManager ruunners = provider.GetRequiredService<PeripheralManager>();
		await PeripheralDispatcher.PeripheralStatusDispatcher.SyncRoot.WaitAsync();
		try
		{
			PeripheralStatusInfo item = new PeripheralStatusInfo(ruunners, input, provider.GetRequiredService<IHubContext<PeripheralHub>>())
			{
				CallbackId = input.CallbackId,
				ConnectionId = Context.ConnectionId
			};
			PeripheralDispatcher.PeripheralStatusDispatcher.Add(item);
		}
		finally
		{
			PeripheralDispatcher.PeripheralStatusDispatcher.SyncRoot.Release();
		}
	}

	private async Task BeginPeripheralDataAsync(BeginCameraAlarmEventClientInputs input)
	{
		PeripheralManager runners = provider.GetRequiredService<PeripheralManager>();
		List<int> list = new List<int>();
		if (input.Params.UseCustom)
		{
			if (input.Params.ForceRequests != null)
			{
				list.AddRange(input.Params.ForceRequests.Select((PeripheralForceRequest x) => x.PeripheralId));
			}
		}
		else
		{
			list.Add(input.Params.PeripheralId);
		}
		foreach (int item in list)
		{
			if (runners.FirstOrDefault((PeripheralRunner x) => x.Peripheral.Id == item) == null)
			{
				logger.LogWarning($"The peripheral id {input.Params.PeripheralId} has not listened, please check service start time with the peripheral");
				if (!input.Params.UseCustom)
				{
					return;
				}
				input.Params.ForceRequests?.RemoveAll((PeripheralForceRequest x) => x.PeripheralId == item);
			}
		}
		IServiceScope scope = provider.CreateScope();
		try
		{
			await PeripheralDispatcher.PeripheralDataDispatcher.SyncRoot.WaitAsync();
			try
			{
				PeripheralEventInfo item2 = new PeripheralEventInfo(scope, input, Context.ConnectionId, runners);
				PeripheralDispatcher.PeripheralDataDispatcher.Add(item2);
			}
			finally
			{
				PeripheralDispatcher.PeripheralDataDispatcher.SyncRoot.Release();
			}
		}
		catch (Exception)
		{
			scope.Dispose();
			throw;
		}
	}

	private void StopPeripheralData(OffClientInputs input)
	{
		PeripheralDispatcher.PeripheralDataDispatcher.SyncRoot.Wait();
		try
		{
			foreach (PeripheralEventInfo item in PeripheralDispatcher.PeripheralDataDispatcher)
			{
				if (item.ConnectionId == Context.ConnectionId && item.CallbackId == input.CallbackId)
				{
					item.Dispose();
				}
			}
			PeripheralDispatcher.PeripheralDataDispatcher.RemoveAll((PeripheralEventInfo c) => c.ConnectionId == Context.ConnectionId && c.CallbackId == input.CallbackId);
		}
		finally
		{
			PeripheralDispatcher.PeripheralDataDispatcher.SyncRoot.Release();
		}
	}

	private void StopPeripheralStatus(OffClientInputs input)
	{
		PeripheralDispatcher.PeripheralStatusDispatcher.SyncRoot.Wait();
		try
		{
			foreach (PeripheralStatusInfo item in PeripheralDispatcher.PeripheralStatusDispatcher)
			{
				if (item.ConnectionId == Context.ConnectionId && item.CallbackId == input.CallbackId)
				{
					item.Dispose();
				}
			}
			PeripheralDispatcher.PeripheralStatusDispatcher.RemoveAll((PeripheralStatusInfo c) => c.ConnectionId == Context.ConnectionId && c.CallbackId == input.CallbackId);
		}
		finally
		{
			PeripheralDispatcher.PeripheralStatusDispatcher.SyncRoot.Release();
		}
	}

	public override Task OnDisconnectedAsync(Exception? exception)
	{
		PeripheralDispatcher.PeripheralStatusDispatcher.SyncRoot.Wait();
		try
		{
			foreach (PeripheralStatusInfo item in PeripheralDispatcher.PeripheralStatusDispatcher)
			{
				if (item.ConnectionId == Context.ConnectionId)
				{
					item.Dispose();
				}
			}
			PeripheralDispatcher.PeripheralStatusDispatcher.RemoveAll((PeripheralStatusInfo c) => c.ConnectionId == Context.ConnectionId);
		}
		finally
		{
			PeripheralDispatcher.PeripheralStatusDispatcher.SyncRoot.Release();
		}
		PeripheralDispatcher.PeripheralDataDispatcher.SyncRoot.Wait();
		try
		{
			foreach (PeripheralEventInfo item2 in PeripheralDispatcher.PeripheralDataDispatcher)
			{
				if (item2.ConnectionId == Context.ConnectionId)
				{
					item2.Dispose();
				}
			}
			PeripheralDispatcher.PeripheralDataDispatcher.RemoveAll((PeripheralEventInfo c) => c.ConnectionId == Context.ConnectionId);
		}
		finally
		{
			PeripheralDispatcher.PeripheralDataDispatcher.SyncRoot.Release();
		}
		return base.OnDisconnectedAsync(exception);
	}

	[HubMethodName("on")]
	public async Task On(BeginCameraAlarmEventClientInputs input)
	{
		if (string.Equals("BeginPeripheralDataEvent", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			await BeginPeripheralDataAsync(input);
		}
		else if (string.Equals("BeginPeripheralStatusEvent", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			await BeginPeripheralStatusAsync(new BeginPeripheralStatusInputs
			{
				CallbackId = input.CallbackId,
				Type = input.Type
			});
		}
	}

	[HubMethodName("off")]
	public void Off(OffClientInputs input)
	{
		if (string.Equals("BeginPeripheralDataEvent", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			StopPeripheralData(input);
		}
		else if (string.Equals("BeginPeripheralStatusEvent", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			StopPeripheralStatus(input);
		}
	}
}
