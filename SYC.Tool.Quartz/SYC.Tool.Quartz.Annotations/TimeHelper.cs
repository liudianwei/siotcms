using System;

namespace SYC.Tool.Quartz.Annotations;

internal static class TimeHelper
{
	public static TimeSpan GetTime(TimeTypes timeType, int count)
	{
		return timeType switch
		{
			TimeTypes.Milliseconds => TimeSpan.FromMilliseconds(count), 
			TimeTypes.Second => TimeSpan.FromSeconds(count), 
			TimeTypes.Minute => TimeSpan.FromMinutes(count), 
			TimeTypes.Hour => TimeSpan.FromHours(count), 
			TimeTypes.Day => TimeSpan.FromDays(count), 
			TimeTypes.Week => TimeSpan.FromDays(count * 7), 
			_ => throw new NotSupportedException(timeType.ToString()), 
		};
	}
}
