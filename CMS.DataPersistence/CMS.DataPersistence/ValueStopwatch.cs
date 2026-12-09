using System;
using System.Diagnostics;

namespace CMS.DataPersistence;

public struct ValueStopwatch
{
	private static readonly double TimestampToTicks = 10000000.0 / (double)Stopwatch.Frequency;

	private readonly long _startTimestamp;

	public bool IsActive => _startTimestamp != 0;

	private ValueStopwatch(long startTimestamp)
	{
		_startTimestamp = startTimestamp;
	}

	public static ValueStopwatch StartNew()
	{
		return new ValueStopwatch(Stopwatch.GetTimestamp());
	}

	public TimeSpan GetElapsedTime()
	{
		if (!IsActive)
		{
			throw new InvalidOperationException("An uninitialized, or 'default', ValueStopwatch cannot be used to get elapsed time.");
		}
		long num = Stopwatch.GetTimestamp() - _startTimestamp;
		return new TimeSpan((long)(TimestampToTicks * (double)num));
	}
}
