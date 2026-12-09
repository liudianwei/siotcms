using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using CMS.Framework.Expression.Attributes;

namespace CMS.Framework.Expression.Functions;

public class ContextFunctions
{
	public const string ContextName = "this";

	public const string DateTimeFunctionTypeKey = "日期与时间";

	public const string LogicalFunctionTypeKey = "逻辑";

	public const string MathFunctionTypeKey = "数学";

	public const string SystemFunctionTypeKey = "系统";

	public const string TextFunctionTypeKey = "文本";

	[FunctionDescription("日期与时间", Comment = "返回特定日期的日期值", Example = "DATE(2024, 1, 1)")]
	public DateTime? DATE([ParameterDescription("代表年份的数值")] decimal? year, [ParameterDescription("代表月份的数值")] decimal? month, [ParameterDescription("代表月份中第几天的数值")] decimal? day)
	{
		if (!year.HasValue || !month.HasValue || !day.HasValue)
		{
			return null;
		}
		return new DateTime(decimal.ToInt32(year.Value), decimal.ToInt32(month.Value), decimal.ToInt32(day.Value)).Date;
	}

	[FunctionDescription("日期与时间", Comment = "从字符串转化为日期值", Example = "DATEVALUE(\"2024-01-01\")")]
	public DateTime? DATEVALUE([ParameterDescription("日期字符串")] string? date_text)
	{
		if (string.IsNullOrWhiteSpace(date_text))
		{
			return null;
		}
		if (!DateTime.TryParse(date_text, out var result))
		{
			return null;
		}
		return result.Date;
	}

