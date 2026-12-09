using System;

namespace CMS.Plugin.DataEvent.Hubs;

public class CallIntervalRequest
{
	public DateTime StartTime { get; set; }

	public int Interval { get; set; }

	public CallIntervalTypes IntervalType { get; set; }

	public DateTime? EndTime { get; set; }
}
