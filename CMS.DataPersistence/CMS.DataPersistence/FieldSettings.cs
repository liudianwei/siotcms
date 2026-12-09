using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Ao.Stock;

namespace CMS.DataPersistence;

public class FieldSettings : Dictionary<string, object>
{
	public string Id;

	public string Name;

	public string ReplaceName;

	public string TimeFormat;

	public string AliasName;

	public Func<string, DateTime, string> TimeFormatFetcher;

	public Action<Utf8JsonWriter, string, DateTime> DateTimeFormat;

	public Type? Type;

	public TimePartHandleType HandleType;

	public bool IgnoreReturn;

	public bool IsGrouping;

	public bool IsMultipleLanguage;

	public string RawModeString { get; set; }

	public bool IsDateTime
	{
		get
		{
			if (!(typeof(DateTime) == Type))
			{
				return typeof(DateTime?) == Type;
			}
			return true;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int GetWeak(DateTime time)
	{
		return CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(time, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string GetWeakStr(DateTime time)
	{
		int weak = GetWeak(time);
		if (weak >= 9)
		{
			return weak.ToString();
		}
		return "0" + weak;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int GetQuarter(DateTime time)
	{
		return (time.Month - 1) / 3 + 1;
	}

	public T GetOrDefault<T>(string name)
	{
		if (TryGetValue(name, out object value) && value is T)
		{
			return (T)value;
		}
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int CutLength(TimePartHandleType type)
	{
		return type switch
		{
			TimePartHandleType.Year => 4, 
			TimePartHandleType.YearToMonth => 7, 
			TimePartHandleType.YearToDay => 10, 
			TimePartHandleType.YearToHour => 13, 
			TimePartHandleType.YearToMinute => 16, 
			_ => 19, 
		};
	}

	public static Action<Utf8JsonWriter, string, DateTime> GetDateTimeFormatter(TimePartHandleType type)
	{
		return type switch
		{
			TimePartHandleType.Year => (Action<Utf8JsonWriter, string, DateTime>)WriteYear, 
			TimePartHandleType.YearToMonth => WriteYearToMonth, 
			TimePartHandleType.YearToDay => WriteYearToDay, 
			TimePartHandleType.YearToHour => WriteYearToHour, 
			TimePartHandleType.YearToMinute => WriteYearToMinute, 
			TimePartHandleType.YearToSecond => WriteYearToSecond, 
			TimePartHandleType.YearToMillisecond => WriteYearToMillisecond, 
			TimePartHandleType.Weak => WriteWeak, 
			TimePartHandleType.Quarter => WriteQuarter, 
			TimePartHandleType.Month => WriteMonth, 
			TimePartHandleType.MonthToDay => WriteMonthToDay, 
			TimePartHandleType.Day => WriteDay, 
			TimePartHandleType.Hour => WriteHour, 
			TimePartHandleType.HourToMinute => WriteHourToMinute, 
			TimePartHandleType.HourToSecond => WriteHourToSecond, 
			TimePartHandleType.HourToMillisecond => WriteHourToMillisecond, 
			TimePartHandleType.Minute => WriteMinute, 
			TimePartHandleType.MinuteToSecond => WriteMinuteToSecond, 
			TimePartHandleType.MinuteToMillisecond => WriteMinuteToMillisecond, 
			TimePartHandleType.Second => WriteSecond, 
			TimePartHandleType.SecondToMillisecond => WriteSecondToMillisecond, 
			TimePartHandleType.Millisecond => WriteMillisecond, 
			_ => WriteYearToSecond, 
		};
	}

	private static void WriteQuarter(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.Year + "-" + GetQuarter(time));
	}

	private static void WriteWeak(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.Year + "-" + GetWeakStr(time));
	}

	private static void WriteYear(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("yyyy"));
	}

	private static void WriteYearToMonth(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("yyyy-MM"));
	}

	private static void WriteYearToDay(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("yyyy-MM-dd"));
	}

	private static void WriteYearToHour(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("yyyy-MM-dd HH"));
	}

	private static void WriteYearToMinute(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("yyyy-MM-dd HH:mm"));
	}

	private static void WriteYearToSecond(Utf8JsonWriter writer, string name, DateTime time)
	{
		Span<char> buffer = stackalloc char[19];
		DateTimeToStringHelper.ToFullString(time, ref buffer);
		writer.WriteString(name, buffer);
	}

	private static void WriteYearToMillisecond(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("yyyy-MM-dd HH:mm:ss.fff"));
	}

	private static void WriteMonth(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("MM"));
	}

	private static void WriteMonthToDay(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("MM-dd"));
	}

	private static void WriteDay(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("dd"));
	}

	private static void WriteHour(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("HH"));
	}

	private static void WriteHourToMinute(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("HH:mm"));
	}

	private static void WriteHourToSecond(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("HH:mm:ss"));
	}

	private static void WriteHourToMillisecond(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("HH:mm:ss.fff"));
	}

	private static void WriteMinute(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("mm"));
	}

	private static void WriteMinuteToSecond(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("mm:ss"));
	}

	private static void WriteMinuteToMillisecond(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("mm:ss.fff"));
	}

	private static void WriteSecond(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("ss"));
	}

	private static void WriteSecondToMillisecond(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("ss.fff"));
	}

	private static void WriteMillisecond(Utf8JsonWriter writer, string name, DateTime time)
	{
		writer.WriteString(name, time.ToString("fff"));
	}
}
