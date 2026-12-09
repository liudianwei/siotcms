using System;
using System.Threading;
using System.Threading.Tasks;
using CMS.Unit.Peripheral.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Peripheral.Abstractions;

public class CapabilityFire
{
	private int raised;

	public DelayExecuter? DelayExecuter { get; }

	public PeripheralCapability Capability { get; }

	public bool Raised => Volatile.Read(ref raised) != 0;

	public event Action<PeripheralCapability, bool>? RaisedChanged;

	public CapabilityFire(PeripheralCapability capability, TimeSpan? delayTimeSpan, ILogger logger)
	{
		Capability = capability;
		if (delayTimeSpan.HasValue)
		{
			DelayExecuter = new DelayExecuter(delayTimeSpan.Value, logger);
		}
	}

	public bool SetRaise(bool raised)
	{
		if (raised)
		{
			DelayExecuter?.Renew(() =>
			{
				SetRaise(raised: false);
				return Task.CompletedTask;
			});
		}
		if (raised)
		{
			if (Interlocked.CompareExchange(ref this.raised, 0, 1) == 1)
			{
				RaisedChanged?.Invoke(Capability, raised);
				return true;
			}
		}
		else if (Interlocked.CompareExchange(ref this.raised, 1, 0) == 0)
		{
			RaisedChanged?.Invoke(Capability, raised);
			return true;
		}
		return false;
	}
}
