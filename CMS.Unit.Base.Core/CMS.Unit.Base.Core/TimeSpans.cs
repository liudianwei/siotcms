using System;

namespace CMS.Unit.Base.Core;

public class TimeSpans
{
	public DateTime StartTime { get; set; }

	public DateTime EndTime { get; set; }

	public bool InSpan(DateTime dateTime)
	{
		if (dateTime >= StartTime)
		{
			return dateTime <= EndTime;
		}
		return false;
	}
}
