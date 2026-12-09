using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Channels;

namespace CMS.Plugin.RuntimeVariable;

internal readonly struct TraceInfo<TResult>(Activity? activity, TimeSpan timeout) : IDisposable
{
	public Channel<TResult> ResultChannel { get; } = Channel.CreateBounded<TResult>(new BoundedChannelOptions(1)
	{
		SingleReader = true,
		SingleWriter = true,
		FullMode = BoundedChannelFullMode.DropWrite
	});

	public CancellationTokenSource CancellationTokenSource { get; } = new CancellationTokenSource(timeout);

	public Activity? Activity { get; } = activity;

	public void Dispose()
	{
		CancellationTokenSource.Cancel();
		Activity?.Dispose();
	}
}
