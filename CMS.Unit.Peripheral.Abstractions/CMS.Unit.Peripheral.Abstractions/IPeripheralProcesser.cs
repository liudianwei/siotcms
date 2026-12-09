using System;
using System.Threading;
using System.Threading.Tasks;

namespace CMS.Unit.Peripheral.Abstractions;

public interface IPeripheralProcesser : IDisposable
{
	bool IsRunning { get; }

	StartPeripheralContext Context { get; }

	Task StartAsync(CancellationToken token = default(CancellationToken));

	Task StopAsync(CancellationToken token = default(CancellationToken));
}