	[FunctionDescription("日期与时间", Comment = "返回特定时间的时间值", Example = "TIME(12, 0, 0)")]
	public DateTime? TIME([ParameterDescription("代表小时的数值")] decimal? hour, [ParameterDescription("代表分钟的数值")] decimal? minute, [ParameterDescription("代表秒的数值")] decimal? second)
	{
		if (!hour.HasValue || !minute.HasValue || !second.HasValue)
		{
			return null;
		}
		return new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, decimal.ToInt32(hour.Value), decimal.ToInt32(minute.Value), decimal.ToInt32(second.Value));
	}

	[FunctionDescription("日期与时间", Comment = "从字符串转化为时间值", Example = "TIMEVALUE(\"12:00:00\")")]
	public DateTime? TIMEVALUE([ParameterDescription("时间字符串")] string time_text)
	{
		if (string.IsNullOrWhiteSpace(time_text))
		{
			return null;
		}
		if (!DateTime.TryParse(time_text, out var result))
		{
			return null;
		}
		return result;
	}

	[Obsolete]
	[FunctionDescription("文本", Hidden = true)]
	public DateTime? TODATE(string? date_text)
	{
		return DATEVALUE(date_text);
	}

	[FunctionDescription("日期与时间", Comment = "返回两个日期值之间的天数", Example = "DAYS(Date1, Date2)")]
	public decimal? DAYS([ParameterDescription("结束日期")] DateTime? end_date, [ParameterDescription("起始日期")] DateTime? start_date)
	{
		if (!end_date.HasValue || !start_date.HasValue)
		{
			return null;
		}
		return (end_date.Value - start_date.Value).Days;
	}

	[FunctionDescription("日期与时间", Comment = "计算两个日期值之间的天数、月数或年数", Example = "DATEDIF(Date1, Date2, \"D\")")]
	public decimal? DATEDIF([ParameterDescription("起始日期")] DateTime? start_date, [ParameterDescription("结束日期")] DateTime? end_date, [ParameterDescription("比较单位：所需信息的返回类型（\"Y\",\"M\",\"D\"）")] string? unit)
	{
		if (!start_date.HasValue || !end_date.HasValue || unit == null)
		{
			return null;
		}
		switch (unit)
		{
		case "Y":
		{
			int num2 = end_date.Value.Year - start_date.Value.Year;
			if (end_date.Value.Month < start_date.Value.Month || (end_date.Value.Month == start_date.Value.Month && end_date.Value.Day < start_date.Value.Day))
			{
				num2--;
			}
			return num2;
		}
		case "M":
		{
			int num = (end_date.Value.Year - start_date.Value.Year) * 12 + end_date.Value.Month - start_date.Value.Month;
			if (end_date.Value.Day < start_date.Value.Day)
			{
				num--;
			}
			return num;
		}
		case "D":
			return (end_date.Value - start_date.Value).Days;
		default:
			return null;
		}
	}

	[FunctionDescription("日期与时间", Comment = "返回当前日期时间值", Example = "NOW()")]
	public DateTime NOW()
	{
		return DateTime.Now;
	}

	[FunctionDescription("日期与时间", Comment = "返回当前日期值", Example = "TODAY()")]
	public DateTime TODAY()
	{
		return DateTime.Today;
	}

	[FunctionDescription("日期与时间", Comment = "返回日期时间值的年份值", Example = "YEAR(Date1)")]
	public decimal? YEAR([ParameterDescription("日期时间值")] DateTime? datetime)
	{
		if (!datetime.HasValue)
		{
			return null;
		}
		return datetime.Value.Year;
	}

	[FunctionDescription("日期与时间", Comment = "返回日期时间值的月份值", Example = "MONTH(Date1)")]
	public decimal? MONTH([ParameterDescription("日期时间值")] DateTime? datetime)
	{
		if (!datetime.HasValue)
		{
			return null;
		}
		return datetime.Value.Month;
	}

	[FunctionDescription("日期与时间", Comment = "返回日期时间值的日值", Example = "DAY(Date1)")]
	public decimal? DAY([ParameterDescription("日期时间值")] DateTime? datetime)
	{
		if (!datetime.HasValue)
		{
			return null;
		}
		return datetime.Value.Day;
	}

	[FunctionDescription("日期与时间", Comment = "返回日期时间值的小时值", Example = "HOUR(Date1)")]
	public decimal? HOUR([ParameterDescription("日期时间值")] DateTime? datetime)
	{
		if (!datetime.HasValue)
		{
			return null;
		}
		return datetime.Value.Hour;
	}

	[FunctionDescription("日期与时间", Comment = "返回日期时间值的分钟值", Example = "MINUTE(Date1)")]
	public decimal? MINUTE([ParameterDescription("日期时间值")] DateTime? datetime)
	{
		if (!datetime.HasValue)
		{
			return null;
		}
		return datetime.Value.Minute;
	}

	[FunctionDescription("日期与时间", Comment = "返回日期时间值的秒值", Example = "SECOND(Date1)")]
	public decimal? SECOND([ParameterDescription("日期时间值")] DateTime? datetime)
	{
		if (!datetime.HasValue)
		{
			return null;
		}
		return datetime.Value.Second;
	}

	[FunctionDescription("日期与时间", Comment = "返回起始日期之前或之后相隔指定天数的某一日期", Example = "ADDDAY(Date1, 3)")]
	public DateTime? ADDDAY([ParameterDescription("起始日期")] DateTime? start_date, [ParameterDescription("天数")] decimal? days)
	{
		if (!start_date.HasValue || !days.HasValue)
		{
			return null;
		}
		long num = (long)Math.Truncate(days.Value);
		return start_date.Value.AddDays(num);
	}

	[FunctionDescription("日期与时间", Comment = "返回起始日期之前或之后相隔指定工作日的某一日期", Example = "WORKDAY(Date1, 3)")]
	public DateTime? WORKDAY([ParameterDescription("起始日期")] DateTime? start_date, [ParameterDescription("工作日天数")] decimal? days, [ParameterDescription("假期日期")] params DateTime?[]? holidays)
	{
		if (!start_date.HasValue || !days.HasValue)
		{
			return null;
		}
		DateTime value = start_date.Value;
		long num = (long)Math.Truncate(days.Value);
		if (num == 0L)
		{
			return value;
		}
		HashSet<DateTime> hashSet = new HashSet<DateTime>();
		if (holidays != null)
		{
			for (int i = 0; i < holidays.Length; i++)
			{
				DateTime? dateTime = holidays[i];
				if (dateTime.HasValue)
				{
					hashSet.Add(dateTime.Value.Date);
				}
			}
		}
		int num2 = ((num > 0) ? 1 : (-1));
		for (long num3 = Math.Abs(num); num3 > 0; num3--)
		{
			value = value.AddDays(num2);
			while (true)
			{
				DayOfWeek dayOfWeek = value.DayOfWeek;
				bool flag = ((dayOfWeek == DayOfWeek.Sunday || dayOfWeek == DayOfWeek.Saturday) ? true : false);
				if (!flag && !hashSet.Contains(value.Date))
				{
					break;
				}
				value = value.AddDays(num2);
			}
		}
		return value;
	}

	[FunctionDescription("日期与时间", Comment = "返回起始日期和结束日期之间的全部工作日数", Example = "NETWORKDAYS(Date1, Date2)")]
	public decimal? NETWORKDAYS([ParameterDescription("起始日期")] DateTime? start_date, [ParameterDescription("结束日期")] DateTime? end_date, [ParameterDescription("假期日期")] params DateTime?[]? holiday)
	{
		if (!start_date.HasValue || !end_date.HasValue || start_date > end_date)
		{
			return null;
		}
		DateTime date = start_date.Value.Date;
		DateTime date2 = end_date.Value.Date;
		int num = (date2 - date).Days + 1;
		int num2 = num / 7;
		if (num > num2 * 7)
		{
			int num3 = (int)((date.DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : date.DayOfWeek);
			int num4 = (int)((date2.DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : date2.DayOfWeek);
			if (num4 < num3)
			{
				num4 += 7;
			}
			if (num3 <= 6)
			{
				if (num4 >= 7)
				{
					num -= 2;
				}
				else if (num4 >= 6)
				{
					num--;
				}
			}
			else if (num3 <= 7 && num4 >= 7)
			{
				num--;
			}
		}
		num -= num2 + num2;
		if (holiday != null)
		{
			foreach (DateTime item in from x in holiday
				where x.HasValue
				select x.Value.Date)
			{
				if (date <= item && item <= date2)
				{
					num--;
				}
			}
		}
		return num;
	}

	[FunctionDescription("日期与时间", Comment = "返回一周中的第几天数值", Example = "")]
	public decimal? WEEKDAY([ParameterDescription("日期时间值")] DateTime? datetime, [ParameterDescription("可选，返回值类型，默认1")] decimal? return_type = 1m)
	{
		if (!datetime.HasValue || !return_type.HasValue)
		{
			return null;
		}
		int dayOfWeek = (int)datetime.Value.DayOfWeek;
		decimal value = return_type.Value;
		if (value == 1m)
		{
			return dayOfWeek + 1;
		}
		if (value == 2m)
		{
			return (dayOfWeek == 0) ? 7 : dayOfWeek;
		}
		if (value == 3m)
		{
			return (dayOfWeek - 1 == -1) ? 6 : (dayOfWeek - 1);
		}
		if (value >= 11m && value <= 17m)
		{
			decimal num = value - 11m;
			decimal num2 = (decimal)dayOfWeek - num;
			if (num2 <= 0m)
			{
				num2 = 7m + num2;
			}
			return num2;
		}
		return null;
	}

	[FunctionDescription("日期与时间", Comment = "返回一年中的周数", Example = "")]
	public decimal? WEEKNUM([ParameterDescription("日期时间值")] DateTime? datetime, [ParameterDescription("可选，返回值类型，默认1")] decimal? return_type = 1m)
	{
		if (!datetime.HasValue || !return_type.HasValue)
		{
			return null;
		}
		DateTime date = datetime.Value.Date;
		decimal value = return_type.Value;
		return CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(date, CalendarWeekRule.FirstDay, (DayOfWeek)(int)(0m + value - 1m));
	}

	[FunctionDescription("逻辑", Comment = "返回逻辑值 true", Example = "TRUE() -> true", Hidden = true)]
	public bool TRUE()
	{
		return true;
	}

	[FunctionDescription("逻辑", Comment = "返回逻辑值 false", Example = "FALSE() -> false", Hidden = true)]
	public bool FALSE()
	{
		return false;
	}

	[FunctionDescription("逻辑", Comment = "对参数的逻辑值求反", Example = "NOT(TRUE()) -> false", Hidden = true)]
	public bool? NOT([ParameterDescription("计算结果为true或false的值或表达式")] bool? logical)
	{
		return !logical;
	}

	[FunctionDescription("逻辑", Comment = "检查是否所有参数均为true，如果所有参数值均为true，则返回true；如果一个或多个参数为false，则返回false", Example = "AND(1 == 1, 2 == 2) -> true")]
	public bool? AND([ParameterDescription("计算结果为true或false的值或表达式，可传入多个参数")] params bool?[]? logical)
	{
		if (logical == null || logical.Length == 0)
		{
			return null;
		}
		return logical.All((bool? x) => x.HasValue && x.Value);
	}

	[FunctionDescription("逻辑", Comment = "如果任一参数值为true，则返回true；只有当所有参数值均为false时才返回false", Example = "OR(1 == 1, 1 == 2) -> true")]
	public bool? OR([ParameterDescription("计算结果为true或false的值或表达式，可传入多个参数")] params bool?[]? logical)
	{
		if (logical == null || logical.Length == 0)
		{
			return null;
		}
		return logical.Any((bool? x) => x.HasValue && x.Value);
	}

	[FunctionDescription("逻辑", Comment = "返回所有参数的异或逻辑值当参数的逻辑值中奇数个为true时，函数返回true；当参数的逻辑值中偶数个为true时，函数返回false", Example = "XOR(true, false) -> true")]
	public bool? XOR([ParameterDescription("计算结果为true或false的值或表达式，可传入多个参数")] params bool?[]? logical)
	{
		if (logical == null || logical.Length == 0)
		{
			return null;
		}
		return logical.Count((bool? x) => x.HasValue && x.Value) % 2 != 0;
	}

	[FunctionDescription("逻辑", Comment = "当逻辑表达式的值为true时返回一个值，当其为false时返回另一个值", Example = "成绩 == 80 -> IF(成绩 > 60, \"及格\", \"不及格\") -> \"及格\"")]
	public TValue? IF<TValue>([ParameterDescription("计算结果为true或false的任何值或表达式")] bool? logical_test, [ParameterDescription("当“逻辑表达式”为true时的返回值")] TValue value_if_true, [ParameterDescription("当“逻辑表达式”为false时的返回值")] TValue value_if_false)
	{
		if (!logical_test.HasValue)
		{
			return default;
		}
		if (logical_test != true)
		{
			return value_if_false;
		}
		return value_if_true;
	}

	[FunctionDescription("数学", Comment = "返回数值的绝对值", Example = "ABS(-123) -> 123")]
	public decimal? ABS([ParameterDescription("要返回其绝对值的数值")] decimal? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Abs(number.Value);
	}

	[FunctionDescription("数学", Comment = "返回0和1之间的一个随机实数", Example = "RAND() -> 0.123")]
	public decimal RAND()
	{
		return (decimal)new Random().Next(0, 1000000000) / 1000000000m;
	}

	[FunctionDescription("数学", Comment = "返回位于两个指定数之间的一个随机整数", Example = "RANDBETWEEN(1, 100) -> 50")]
	public decimal? RANDBETWEEN([ParameterDescription("返回的最小整数")] decimal? bottom, [ParameterDescription("返回的最大整数")] decimal? top)
	{
		if (!bottom.HasValue || !top.HasValue)
		{
			return null;
		}
		long minValue = decimal.ToInt64(bottom.Value);
		long num = decimal.ToInt64(top.Value);
		return new Random().NextInt64(minValue, num + 1);
	}

	[FunctionDescription("数学", Comment = "将数值的指定位数以下进行四舍五入", Example = "ROUND(123.456, 2) -> 123.46")]
	public decimal? ROUND([ParameterDescription("要舍入的数值")] decimal? number, [ParameterDescription("舍入位数")] decimal? num_digits)
	{
		if (!number.HasValue || !num_digits.HasValue)
		{
			return null;
		}
		return Round(number.Value, num_digits.Value, MidpointRounding.AwayFromZero);
	}

	[FunctionDescription("数学", Comment = "向绝对值增大的方向舍入数字", Example = "ROUNDUP(123.456, 2) -> 123.46")]
	public decimal? ROUNDUP([ParameterDescription("要舍入的数值")] decimal? number, [ParameterDescription("舍入位数")] decimal? num_digits)
	{
		if (!number.HasValue || !num_digits.HasValue)
		{
			return null;
		}
		MidpointRounding mode = ((number.Value >= 0m) ? MidpointRounding.ToPositiveInfinity : MidpointRounding.ToNegativeInfinity);
		return Round(number.Value, num_digits.Value, mode);
	}

	[FunctionDescription("数学", Comment = "向绝对值减小的方向舍入数字", Example = "ROUNDDOWN(123.456, 2) -> 123.45")]
	public decimal? ROUNDDOWN([ParameterDescription("要舍入的数值")] decimal? number, [ParameterDescription("舍入位数")] decimal? num_digits)
	{
		if (!number.HasValue || !num_digits.HasValue)
		{
			return null;
		}
		MidpointRounding mode = ((number.Value >= 0m) ? MidpointRounding.ToNegativeInfinity : MidpointRounding.ToPositiveInfinity);
		return Round(number.Value, num_digits.Value, mode);
	}

	[FunctionDescription("数学", Comment = "将数值的指定位数以下舍弃", Example = "TRUNC(123.456) -> 123")]
	public decimal? TRUNC([ParameterDescription("要舍入的数值")] decimal? number, [ParameterDescription("可选，舍入位数，默认为0")] decimal? num_digits = 0m)
	{
		if (!number.HasValue || !num_digits.HasValue || num_digits.Value < 0m)
		{
			return null;
		}
		if (num_digits.Value == 0m)
		{
			return decimal.Truncate(number.Value);
		}
		decimal num = (decimal)Math.Pow(10.0, (int)num_digits.Value);
		return Math.Truncate(number.Value * num) / num;
	}

	[FunctionDescription("数学", Comment = "求参数的和，对文本或空值忽略不计", Example = "SUM(1, 2, 3, 4) -> 10")]
	public decimal? SUM([ParameterDescription("参数")] params decimal?[]? number)
	{
		if (number == null)
		{
			return null;
		}
		IEnumerable<decimal?> source = number.Where((decimal? x) => x.HasValue);
		if (source.Count() <= 0)
		{
			return null;
		}
		return source.Sum();
	}

	[FunctionDescription("数学", Comment = "求一组数据中数值的个数，文本和空值忽略不计", Example = "COUNT(1, 2, 3, 4) -> 4")]
	public decimal COUNT([ParameterDescription("参数")] params decimal?[]? value)
	{
		if (value == null)
		{
			return 0m;
		}
		return value.Count((decimal? x) => x.HasValue);
	}

	[FunctionDescription("数学", Comment = "求一组数据中数值的个数，包括任意类型的数据，空值忽略不计", Example = "COUNTA(1, 2, 3, 4) -> 4")]
	public decimal COUNTA([ParameterDescription("参数")] params object[] value)
	{
		if (value == null)
		{
			return 0m;
		}
		return value.Count((object x) => x != null);
	}

	[FunctionDescription("数学", Comment = "返回其参数的平均值，对文本或空值忽略不计", Example = "AVERAGE(1, 2, 3, 4) -> 2.5")]
	public decimal? AVERAGE([ParameterDescription("参数")] params decimal?[]? number)
	{
		if (number == null)
		{
			return null;
		}
		decimal? num = SUM(number);
		if (!num.HasValue)
		{
			return null;
		}
		return num / (decimal?)COUNT(number);
	}

	[FunctionDescription("数学", Comment = "返回参数列表中的最大值", Example = "MAX(1, 2, 3, 4) -> 4")]
	public decimal? MAX([ParameterDescription("参数")] params decimal?[]? number)
	{
		return number?.Max();
	}

	[FunctionDescription("数学", Comment = "返回参数列表中的最小值", Example = "MIN(1, 2, 3, 4) -> 1")]
	public decimal? MIN([ParameterDescription("参数")] params decimal?[]? number)
	{
		return number?.Min();
	}

	[FunctionDescription("数学", Comment = "返回给定数值集合的中值", Example = "MEDIAN(1, 2, 3, 4) -> 2.5")]
	public decimal? MEDIAN([ParameterDescription("参数")] params decimal?[]? number)
	{
		if (number == null)
		{
			return null;
		}
		decimal?[] array = (from x in number
			where x.HasValue
			orderby x
			select x).ToArray();
		if (array.Length == 0)
		{
			return null;
		}
		if (array.Length % 2 == 0)
		{
			return (array[array.Length / 2 - 1] + array[array.Length / 2]) / (decimal?)2;
		}
		return array[array.Length / 2];
	}

	[FunctionDescription("数学", Comment = "返回给定数值集合的极差", Example = "RANGE(1, 2, 3, 4) -> 3")]
	public decimal? RANGE([ParameterDescription("参数")] params decimal?[]? number)
	{
		if (number == null)
		{
			return null;
		}
		decimal?[] array = (from x in number
			where x.HasValue
			orderby x
			select x).ToArray();
		if (array.Length == 0)
		{
			return null;
		}
		return array[^1] - array[0];
	}

	private decimal Round(decimal value, decimal digits, MidpointRounding mode)
	{
		return Math.Round(value, (int)digits, mode);
	}

	[FunctionDescription("系统", Comment = "返回指定磁盘的已使用空间大小", Example = "DISKUSED(\"C:\", \"GB\") -> 120.5")]
	public decimal? DISKUSED([ParameterDescription("磁盘盘符，如\"C:\"或\"C:\\\"")] string? driveLetter, [ParameterDescription("可选，单位：B、KB、MB、GB、TB，默认为MB")] string? unit = "MB")
	{
		if (string.IsNullOrWhiteSpace(driveLetter) || string.IsNullOrWhiteSpace(unit))
		{
			return null;
		}
		try
		{
			DriveInfo driveInfo = new DriveInfo(driveLetter);
			if (!driveInfo.IsReady)
			{
				return null;
			}
			return ConvertBytesToUnit(driveInfo.TotalSize - driveInfo.AvailableFreeSpace, unit);
		}
		catch
		{
			return null;
		}
	}

	[FunctionDescription("系统", Comment = "返回指定磁盘的可用空间大小", Example = "DISKFREE(\"C:\", \"GB\") -> 200.3")]
	public decimal? DISKFREE([ParameterDescription("磁盘盘符，如\"C:\"或\"C:\\\"")] string? driveLetter, [ParameterDescription("可选，单位：B、KB、MB、GB、TB，默认为MB")] string? unit = "MB")
	{
		if (string.IsNullOrWhiteSpace(driveLetter) || string.IsNullOrWhiteSpace(unit))
		{
			return null;
		}
		try
		{
			DriveInfo driveInfo = new DriveInfo(driveLetter);
			if (!driveInfo.IsReady)
			{
				return null;
			}
			return ConvertBytesToUnit(driveInfo.AvailableFreeSpace, unit);
		}
		catch
		{
			return null;
		}
	}

	[FunctionDescription("系统", Comment = "返回指定磁盘的总容量大小", Example = "DISKTOTAL(\"C:\", \"GB\") -> 500.0")]
	public decimal? DISKTOTAL([ParameterDescription("磁盘盘符，如\"C:\"或\"C:\\\"")] string? driveLetter, [ParameterDescription("可选，单位：B、KB、MB、GB、TB，默认为MB")] string? unit = "MB")
	{
		if (string.IsNullOrWhiteSpace(driveLetter) || string.IsNullOrWhiteSpace(unit))
		{
			return null;
		}
		try
		{
			DriveInfo driveInfo = new DriveInfo(driveLetter);
			if (!driveInfo.IsReady)
			{
				return null;
			}
			return ConvertBytesToUnit(driveInfo.TotalSize, unit);
		}
		catch
		{
			return null;
		}
	}

	[FunctionDescription("系统", Comment = "返回指定磁盘的使用率百分比", Example = "DISKUSAGE(\"C:\") -> 60.5")]
	public decimal? DISKUSAGE([ParameterDescription("磁盘盘符，如\"C:\"或\"C:\\\"")] string? driveLetter)
	{
		if (string.IsNullOrWhiteSpace(driveLetter))
		{
			return null;
		}
		try
		{
			DriveInfo driveInfo = new DriveInfo(driveLetter);
			if (!driveInfo.IsReady)
			{
				return null;
			}
			return Math.Round((decimal)(driveInfo.TotalSize - driveInfo.AvailableFreeSpace) / (decimal)driveInfo.TotalSize * 100m, 2);
		}
		catch
		{
			return null;
		}
	}

	private static decimal? ConvertBytesToUnit(long bytes, string unit)
	{
		return unit.ToUpper() switch
		{
			"B" => (decimal?)bytes, 
			"KB" => Math.Round((decimal)bytes / 1024m, 2), 
			"MB" => Math.Round((decimal)bytes / 1048576m, 2), 
			"GB" => Math.Round((decimal)bytes / 1073741824m, 2), 
			"TB" => Math.Round((decimal)bytes / 1099511627776m, 2), 
			_ => null, 
		};
	}

	[FunctionDescription("文本", Comment = "检测给定值是否为文本，如果时文本按原样返回，如果不是文本则返回空文本", Example = "")]
	public string? T([ParameterDescription("给定值")] object? value)
	{
		if (value == null)
		{
			return null;
		}
		if (!(value is string))
		{
			return string.Empty;
		}
		return (string)value;
	}

	[FunctionDescription("文本", Comment = "按照指定格式将数字转换为文本", Example = "")]
	public string? TEXT([ParameterDescription("要转换为文本的值")] object? value, [ParameterDescription("自定义的数字格式")] string? format_text = null)
	{
		if (value == null)
		{
			return null;
		}
		if (!(value is bool flag))
		{
			if (!(value is decimal num))
			{
				if (!(value is DateTime dateTime))
				{
					if (value is string result)
					{
						return result;
					}
					return value.ToString();
				}
				return dateTime.ToString(format_text);
			}
			return num.ToString(format_text);
		}
		return flag.ToString();
	}

	[FunctionDescription("文本", Comment = "将字符串转换为数字", Example = "")]
	public decimal? NUMBERVALUE([ParameterDescription("要转换为数字的文本")] string? text, [ParameterDescription("可选，小数分割符")] string? decimal_separator = null, [ParameterDescription("可选，数值分割符")] string? group_separator = null)
	{
		if (text == null || text.Length == 0)
		{
			return null;
		}
		if (group_separator != null)
		{
			text = text.Replace(group_separator, string.Empty);
		}
		if (decimal_separator != null)
		{
			text = text.Replace(decimal_separator, CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);
		}
		if (!decimal.TryParse(text, NumberStyles.Any, CultureInfo.CurrentCulture, out var result))
		{
			return null;
		}
		return result;
	}

	[FunctionDescription("文本", Comment = "将数字代码转换为对应的 Unicode 字符", Example = "")]
	public string? CHAR([ParameterDescription("需要转换为 Unicode 字符的数字")] decimal? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		if (number < (decimal?)1 || number > (decimal?)255)
		{
			return null;
		}
		byte[] bytes = new byte[1] { decimal.ToByte(number.Value) };
		return Encoding.Default.GetString(bytes);
	}

	[FunctionDescription("文本", Comment = "返回文本字符串第一个字符在本机所用字符集中的数字代码", Example = "")]
	public decimal? CODE([ParameterDescription("字符串")] string? text)
	{
		if (text == null || text.Length == 0)
		{
			return null;
		}
		return Encoding.Default.GetBytes(text.Substring(0, 1))[0];
	}

	[FunctionDescription("文本", Comment = "返回一个字符串在另一个字符串中出现的起始位置", Example = "")]
	public decimal? FIND([ParameterDescription("查找字符串")] string? find_text, [ParameterDescription("被查找字符串")] string? within_text, [ParameterDescription("可选，起始位置，默认为1")] decimal? start_num = 1m)
	{
		if (find_text == null || within_text == null || !start_num.HasValue || start_num.Value < 1m)
		{
			return null;
		}
		int num = decimal.ToInt32(start_num.Value - 1m);
		num = ((num > within_text.Length - 1) ? (within_text.Length - 1) : num);
		return within_text.IndexOf(find_text, num) + 1;
	}

	[FunctionDescription("文本", Comment = "将一个字符串追加至另一字符串之后", Example = "")]
	public string? CONCATENATE([ParameterDescription("字符串参数")] params string?[]? text)
	{
		if (text == null || text.Length == 0)
		{
			return null;
		}
		return string.Concat(text.Where((string x) => !string.IsNullOrWhiteSpace(x)));
	}

	[FunctionDescription("文本", Comment = "返回从指定字符串开头提取的子串", Example = "")]
	public string? LEFT([ParameterDescription("要返回其左侧部分的字符串")] string? text, [ParameterDescription("要从“字符串”左侧返回的字符数")] decimal? num_chars = 1m)
	{
		if (text == null || !num_chars.HasValue || text.Length == 0 || num_chars.Value < 0m)
		{
			return null;
		}
		return text[..((num_chars.Value > (decimal)text.Length) ? text.Length : decimal.ToInt32(num_chars.Value))];
	}

	[FunctionDescription("文本", Comment = "返回从指定字符串尾部提取的子串", Example = "")]
	public string? RIGHT([ParameterDescription("要返回其右侧部分的字符串")] string? text, [ParameterDescription("要从“字符串”右侧返回的字符数")] decimal? num_chars = 1m)
	{
		if (text == null || !num_chars.HasValue || text.Length == 0 || num_chars.Value < 0m)
		{
			return null;
		}
		int num = ((num_chars.Value > (decimal)text.Length) ? text.Length : decimal.ToInt32(num_chars.Value));
		int startIndex = text.Length - num;
		return text.Substring(startIndex, num);
	}

	[FunctionDescription("文本", Comment = "返回指定字符串中的子串", Example = "")]
	public string? MID([ParameterDescription("要从中选取子串的字符串")] string? text, [ParameterDescription("要从“字符串”中开始提取的位置，“字符串”中第一个字符的索引为 1")] decimal? start_num, [ParameterDescription("需要提取的长度")] decimal? num_chars)
	{
		if (text == null || !start_num.HasValue || !num_chars.HasValue || text.Length == 0 || start_num.Value < 1m || num_chars.Value < 0m)
		{
			return null;
		}
		int num = decimal.ToInt32(start_num.Value - 1m);
		num = ((num > text.Length - 1) ? (text.Length - 1) : num);
		int length = ((num_chars.Value > (decimal)(text.Length - num)) ? (text.Length - num) : decimal.ToInt32(num_chars.Value));
		return text.Substring(num, length);
	}

	[FunctionDescription("文本", Comment = "将文本字符串的一部分替换为其他文本字符串", Example = "")]
	public string? REPLACE([ParameterDescription("其中一部分将被替换的文本")] string? old_text, [ParameterDescription("替换的开始位置（起始索引编号为 1）")] decimal? start_num, [ParameterDescription("文本中要替换的字符数")] decimal? num_chars, [ParameterDescription("要插入到原有文本中的文本")] string? new_text)
	{
		if (old_text == null || !start_num.HasValue || !num_chars.HasValue || new_text == null || old_text.Length == 0 || start_num.Value < 1m || num_chars.Value < 1m)
		{
			return null;
		}
		int num = decimal.ToInt32(start_num.Value - 1m);
		num = ((num > old_text.Length - 1) ? (old_text.Length - 1) : num);
		string text = old_text.Substring(0, num);
		int num2 = num + decimal.ToInt32(num_chars.Value);
		string text2 = string.Empty;
		if (old_text.Length > num2)
		{
			text2 = old_text.Substring(num2, old_text.Length - num2);
		}
		return text + new_text + text2;
	}

	[FunctionDescription("文本", Comment = "将字符串中的部分字符串以新字符串替换", Example = "")]
	public string? SUBSTITUTE([ParameterDescription("字符串")] string? text, [ParameterDescription("旧字符串")] string? old_text, [ParameterDescription("新字符串")] string? new_text, [ParameterDescription("可选，替换第几个匹配")] decimal? instance_num = null)
	{
		if (text == null || old_text == null || new_text == null)
		{
			return null;
		}
		if (!instance_num.HasValue || instance_num < (decimal?)1)
		{
			return text.Replace(old_text, new_text);
		}
		int num = 0;
		int num2 = 0;
		while (num2 != -1)
		{
			num2 = text.IndexOf(old_text, num2);
			if (num2 != -1)
			{
				num++;
				decimal value = num;
				decimal? num3 = instance_num;
				if ((decimal?)value == num3)
				{
					return text.Substring(0, num2) + new_text + text.Substring(num2 + old_text.Length);
				}
				num2 += old_text.Length;
			}
		}
		return text;
	}

	[FunctionDescription("文本", Comment = "返回指定的字符串的长度", Example = "")]
	public decimal? LEN([ParameterDescription("要返回其长度的字符串")] string? text)
	{
		if (text == null)
		{
			return null;
		}
		return text.Length;
	}

	[FunctionDescription("文本", Comment = "将指定字符串中的字母转换为大写", Example = "")]
	public string? UPPER([ParameterDescription("要转换为大写的字符串")] string? text)
	{
		return text?.ToUpper();
	}

	[FunctionDescription("文本", Comment = "将指定字符串中的字母转换为小写", Example = "")]
	public string? LOWER([ParameterDescription("要转换为小写的字符串")] string? text)
	{
		return text?.ToLower();
	}

	[FunctionDescription("文本", Comment = "移除文本中的前导、结尾和重复空格", Example = "")]
	public string? TRIM([ParameterDescription("要移除空格的文本或对包含要移除空格的文本的单元格引用<")] string? text)
	{
		return text?.Trim();
	}
}
