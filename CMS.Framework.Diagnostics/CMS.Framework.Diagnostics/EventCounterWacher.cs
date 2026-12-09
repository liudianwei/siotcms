using System;
using System.Linq;
using System.Threading.Tasks;
using Diagnostics.Helpers;
using Diagnostics.Traces;

namespace CMS.Framework.Diagnostics;

public class EventCounterWacher : IDisposable
{
	private readonly ISampleProvider sampleProvider;

	private AsyncTimerHandler? writeHandler;

	private readonly double?[] buffer;

	public ICounterStoreProvider CounterStoreProvider { get; }

	public TimeSpan IntervalTime { get; }

	public AsyncTimerHandler? WriteHandler => writeHandler;

	public EventCounterCreaterIdentity Identity { get; }

	public EventCounterWacher(TimeSpan intervalTime, EventCounterCreaterIdentity identity, ICounterStoreProvider counterStoreProvider)
	{
		IntervalTime = intervalTime;
		Identity = identity;
		CounterStoreProvider = counterStoreProvider;
		sampleProvider = Identity.Creator.GetIntervalSample(intervalTime);
		buffer = new double?[sampleProvider.Counter.EventNameCount];
	}

	public async Task InitializeAsync()
	{
		await CounterStoreProvider.InitializeAsync(Identity.Name, sampleProvider.Counter.EventNames.Select((string x) => new CounterStoreColumn(x)));
		writeHandler = new AsyncTimerHandler(IntervalTime, Handle);
	}

	private async Task Handle()
	{
		sampleProvider.Counter.CopyValueTo(buffer);
		await CounterStoreProvider.InsertAsync(Identity.Name, buffer);
	}

	public void Dispose()
	{
		writeHandler?.Dispose();
	}
}
