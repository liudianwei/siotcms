using System;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Models.Hub;
using CMS.Unit.Peripheral;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.View.Hubs;

public class PeripheralEventInfo : CallbackInfo, IDisposable
{
	private readonly PeripheralRaiseHandler raiseHandler;

	private readonly CancellationTokenSource tokenSource;

	public PeripheralManager Manager { get; }

	public PeripheralRunnerDataRaiseEventHandler PeripheralDataHandler { get; }

	public IServiceScope ServiceScope { get; }

	public IHubContext<PeripheralHub> HubContext { get; }

	public ILogger Logger { get; }

	public PeripheralEventInfo(IServiceScope serviceScope, BeginCameraAlarmEventClientInputs input, string connectionId, PeripheralManager manager)
	{
		ConnectionId = connectionId;
		ServiceScope = serviceScope;
		tokenSource = new CancellationTokenSource();
		PeripheralDataHandler = OnPeripheralDataRaised;
		CallbackId = input.CallbackId;
		Manager = manager;
		manager.DataRaised += PeripheralDataHandler;
		Logger = ServiceScope.ServiceProvider.GetRequiredService<ILogger<PeripheralEventInfo>>();
		HubContext = ServiceScope.ServiceProvider.GetRequiredService<IHubContext<PeripheralHub>>();
		raiseHandler = new PeripheralRaiseHandler(input.Params, Logger);
		Task.Factory.StartNew((Func<object?, Task>)LoopSend, (object?)this, TaskCreationOptions.LongRunning);
	}

	private async void OnPeripheralDataRaised(PeripheralRunner runner, PeripheralDataRaisedEventArgs e)
	{
		try
		{
			PeripheralDataRaisedData res = new PeripheralDataRaisedData(runner, e);
			await raiseHandler.HandleAsync(res, tokenSource.Token);
		}
		catch (Exception ex)
		{
			if (!(ex is OperationCanceledException))
			{
				Logger.LogWarning(ex.ToString());
			}
		}
	}

	private async Task LoopSend(object? state)
	{
		_ = 1;
		try
		{
			PeripheralEventInfo info = (PeripheralEventInfo)state;
			CancellationTokenSource ts = info.tokenSource;
			while (!ts.IsCancellationRequested)
			{
				try
				{
					PeripheralBuiltData peripheralBuiltData = await info.raiseHandler.BuiltDataReader.ReadAsync(ts.Token);
					await info.HubContext.Clients.Client(info.ConnectionId).SendAsync(info.CallbackId, peripheralBuiltData.HandlerData, peripheralBuiltData.Data.EventArgs.Data.Peripheral, peripheralBuiltData.Data.EventArgs.Data.Capability, peripheralBuiltData.IsRestore, ts.Token);
				}
				catch (Exception ex)
				{
					if (!(ex is OperationCanceledException))
					{
						info.Logger.LogWarning(ex.ToString());
					}
				}
			}
			ts.Dispose();
		}
		catch (Exception)
		{
		}
	}

	public void Dispose()
	{
		Manager.DataRaised -= PeripheralDataHandler;
		tokenSource.Cancel();
		ServiceScope.Dispose();
	}
}
