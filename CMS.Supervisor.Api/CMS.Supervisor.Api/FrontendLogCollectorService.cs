using System;
using System.Threading;
using System.Threading.Tasks;
using CMS.Supervisor.Services;
using Microsoft.AspNetCore.SignalR;

namespace CMS.Supervisor.Api;

public class FrontendLogCollectorService : IFrontendLogCollectorService
{
	private readonly IHubContext<FrontendLogHub> _hubContext;

	private volatile TaskCompletionSource<(string FileName, byte[] Data)>? _pending;

	private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);

	private int _connectionCount;

	public FrontendLogCollectorService(IHubContext<FrontendLogHub> hubContext)
	{
		_hubContext = hubContext;
	}

	public void OnClientConnected()
	{
		Interlocked.Increment(ref _connectionCount);
	}

	public void OnClientDisconnected()
	{
		Interlocked.Decrement(ref _connectionCount);
	}

	public async Task<(string FileName, byte[] Data)?> CollectAsync(DateTime startDate, DateTime endDate, CancellationToken ct)
	{
		if (_connectionCount <= 0)
		{
			return null;
		}
		await _lock.WaitAsync(ct);
		_pending = new TaskCompletionSource<(string, byte[])>(TaskCreationOptions.RunContinuationsAsynchronously);
		_lock.Release();
		try
		{
			await _hubContext.Clients.All.SendAsync("CollectFrontendLog", startDate.ToString("yyyy-MM-dd"), endDate.ToString("yyyy-MM-dd"), ct);
			using CancellationTokenSource timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
			timeoutCts.CancelAfter(TimeSpan.FromSeconds(50.0));
			try
			{
				return await _pending.Task.WaitAsync(timeoutCts.Token);
			}
			catch (OperationCanceledException) when (!ct.IsCancellationRequested)
			{
				return null;
			}
		}
		finally
		{
			_pending = null;
		}
	}

	public bool ReceiveUpload(string fileName, byte[] data)
	{
		return _pending?.TrySetResult((fileName, data)) ?? false;
	}
}
