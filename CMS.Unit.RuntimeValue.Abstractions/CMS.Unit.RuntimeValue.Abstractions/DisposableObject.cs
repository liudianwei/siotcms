using System;

namespace CMS.Unit.RuntimeValue.Abstractions;

public sealed class DisposableObject : IDisposable
{
	private Action Disposed { get; }

	public DisposableObject(Action disposed)
	{
		Disposed = disposed;
	}

	public void Dispose()
	{
		Disposed();
	}
}
