using System;
using System.Threading;
using Diagnostics.Helpers;

namespace CMS.Unit.RuntimeValue.Internals;

internal class IntervalRuntimeValueEventCounter : RuntimeValueEventCounter, IDisposable
{
	private int isChanged;

	private readonly Timer timer;

	public IntervalRuntimeValueEventCounter(TimeSpan interval)
	{
		timer = new Timer(OnTimerRaise, this, TimeSpan.Zero, interval);
	}

	protected override void OnUpdated(ICounterPayload payload)
	{
		Interlocked.CompareExchange(ref isChanged, 1, 0);
	}

	private void OnTimerRaise(object? state)
	{
		if (Interlocked.CompareExchange(ref isChanged, 0, 1) == 1)
		{
			RaiseChanged();
		}
	}

	public void Dispose()
	{
		timer.Dispose();
	}
}
