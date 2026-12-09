using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Unit.Peripheral.Abstractions;
using CMS.Unit.Peripheral.Models;
using CMS.Unit.Peripheral.Respository.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Peripheral;

public class PeripheralManager : List<PeripheralRunner>, IDisposable
{
	private int running;

	private readonly Thread peripheralStatusThread;

	private readonly IServiceProvider provider;

	private readonly CancellationTokenSource tokenSource;

	public bool Running => Volatile.Read(ref running) != 0;

	public TimeSpan StatusDelayTime { get; set; }

	public event PeripheralRunnerDataRaiseEventHandler? DataRaised;

	public event EventHandler<PeripheralStatusEventArgs>? StatusRaised;

	public PeripheralManager(IServiceProvider provider)
	{
		this.provider = provider;
		tokenSource = new CancellationTokenSource();
		StatusDelayTime = TimeSpan.FromSeconds(2.0);
		peripheralStatusThread = new Thread(Loop)
		{
			Name = "Peripheral satus loop"
		};
		peripheralStatusThread.Start(this);
	}

	public void SetRunning(bool running)
	{
		Interlocked.Exchange(ref this.running, running ? 1 : 0);
	}

	public void Start()
	{
		using (List<PeripheralRunner>.Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.DataRaised += OnDataRaised;
			}
		}
		SetRunning(running: true);
	}

	private void OnDataRaised(PeripheralRunner sender, PeripheralDataRaisedEventArgs e)
	{
		DataRaised?.Invoke(sender, e);
	}

	public void Stop()
	{
		using (List<PeripheralRunner>.Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				PeripheralRunner current = enumerator.Current;
				current.DataRaised -= OnDataRaised;
				current.Dispose();
			}
		}
		Clear();
		SetRunning(running: false);
	}

	private async void Loop(object? stats)
	{
		PeripheralManager mgr = (PeripheralManager)stats;
		ILogger<PeripheralManager> logger = mgr.provider.GetRequiredService<ILogger<PeripheralManager>>();
		while (!mgr.tokenSource.IsCancellationRequested)
		{
			try
			{
				Dictionary<int, PeripheralStats?> map = new Dictionary<int, PeripheralStats?>();
				bool running = mgr.Running;
				if (running)
				{
					using IServiceScope scope = mgr.provider.CreateScope();
					IPeripheralRespository requiredService = scope.ServiceProvider.GetRequiredService<IPeripheralRespository>();
					try
					{
						List<int> disenable = await EntityFrameworkQueryableExtensions.ToListAsync(from x in requiredService.AsQueryable()
							where !x.Enable
							select x.Id);
						foreach (IGrouping<IPeripheralProcesserFactory, PeripheralRunner> item in from x in mgr
							group x by x.ProcesserFactory)
						{
							try
							{
								IPeripheralEventProvider peripheralProvider = await item.Key.GetPeripheralEventProviderAsync(mgr.provider);
								foreach (PeripheralRunner runner in item)
								{
									if (disenable.Contains(runner.Peripheral.Id))
									{
										map[runner.Peripheral.Id] = PeripheralStats.Disable;
										continue;
									}
									try
									{
										PeripheralStats value = await peripheralProvider.GetPeripheralStatsAsync(runner.PeripheralContext.Parameters);
										map[runner.Peripheral.Id] = value;
									}
									catch (Exception exception)
									{
										logger.LogError(exception, "While executing peripheral {peripheralId} with handler {handlerId} fail", runner.Peripheral.Id, item.Key.HandlerId);
										map[runner.Peripheral.Id] = null;
									}
								}
							}
							catch (Exception exception2)
							{
								logger.LogError(exception2, "While executing with handler {handlerId} fail", item.Key.HandlerId);
							}
						}
					}
					catch (Exception exception3)
					{
						logger.LogError(exception3, "While feche peripherals fails");
					}
				}
				mgr.StatusRaised?.Invoke(mgr, new PeripheralStatusEventArgs(map, running));
			}
			catch (Exception exception4)
			{
				logger.LogError(exception4, "While executing peripheral wrapper");
			}
			await Task.Delay(mgr.StatusDelayTime);
		}
	}

	public void Dispose()
	{
		tokenSource.Cancel();
	}
}
