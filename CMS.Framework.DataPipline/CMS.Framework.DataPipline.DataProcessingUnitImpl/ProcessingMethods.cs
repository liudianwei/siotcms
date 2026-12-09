using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using CMS.Framework.DataPipline.Models;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class ProcessingMethods
{
	private static T ChangeType<T>(object input)
	{
		if (typeof(T) == typeof(string) && input is DateTime dateTime)
		{
			input = dateTime.ToString("yyyy-MM-dd HH:mm:ss");
		}
		return (T)Convert.ChangeType(input, typeof(T));
	}

	private ValueType[] GetTypeValue<ValueType>(object[] values)
	{
		return (from x in values
			where x != null && x is ValueType
			select (ValueType)x).ToArray();
	}

	public static ProcessintMethodInfo[] GetInfos()
	{
		return (from x in typeof(ProcessingMethods).GetMethods(BindingFlags.Instance | BindingFlags.Public)
			select new ProcessintMethodInfo
			{
				Name = x.Name,
				Descript = (x.GetCustomAttribute<DescriptionAttribute>()?.Description ?? string.Empty),
				Paramters = (from q in x.GetParameters()
					select new ProcessintParamterInfo
					{
						Name = (q.Name ?? string.Empty),
						Descript = (q.GetCustomAttribute<DescriptionAttribute>()?.Description ?? string.Empty)
					}).ToList()
			}).ToArray();
	}

	public DateTime DATE(object year, object month, object day)
	{
		return new DateTime(ChangeType<int>(year), ChangeType<int>(month), ChangeType<int>(day));
	}

	public int DATEDIF(object a, object b, object unit)
	{
		DateTime dateTime = ToDateTime(a);
		DateTime dateTime2 = ToDateTime(b).AddSeconds(0.5);
		return unit?.ToString() switch
		{
			"Y" => dateTime2.Year - dateTime.Year, 
			"M" => dateTime2.Month - dateTime.Month, 
			"D" => (int)Math.Floor((dateTime2 - dateTime).TotalDays), 
			"h" => (int)Math.Floor((dateTime2 - dateTime).TotalHours), 
			"m" => (int)Math.Floor((dateTime2 - dateTime).TotalMinutes), 
			"s" => (int)Math.Floor((dateTime2 - dateTime).TotalSeconds), 
			_ => throw new NotSupportedException(unit?.ToString()), 
		};
	}

	public int DAY(object a)
	{
		return ToDateTime(a).Day;
	}

	public int DAYS(object a, object b)
	{
		DateTime dateTime = ToDateTime(a);
		DateTime dateTime2 = ToDateTime(b);
		return (int)Math.Ceiling((dateTime - dateTime2).TotalDays);
	}

	public int YEAR(object a)
	{
		return ToDateTime(a).Year;
	}

	public int HOUR(object a)
	{
		return ToDateTime(a).Hour;
	}

	public int MINUTE(object a)
	{
		return ToDateTime(a).Minute;
	}

	public int MONTH(object a)
	{
		return ToDateTime(a).Month;
	}

	public int SECOND(object a)
	{
		return ToDateTime(a).Second;
	}

	public int NETWORKDAYS(object a, object b, IEnumerable jiejiari)
	{
		DateTime firstDay = ToDateTime(a);
		DateTime lastDay = ToDateTime(b);
		List<DateTime> list = new List<DateTime>();
		if (jiejiari != null)
		{
			foreach (object item in jiejiari)
			{
				list.Add(ToDateTime(item));
			}
		}
		return BusinessDaysUntil(firstDay, lastDay, list);
	}

	public DateTime NOW()
	{
		return DateTime.Now;
	}

	public DateTime TODAY()
	{
		DateTime now = DateTime.Now;
		return new DateTime(now.Year, now.Month, now.Day);
	}

	public int WEEKDAY(object a, object returnType)
	{
		int num = ChangeType<int>(returnType);
		int dayOfWeek = (int)ToDateTime(a).DayOfWeek;
		switch (num)
		{
		case 1:
			return dayOfWeek + 1;
		case 2:
		{
			int num4 = dayOfWeek;
			if (num4 == 0)
			{
				num4 = 7;
			}
			return num4;
		}
		case 3:
		{
			int num5 = dayOfWeek - 1;
			if (num5 == -1)
			{
				num5 = 6;
			}
			return num5;
		}
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
		case 16:
		case 17:
		{
			int num2 = num - 11;
			int num3 = dayOfWeek - num2;
			if (num3 <= 0)
			{
				num3 = 7 + num3;
			}
			return num3;
		}
		default:
			throw new NotSupportedException(num.ToString());
		}
	}

	public int WEEKNUM(object a, object offset)
	{
		int num = ChangeType<int>(offset);
		DateTime time = ToDateTime(a);
		return CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(time, CalendarWeekRule.FirstDay, (DayOfWeek)(num - 1));
	}

	public int WORKDAY(object a, object b, IEnumerable jiejiari)
	{
		DateTime dateTime = ToDateTime(a).AddDays(ChangeType<int>(b));
		return NETWORKDAYS(a, dateTime, jiejiari);
	}

	private static DateTime ToDateTime(object input)
	{
		if (input is DateTime)
		{
			return (DateTime)input;
		}
		if (input is string s)
		{
			return DateTime.Parse(s);
		}
		throw new InvalidCastException($"Can't cast {input} to {typeof(DateTime)}");
	}

	private static int BusinessDaysUntil(DateTime firstDay, DateTime lastDay, IEnumerable<DateTime> bankHolidays)
	{
		firstDay = firstDay.Date;
		lastDay = lastDay.Date;
		if (firstDay > lastDay)
		{
			throw new ArgumentException("Incorrect last day " + lastDay);
		}
		int num = (lastDay - firstDay).Days + 1;
		int num2 = num / 7;
		if (num > num2 * 7)
		{
			int dayOfWeek = (int)firstDay.DayOfWeek;
			int num3 = (int)lastDay.DayOfWeek;
			if (num3 < dayOfWeek)
			{
				num3 += 7;
			}
			if (dayOfWeek <= 6)
			{
				if (num3 >= 7)
				{
					num -= 2;
				}
				else if (num3 >= 6)
				{
					num--;
				}
			}
			else if (dayOfWeek <= 7 && num3 >= 7)
			{
				num--;
			}
		}
		num -= num2 + num2;
		foreach (DateTime bankHoliday in bankHolidays)
		{
			DateTime date = bankHoliday.Date;
			if (firstDay <= date && date <= lastDay)
			{
				num--;
			}
		}
		return num;
	}

	public object IF(bool value, object trueValue, object falseValue)
	{
		if (!value)
		{
			return falseValue;
		}
		return trueValue;
	}

	public bool TRUE()
	{
		return true;
	}

	public bool FALSE()
	{
		return false;
	}

	public bool AND(params bool[] values)
	{
		return values.All((bool x) => x);
	}

	public bool OR(params bool[] values)
	{
		return values.Any((bool x) => x);
	}

	public bool NOT(bool value)
	{
		return !value;
	}

	public decimal ABS(decimal value)
	{
		return Math.Abs(value);
	}

	public decimal RAND()
	{
		return (decimal)new Random().Next(0, 1000000000) / 1000000000m;
	}

	public decimal RANDBETWEEN(decimal min, decimal max)
	{
		long minValue = decimal.ToInt64(min);
		long maxValue = decimal.ToInt64(max);
		return new Random().NextInt64(minValue, maxValue);
	}

	public decimal ROUND(decimal value, decimal digits)
	{
		return Round(value, digits, MidpointRounding.AwayFromZero);
	}

	public decimal ROUNDUP(decimal value, decimal digits)
	{
		return Round(value, digits, MidpointRounding.ToPositiveInfinity);
	}

	public decimal ROUNDDOWN(decimal value, decimal digits)
	{
		return Round(value, digits, MidpointRounding.ToNegativeInfinity);
	}

	public decimal SUM(params object[] values)
	{
		decimal[] typeValue = GetTypeValue<decimal>(values);
		decimal result = 0m;
		decimal[] array = typeValue;
		foreach (decimal num in array)
		{
			result += num;
		}
		return result;
	}

	public decimal COUNT(params object[] values)
	{
		return GetTypeValue<decimal>(values).Length;
	}

	public decimal COUNTA(params object[] values)
	{
		return values.Where((object x) => x != null).ToArray().Length;
	}

	public decimal AVERAGE(params object[] values)
	{
		return SUM(values) / COUNT(values);
	}

	public decimal MAX(params object[] values)
	{
		return (from x in GetTypeValue<decimal>(values)
			orderby x descending
			select x).FirstOrDefault();
	}

	public decimal MIN(params object[] values)
	{
		return (from x in GetTypeValue<decimal>(values)
			orderby x
			select x).FirstOrDefault();
	}

	public decimal MEDIAN(params object[] values)
	{
		decimal[] array = (from x in GetTypeValue<decimal>(values)
			orderby x
			select x).ToArray();
		if (array.Length % 2 == 0)
		{
			return (array[array.Length / 2 - 1] + array[array.Length / 2]) / 2m;
		}
		return array[array.Length / 2];
	}

	private decimal Round(decimal value, decimal digits, MidpointRounding mode)
	{
		int num = (int)digits;
		if (num >= 0)
		{
			return Math.Round(value, num, mode);
		}
		int num2 = (int)Math.Pow(10.0, -num);
		return Math.Round(value / (decimal)num2, 0, mode) * (decimal)num2;
	}

	public string CHAR(object input)
	{
		int num = ChangeType<int>(input);
		if (num < 1 || num > 255)
		{
			throw new ArgumentException("输入值必须介于 1 到 255 之间的数字");
		}
		byte[] bytes = new byte[1] { Convert.ToByte(num) };
		return Encoding.Default.GetString(bytes);
	}

	public string CONCATENATE(params object[] inputs)
	{
		return string.Concat(inputs.Select(ChangeType<string>));
	}

	public string LEFT(object input, decimal length)
	{
		return ChangeType<string>(input)[..ChangeType<int>(length)];
	}

	public decimal LEN(object input)
	{
		return ChangeType<string>(input).Length;
	}

	public string LOWER(object input)
	{
		return ChangeType<string>(input).ToLower();
	}

	public string MID(object input, decimal startIndex, decimal length)
	{
		string text = ChangeType<string>(input);
		int startIndex2 = ChangeType<int>(startIndex) - 1;
		int length2 = ChangeType<int>(length);
		return text.Substring(startIndex2, length2);
	}

	public string REPLACE(object input, decimal startIndex, decimal length, object newText)
	{
		string text = ChangeType<string>(input);
		int num = ChangeType<int>(startIndex) - 1;
		int num2 = ChangeType<int>(length);
		string text2 = ChangeType<string>(newText);
		string text3 = text.Substring(0, num);
		int num3 = num + num2;
		string text4 = string.Empty;
		if (text.Length > num3)
		{
			text4 = text.Substring(num3, text.Length - num3);
		}
		return text3 + text2 + text4;
	}

	public string RIGHT(object input, decimal length)
	{
		string text = ChangeType<string>(input);
		int num = ChangeType<int>(length);
		return text.Substring(text.Length - num, num);
	}

	public string TEXT(object input, string format)
	{
		if (!(input is DateTime dateTime))
		{
			if (!(input is decimal num))
			{
				if (!(input is string s))
				{
					return input?.ToString() ?? string.Empty;
				}
				return DateTime.Parse(s).ToString(format);
			}
			return num.ToString(format);
		}
		return dateTime.ToString(format);
	}

	public DateTime TODATE(object input)
	{
		return DateTime.Parse(ChangeType<string>(input));
	}

	public string TRIM(object input)
	{
		return ChangeType<string>(input).Trim();
	}

	public string UPPER(object input)
	{
		return ChangeType<string>(input).ToUpper();
	}
}
