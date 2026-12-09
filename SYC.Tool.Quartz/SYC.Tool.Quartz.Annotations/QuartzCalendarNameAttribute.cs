using System;

namespace SYC.Tool.Quartz.Annotations;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public class QuartzCalendarNameAttribute : Attribute
{
	public string CalendarName { get; }

	public QuartzCalendarNameAttribute(string calendarName)
	{
		CalendarName = calendarName ?? throw new ArgumentNullException("calendarName");
	}
}
