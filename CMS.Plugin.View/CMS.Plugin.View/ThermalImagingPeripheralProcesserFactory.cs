using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CMS.Plugin.View.Models;
using CMS.Unit.Peripheral.Abstractions;
using CMS.Unit.Peripheral.Models;
using CMS.Unit.Peripheral.Respository;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.View;

internal class ThermalImagingPeripheralProcesserFactory : IPeripheralProcesserFactory
{
	private class PeripheralCapabilityWithDevice : PeripheralCapability
	{
		public bool IsDeviceCapability { get; set; }

		public bool SupportRestore { get; set; }
	}

	public static readonly ThermalImagingPeripheralProcesserFactory Instance = new ThermalImagingPeripheralProcesserFactory();

	public const string ThermalImagingId = "thermalimaging";

	private static readonly HashSet<string> deviceCapalibityIds = new HashSet<string> { ThermalImagingPeripheralEventProvider.semaphoreAlarm.CapabilityId };

	public string HandlerId => "thermalimaging";

	public Task<IPeripheralProcesser> CreateAsync(StartPeripheralContext context, CancellationToken token = default(CancellationToken))
	{
		ThermalImagingPeripheralParamters paramters = JsonSerializer.Deserialize<ThermalImagingPeripheralParamters>(context.Parameters, ThermalImagingPeripheralParamters.JsonOptions);
		return Task.FromResult((IPeripheralProcesser)new ThermalImagingPeripheralProcesser(context, paramters));
	}

	public Task<IPeripheralEventProvider> GetPeripheralEventProviderAsync(IServiceProvider provider, CancellationToken token = default(CancellationToken))
	{
		return Task.FromResult((IPeripheralEventProvider)new ThermalImagingPeripheralEventProvider(provider.GetRequiredService<ILogger<ThermalImagingPeripheralEventProvider>>()));
	}

	public IEnumerable<string> GetSupportRestoreCapabilitiesIds()
	{
		return ThermalImagingPeripheralEventProvider.SupportRestoreCapability;
	}

	public IEnumerable<string> GetSupportCapabilitiesIds()
	{
		return ThermalImagingPeripheralEventProvider.SupportCapability;
	}

	public Task<Peripheral> CreatingAsync(Peripheral peripheral)
	{
		UpdatePeripheral(peripheral);
		return Task.FromResult(peripheral);
	}

	internal static void UpdatePeripheral(Peripheral peripheral)
	{
		if (!peripheral.Enable)
		{
			return;
		}
		ThermalImagingPeripheralParamters thermalImagingPeripheralParamters = JsonSerializer.Deserialize<ThermalImagingPeripheralParamters>(peripheral.Paramters, ThermalImagingPeripheralParamters.JsonOptions);
		if (CHCHelper.Login(thermalImagingPeripheralParamters.UserName, out var userId, out var dvrInfo, thermalImagingPeripheralParamters.Password, thermalImagingPeripheralParamters.Ip, (ushort)thermalImagingPeripheralParamters.ServicePort) != 0)
		{
			throw new Exception("Login hk fail");
		}
		try
		{
			thermalImagingPeripheralParamters.DChanTotalNum = (uint)(dvrInfo.byIPChanNum + 256 * dvrInfo.byHighDChanNum);
			if (thermalImagingPeripheralParamters.DChanTotalNum != 0)
			{
				CHCHelper.ChannelInfo channelInfo = CHCHelper.GetChannelInfo(userId, dvrInfo, out var _);
				thermalImagingPeripheralParamters.StartDChan = channelInfo.StartChannelId;
			}
		}
		finally
		{
			CHCHelper.Logout(userId);
		}
		peripheral.Paramters = JsonSerializer.Serialize(thermalImagingPeripheralParamters, ThermalImagingPeripheralParamters.JsonOptions);
	}

	public Task<Peripheral> UpdatingAsync(Peripheral peripheral)
	{
		UpdatePeripheral(peripheral);
		return Task.FromResult(peripheral);
	}

