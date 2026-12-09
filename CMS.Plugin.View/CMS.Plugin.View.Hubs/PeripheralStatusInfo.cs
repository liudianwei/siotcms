using System;
using CMS.Framework.Models.Hub;
using CMS.Unit.Peripheral;
using Microsoft.AspNetCore.SignalR;

namespace CMS.Plugin.View.Hubs;

public class PeripheralStatusInfo : CallbackInfo, IDisposable
{
	public IHubContext<PeripheralHub> HubContext { get; }

	public BeginPeripheralStatusInputs Inputs { get; }

	public PeripheralManager PeripheralManager { get; }

	public PeripheralStatusInfo(PeripheralManager peripheralManager, BeginPeripheralStatusInputs inputs, IHubContext<PeripheralHub> hubContext)
	{
		HubContext = hubContext;
		PeripheralManager = peripheralManager;
		peripheralManager.StatusRaised += OnStatusRaised;
		Inputs = inputs;
	}

	private async void OnStatusRaised(object? sender, PeripheralStatusEventArgs e)
	{
		await HubContext.Clients.Client(ConnectionId).SendAsync(CallbackId, e.Status, e.IsRunning);
	}

	public void Dispose()
	{
		PeripheralManager.StatusRaised -= OnStatusRaised;
	}
}
