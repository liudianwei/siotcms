using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using CMS.Unit.Peripheral.Abstractions;
using CMS.Unit.Peripheral.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Peripheral;

public class PeripheralRaiseHandler
{
	private readonly Channel<PeripheralBuiltData> builtDataChannel;

	private readonly ConcurrentDictionary<PeripheralIdentity, CapabilityFire> fireMap;

	public BeginPeripheralDataEventRequest Input { get; }

	public ILogger Logger { get; }

	public ChannelReader<PeripheralBuiltData> BuiltDataReader => builtDataChannel.Reader;

	public bool IsAnyRaising => fireMap.Any((KeyValuePair<PeripheralIdentity, CapabilityFire> x) => x.Value.Raised);

	public bool IsAllRestore => fireMap.All((KeyValuePair<PeripheralIdentity, CapabilityFire> x) => !x.Value.Raised);

	public PeripheralRaiseHandler(BeginPeripheralDataEventRequest input, ILogger logger)
	{
		Input = input;
		Logger = logger;
		builtDataChannel = Channel.CreateUnbounded<PeripheralBuiltData>();
		fireMap = new ConcurrentDictionary<PeripheralIdentity, CapabilityFire>();
	}

	public async Task HandleAsync(PeripheralDataRaisedData res, CancellationToken token = default(CancellationToken))
	{
		if (!res.Runner.Peripheral.ListenAll && !res.Runner.Peripheral.Enable)
		{
			return;
		}
		if (Input.UseCustom)
		{
			if (!Input.ForceAll)
			{
				if (Input.ForceRequests == null)
				{
					return;
				}
				string channel = res.EventArgs.Data.ChannelId ?? string.Empty;
				string capability = res.EventArgs.Data.Capability?.CapabilityId ?? string.Empty;
				bool flag = false;
				foreach (PeripheralForceRequest forceRequest in Input.ForceRequests)
				{
					if ((res.EventArgs.Data.Capability == null || res.Runner.IsListenCapability(res.EventArgs.Data.Capability.Id)) && forceRequest.PeripheralId == res.Runner.Peripheral.Id && forceRequest.ContainsChannel(channel) && forceRequest.ContainsCapablibity(capability))
					{
						flag = true;
					}
				}
				if (!flag)
				{
					return;
				}
			}
		}
		else if ((!res.Runner.Peripheral.ListenAll && res.EventArgs.Data.Capability != null && !res.Runner.IsListenCapability(res.EventArgs.Data.Capability.Id)) || Input.PeripheralId != res.Runner.Peripheral.Id)
		{
			return;
		}
		if (res.EventArgs.Data.Capability != null && res.Runner.ProcesserFactory.GetSupportRestoreCapabilitiesIds().Any((string x) => x == res.EventArgs.Data.Capability.CapabilityId))
		{
			PeripheralIdentity key = new PeripheralIdentity(res.Runner.Peripheral.Id, res.EventArgs.Data.Capability.Id);
			double value = default;
			double delayTime = ((Input.DelayRecoveryTimeS?.TryGetValue(res.EventArgs.Data.Capability.CapabilityId, out value) ?? false) ? value : 3.0);
			bool isSkip = false;
			fireMap.AddOrUpdate(key, (PeripheralIdentity peripheralIdentity) =>
			{
				CapabilityFire capabilityFire = new CapabilityFire(res.EventArgs.Data.Capability, TimeSpan.FromSeconds(delayTime), Logger);
				capabilityFire.RaisedChanged += async (PeripheralCapability cab, bool s) =>
				{
					if (!s)
					{
						if (Logger.IsEnabled(LogLevel.Trace))
						{
							Logger.LogTrace("Complated processed handler peripheral id {peripheralId} id {handlerId} data", Input.PeripheralId, res.Runner.ProcesserFactory.HandlerId);
						}
						try
						{
							await builtDataChannel.Writer.WriteAsync(new PeripheralBuiltData(res, null, isRestore: true, IsAnyRaising, IsAllRestore), token);
						}
						catch (Exception ex)
						{
							if (!(ex is OperationCanceledException))
							{
								Logger.LogError(ex.ToString());
							}
						}
					}
				};
				capabilityFire.SetRaise(raised: true);
				return capabilityFire;
			}, (PeripheralIdentity peripheralIdentity, CapabilityFire old) =>
			{
				isSkip = !old.SetRaise(raised: true);
				return old;
			});
			if (isSkip)
			{
				return;
			}
		}
		using MemoryStream mem = new MemoryStream();
		await res.EventArgs.Data.WriteAsync(new PeripheralDataWriteContext(mem), token);
		string text = Encoding.UTF8.GetString(mem.ToArray());
		if (Logger.IsEnabled(LogLevel.Trace))
		{
			Logger.LogTrace("Complated processed handler peripheral id {peripheralId} id {handlerId} data with data {str}", Input.PeripheralId, res.Runner.ProcesserFactory.HandlerId, text);
		}
		await builtDataChannel.Writer.WriteAsync(new PeripheralBuiltData(res, text, isRestore: false, IsAnyRaising, IsAllRestore), token);
	}
}
