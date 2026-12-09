using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Channels;
using System.Threading.Tasks;
using CMS.Plugin.View.Controllers.V1;
using CMS.Project;
using CMS.Unit.Peripheral;
using CMS.Unit.Peripheral.Abstractions;
using CMS.Unit.Peripheral.Models;
using CMS.Unit.Peripheral.Respository.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.View;

public class PeripheralProjectService : AuthProjectService
{
	public const string PeripheralKey = "peripheral";

	public override string Key => "peripheral";

	public override string Description => "外设服务";

	public override async Task StartAsync(IServiceProvider serviceProvider)
	{
		BlockingCollection<string> errorMsgs = new BlockingCollection<string>();
		PeripheralManager runners = serviceProvider.GetRequiredService<PeripheralManager>();
		BlockingCollection<PeripheralRunner> mgrs = new BlockingCollection<PeripheralRunner>();
		await StopAsync(serviceProvider);
		IServiceScope scope = serviceProvider.CreateScope();
		try
		{
			IPeripheralRespository peripheralRepostory = serviceProvider.GetRequiredService<IPeripheralRespository>();
			IPeripheralCapabilityRespository peripheralCapabilityRepostory = serviceProvider.GetRequiredService<IPeripheralCapabilityRespository>();
			List<IPeripheralProcesserFactory> factories = serviceProvider.GetServices<IPeripheralProcesserFactory>().ToList();
			List<Peripheral> peripherals = await peripheralRepostory.SearchAsync(null);
			List<PeripheralCapability> peripheralCapabilities = (await peripheralCapabilityRepostory.GetAllAsync()).ToList();
			List<Task> tasks = new List<Task>();
			foreach (Peripheral item in peripherals)
			{
				IPeripheralProcesserFactory peripheralProcesserFactory = factories.FirstOrDefault((IPeripheralProcesserFactory x) => x.HandlerId == item.HandlerId);
				if (peripheralProcesserFactory == null)
				{
					errorMsgs.Add("Peripheral handler id " + item.HandlerId + " not found");
					continue;
				}
				try
				{
					await peripheralProcesserFactory.UpdatingAsync(item);
					await peripheralRepostory.UpdateAsync(item);
					await PeripheralController.UpdateCapabilitysCore(serviceProvider, item.Id, default);
				}
				catch (Exception ex)
				{
					scope.ServiceProvider.GetRequiredService<ILogger<PeripheralProjectService>>().LogWarning(ex.ToString());
					errorMsgs.Add(ex.Message);
				}
			}
			foreach (Peripheral item2 in await peripheralRepostory.SearchAsync(null))
			{
				if (!item2.ListenAll || !item2.Enable)
				{
					continue;
				}
				IPeripheralProcesserFactory factory = factories.First((IPeripheralProcesserFactory x) => x.HandlerId == item2.HandlerId);
				tasks.Add(Task.Factory.StartNew((Func<Task>)(async () =>
				{
					List<PeripheralCapability> capabilities = peripheralCapabilities.Where((PeripheralCapability x) => x.PeripheralId == item2.Id).ToList();
					Channel<IPeripheralData> channel = Channel.CreateUnbounded<IPeripheralData>();
					StartPeripheralContext ctx = new StartPeripheralContext(item2, capabilities, channel.Writer, serviceProvider, null);
					IPeripheralProcesser peripheralProcesser = await factory.CreateAsync(ctx);
					ILogger<PeripheralRunner> requiredService = scope.ServiceProvider.GetRequiredService<ILogger<PeripheralRunner>>();
					PeripheralRunner item3 = new PeripheralRunner(factory, peripheralProcesser, ctx, requiredService, channel);
					mgrs.Add(item3);
					try
					{
						await peripheralProcesser.StartAsync();
					}
					catch (Exception ex2)
					{
						errorMsgs.Add(ex2.Message);
					}
				})).Unwrap());
			}
			await Task.WhenAll(tasks);
			runners.AddRange(mgrs);
		}
		finally
		{
			if (scope != null)
			{
				scope.Dispose();
			}
		}
		runners.Start();
		await base.StartAsync(serviceProvider);
	}

	public override Task StopAsync(IServiceProvider serviceProvider)
	{
		serviceProvider.GetRequiredService<PeripheralManager>().Stop();
		return base.StopAsync(serviceProvider);
	}
}
