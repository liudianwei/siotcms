using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Peripheral.Abstractions;

public class DelayExecuter : IDisposable
{
	private long startTime;

	private int changeCount;

	private Func<Task>? executer;

	private readonly CancellationTokenSource tokenSource;

	public Task Task { get; }

	public TimeSpan Delay { get; }

	public ILogger Logger { get; }

	public DelayExecuter(TimeSpan delay, ILogger logger)
	{
		Delay = delay;
		startTime = Stopwatch.GetTimestamp();
		tokenSource = new CancellationTokenSource();
		Task = System.Threading.Tasks.Task.Factory.StartNew(LoopRaise, this, TaskCreationOptions.LongRunning);
		Logger = logger;
	}

	private async void LoopRaise(object? state)
	{
		DelayExecuter executer = (DelayExecuter)state;
		_ = executer.Delay;
		while (!executer.tokenSource.IsCancellationRequested)
		{
			try
			{
				long num = executer.startTime;
				TimeSpan timeSpan = new TimeSpan(Stopwatch.GetTimestamp() - num);
				int num2 = Volatile.Read(ref executer.changeCount);
				if (timeSpan >= Delay && num2 > 0)
				{
					Task task = Volatile.Read(ref executer.executer)?.Invoke();
					if (task != null)
					{
						await task;
					}
					Volatile.Write(ref executer.startTime, Stopwatch.GetTimestamp());
					Volatile.Write(ref executer.changeCount, 0);
				}
			}
			catch (Exception ex)
			{
				executer.Logger.LogError(ex.ToString());
			}
			finally
			{
				await System.Threading.Tasks.Task.Delay(100);
			}
		}
		executer.tokenSource.Dispose();
	}

	public void Renew(Func<Task> execute)
	{
		Volatile.Write(ref executer, execute);
		Volatile.Write(ref startTime, Stopwatch.GetTimestamp());
		Interlocked.Increment(ref changeCount);
	}

	public void Dispose()
	{
		tokenSource?.Cancel();
	}
}
