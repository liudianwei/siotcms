using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Threading;
using System.Threading.Tasks;

namespace CMS.Unit.RuntimeValue.Internals;

internal static class DelayMeter
{
	internal class ActivityContext
	{
		private int isDone;

		private TimeSpan timeout;

		private string traceId;

		public Activity CurrentActivity { get; }

		public Task SelfKillTask { get; }

		public ActivityContext(string traceId, Activity activity, TimeSpan timeout)
		{
			this.traceId = traceId;
			this.timeout = timeout;
			CurrentActivity = activity;
			SelfKillTask = Task.Factory.StartNew((Func<object?, Task>)(async (object? state) =>
			{
				ActivityContext ctx = (ActivityContext)state;
				await Task.Delay(ctx.timeout);
				if (Interlocked.CompareExchange(ref ctx.isDone, 1, 0) == 0 && writeSource.TryRemove(ctx.traceId, out ActivityContext _))
				{
					Activity currentActivity = ctx.CurrentActivity;
					ActivityTagsCollection tags = new ActivityTagsCollection(new KeyValuePair<string, object>[1]
					{
						new KeyValuePair<string, object>("timeout", ctx.timeout)
					});
					currentActivity.AddEvent(new ActivityEvent("Timeout", default, tags));
					ctx.CurrentActivity.SetStatus(ActivityStatusCode.Error);
					ctx.CurrentActivity.Dispose();
				}
			}), (object?)this);
		}

		public void SetOk()
		{
			if (Interlocked.CompareExchange(ref isDone, 1, 0) == 0)
			{
				CurrentActivity.AddEvent(new ActivityEvent("ReceivedChanged"));
				CurrentActivity.Dispose();
			}
		}
	}

	internal static readonly ConcurrentDictionary<string, ActivityContext> writeSource;

	public const string MeterName = "CMS.RuntimeValue.Delay";

	private static readonly Meter siotMeter;

	public static readonly DelayInfo writeDelay;

	public static readonly DelayInfo readDelay;

	static DelayMeter()
	{
		writeSource = new ConcurrentDictionary<string, ActivityContext>();
		siotMeter = new Meter("CMS.RuntimeValue.Delay", typeof(DelayMeter).Assembly.GetName().Version?.ToString());
		writeDelay = new DelayInfo(siotMeter, siotMeter.CreateHistogram<double>("write.delay", "ms", null));
		readDelay = new DelayInfo(siotMeter, siotMeter.CreateHistogram<double>("read.delay", "ms", null));
	}
}
