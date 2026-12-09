using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Connection;

public class ExecuteCacheManager
{
	private CancellationTokenSource tokenSource;

	private readonly ConcurrentDictionary<long, ConcurrentQueue<ExecuteCache>> caches = new ConcurrentDictionary<long, ConcurrentQueue<ExecuteCache>>();

	private readonly ILogger<ExecuteCacheManager> logger;

	public ExecuteCacheManager(ILogger<ExecuteCacheManager> logger)
	{
		tokenSource = new CancellationTokenSource();
		this.logger = logger;
	}

	public void Add(long connectionItemId, ExecuteCache cache)
	{
		caches.AddOrUpdate(connectionItemId, (long k) =>
		{
			ConcurrentQueue<ExecuteCache> concurrentQueue = new ConcurrentQueue<ExecuteCache>();
			concurrentQueue.Enqueue(cache);
			Task.Factory.StartNew((Func<object?, Task>)RunAsync, (object?)concurrentQueue, TaskCreationOptions.LongRunning);
			return concurrentQueue;
		}, (long k, ConcurrentQueue<ExecuteCache> o) =>
		{
			if (o.Count <= 10000)
			{
				o.Enqueue(cache);
			}
			return o;
		});
	}

	public void Reset()
	{
		tokenSource.Cancel();
		tokenSource = new CancellationTokenSource();
		caches.Clear();
	}

	private async Task RunAsync(object? state)
	{
		CancellationTokenSource ts = tokenSource;
		ConcurrentQueue<ExecuteCache> quene = (ConcurrentQueue<ExecuteCache>)state;
		while (!ts.IsCancellationRequested)
		{
			try
			{
				if (!quene.TryPeek(out ExecuteCache result))
				{
					await Task.Delay(100).ConfigureAwait(continueOnCapturedContext: false);
					continue;
				}
				logger.LogInformation($"{result.ConnectionItem.Id}-->{result.Sql}");
				await result.ExecuteAsync().ConfigureAwait(continueOnCapturedContext: false);
				quene.TryDequeue(out ExecuteCache _);
			}
			catch (Exception ex)
			{
				logger.LogError(ex.ToString());
				await Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}
}
