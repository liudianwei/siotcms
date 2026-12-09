using System;

namespace CMS.Unit.Trend.Abstractions;

public static class DtoUtil
{
	public static DateTime LocalTime { get; } = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));

	public static long DateTimeToTimeStampMs(DateTime dateTime)
	{
		return (long)(dateTime - LocalTime).TotalMilliseconds;
	}
}
