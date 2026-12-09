using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using CMS.Unit.Peripheral.Abstractions;
using CMS.Unit.Peripheral.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Peripheral;

public class PeripheralRunner : IDisposable
{
	private readonly CancellationTokenSource tokenSource;

	private readonly HashSet<int> capabilitiesIds;

	public StartPeripheralContext PeripheralContext { get; }

	public CMS.Unit.Peripheral.Models.Peripheral Peripheral => PeripheralContext.Peripheral;

	public IReadOnlyList<PeripheralCapability> Capabilities => PeripheralContext.Capabilities;

	public IPeripheralProcesserFactory ProcesserFactory { get; }

	public IPeripheralProcesser Processer { get; }

	public ILogger Logger { get; }

	public Channel<IPeripheralData> DataChannel { get; }

	public event PeripheralRunnerDataRaiseEventHandler? DataRaised;

	public PeripheralRunner(IPeripheralProcesserFactory processerFactory, IPeripheralProcesser processer, StartPeripheralContext peripheralContext, ILogger logger, Channel<IPeripheralData> dataChannel)
	{
		ProcesserFactory = processerFactory;
		tokenSource = new CancellationTokenSource();
		Processer = processer;
		PeripheralContext = peripheralContext;
		Logger = logger;
		DataChannel = dataChannel;
		capabilitiesIds = new HashSet<int>(from x in PeripheralContext.Capabilities
			where x.Listen
			select x.Id);
		Task.Factory.StartNew((Func<object?, Task>)LoopSend, (object?)this, TaskCreationOptions.LongRunning);
	}

	public bool IsListenCapability(int capabilityId)
	{
		return capabilitiesIds.Contains(capabilityId);
	}

	private async Task LoopSend(object? state)
	{
		PeripheralRunner info = (PeripheralRunner)state;
		ILogger logger = info.Logger;
		CancellationTokenSource ts = info.tokenSource;
		while (!ts.IsCancellationRequested)
		{
			try
			{
				IPeripheralData peripheralData = await info.DataChannel.Reader.ReadAsync(ts.Token);
				if (logger.IsEnabled(LogLevel.Trace))
				{
					logger.LogTrace("Complated processed handler peripheral id {peripheralId} capability id {capabilityId} capability actual id {capabilityActualId} id {handlerId} data", peripheralData.Peripheral?.Id, peripheralData.Capability?.Id, peripheralData.Capability?.CapabilityId, info.ProcesserFactory.HandlerId);
				}
				DataRaised?.Invoke(this, new PeripheralDataRaisedEventArgs(peripheralData, info.ProcesserFactory));
			}
			catch (Exception ex) when (!(ex is OperationCanceledException))
			{
				logger.LogError(ex.ToString());
			}
		}
		ts.Dispose();
	}

	public void Dispose()
	{
		tokenSource.Cancel();
		Processer.Dispose();
	}
}
