using System;
using System.Collections.Generic;
using System.Linq;
using Diagnostics.Traces;

namespace CMS.Framework.Diagnostics;

public class EventCounterWatcherManager : IDisposable
{
	private readonly List<EventCounterWacher> wachers = new List<EventCounterWacher>();

	private readonly object locker = new object();

	public ICounterStoreProvider CounterStoreProvider { get; }

	public int WatcherCount => wachers.Count;

	public IReadOnlyList<EventCounterCreaterIdentity> Identities => wachers.Select((EventCounterWacher x) => x.Identity).ToList();

	public EventCounterWatcherManager(ICounterStoreProvider counterStoreProvider)
	{
		CounterStoreProvider = counterStoreProvider;
	}

	public void AddRange(IEnumerable<EventCounterWacher> wachers)
	{
		lock (locker)
		{
			this.wachers.AddRange(wachers);
		}
	}

	public void Add(EventCounterWacher wacher)
	{
		lock (locker)
		{
			wachers.Add(wacher);
		}
	}

	public void Remove(EventCounterWacher wacher)
	{
		lock (locker)
		{
			wachers.Remove(wacher);
		}
	}

	public void Clean()
	{
		lock (locker)
		{
			foreach (EventCounterWacher wacher in wachers)
			{
				wacher.Dispose();
			}
			wachers.Clear();
		}
	}

	public void Dispose()
	{
		Clean();
	}
}
