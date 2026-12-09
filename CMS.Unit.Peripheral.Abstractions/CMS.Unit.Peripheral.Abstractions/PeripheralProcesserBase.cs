using System;
using System.Threading;
using System.Threading.Tasks;

namespace CMS.Unit.Peripheral.Abstractions;

public abstract class PeripheralProcesserBase : IPeripheralProcesser, IDisposable
{
	private bool isDisposed;

	private long isRunning;

	public bool IsDisposed => isDisposed;

	public bool IsRunning => Interlocked.Read(ref isRunning) != 0;

	public StartPeripheralContext Context { get; }

	protected PeripheralProcesserBase(StartPeripheralContext context)
	{
		Context = context;
	}

	public void Dispose()
	{
		if (!isDisposed)
		{
			OnDisposed();
			isDisposed = true;
		}
	}

	protected virtual void OnDisposed()
	{
	}

	protected abstract Task OnStartAsync(CancellationToken token = default(CancellationToken));

	protected abstract Task OnStopAsync(CancellationToken token = default(CancellationToken));

	public Task StartAsync(CancellationToken token = default(CancellationToken))
	{
		if (Interlocked.CompareExchange(ref isRunning, 1L, 0L) == 0L)
		{
			return OnStartAsync(token);
		}
		return Task.CompletedTask;
	}

	public Task StopAsync(CancellationToken token = default(CancellationToken))
	{
		if (Interlocked.CompareExchange(ref isRunning, 0L, 1L) == 1)
		{
			return OnStopAsync(token);
		}
		return Task.CompletedTask;
	}
}