	public async Task<PeripheralCapability> CreatingCapabilityAsync(Peripheral peripheral, PeripheralCapability capability, string? paramters)
	{
		ThermalImagingPeripheralCapabilityAddition par = JsonSerializer.Deserialize<ThermalImagingPeripheralCapabilityAddition>(paramters, ThermalImagingPeripheralParamters.JsonOptions);
		ThermalImagingPeripheralParamters thermalImagingPeripheralParamters = JsonSerializer.Deserialize<ThermalImagingPeripheralParamters>(peripheral.Paramters, ThermalImagingPeripheralParamters.JsonOptions);
		using (new HttpClient(new SocketsHttpHandler
		{
			Credentials = new NetworkCredential(thermalImagingPeripheralParamters.UserName, thermalImagingPeripheralParamters.Password),
			KeepAlivePingPolicy = HttpKeepAlivePingPolicy.WithActiveRequests
		}))
		{
			ThermalImagingPeripheralEventProvider.ChannelEvent channelEvent = ThermalImagingPeripheralEventProvider.AllKnowChannelEvents.FirstOrDefault((ThermalImagingPeripheralEventProvider.ChannelEvent x) => x.ToAddition().Equals(par));
			if (channelEvent.CapabilityId != null)
			{
				capability.CapabilityId = channelEvent.CapabilityId;
			}
			capability.Addition = paramters;
			return capability;
		}
	}

	public async Task<List<(string id, string name)>> GetChannelInfosAsync(Peripheral peripheral)
	{
		ThermalImagingPeripheralParamters thermalImagingPeripheralParamters = JsonSerializer.Deserialize<ThermalImagingPeripheralParamters>(peripheral.Paramters, ThermalImagingPeripheralParamters.JsonOptions);
		using HttpClient httpClient = new HttpClient(new SocketsHttpHandler
		{
			Credentials = new NetworkCredential(thermalImagingPeripheralParamters.UserName, thermalImagingPeripheralParamters.Password),
			KeepAlivePingPolicy = HttpKeepAlivePingPolicy.WithActiveRequests
		});
		return await ThermalImagingPeripheralEventProvider.GetChannelAsync(httpClient, thermalImagingPeripheralParamters);
	}

	public ThermalImagingPeripheralCapabilityAddition? ToAddition(string addition)
	{
		return JsonSerializer.Deserialize<ThermalImagingPeripheralCapabilityAddition>(addition, ThermalImagingPeripheralCapabilityAddition.JsonOptions);
	}

	public Task<List<PeripheralCapability>> GetCapabilitiesAsync(List<PeripheralCapability> capabilities)
	{
		List<PeripheralCapability> list = new List<PeripheralCapability>(capabilities.Count);
		foreach (PeripheralCapability item in capabilities)
		{
			bool isDeviceCapability = false;
			if (!ThermalImagingPeripheralEventProvider.AllKnowChannelEvents.Any((ThermalImagingPeripheralEventProvider.ChannelEvent x) => x.ToAddition().Equals(ToAddition(item.Addition))) || deviceCapalibityIds.Contains(item.CapabilityId))
			{
				isDeviceCapability = true;
			}
			list.Add(new PeripheralCapabilityWithDevice
			{
				Addition = item.Addition,
				CapabilityId = item.CapabilityId,
				CapabilityName = item.CapabilityName,
				CreateTime = item.CreateTime,
				Id = item.Id,
				Listen = item.Listen,
				PeripheralId = item.PeripheralId,
				Sort = item.Sort,
				UpdateTime = item.UpdateTime,
				IsDeviceCapability = isDeviceCapability,
				SupportRestore = ThermalImagingPeripheralEventProvider.SupportRestoreCapability.Contains(item.CapabilityId)
			});
		}
		return Task.FromResult(list);
	}

	public bool IsDeviceCapability(PeripheralCapability capability)
	{
		if (ThermalImagingPeripheralEventProvider.AllKnowChannelEvents.Any((ThermalImagingPeripheralEventProvider.ChannelEvent x) => x.ToAddition().Equals(ToAddition(capability.Addition))))
		{
			return deviceCapalibityIds.Contains(capability.CapabilityId);
		}
		return true;
	}
}
