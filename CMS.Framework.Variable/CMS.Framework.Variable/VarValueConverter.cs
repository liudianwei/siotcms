using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace CMS.Framework.Variable;

public static class VarValueConverter
{
	private static VarValueCheckResult DateTimeCheck(string value)
	{
		if (DateTime.TryParse(value, out var result))
		{
			return new VarValueCheckResult(succeed: true, result, null, null);
		}
		return new VarValueCheckResult(succeed: false, default(DateTime), null, null);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool CheckRange(double value, double zoom, ref double max, ref double min)
	{
		min *= zoom;
		max *= zoom;
		max = Math.Max(min, max);
		min = Math.Min(min, max);
		if (value <= max)
		{
			return value >= min;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool CheckRange(decimal value, decimal zoom, ref decimal max, ref decimal min)
	{
		min *= zoom;
		max *= zoom;
		max = Math.Max(min, max);
		min = Math.Min(min, max);
		if (value <= max)
		{
			return value >= min;
		}
		return false;
	}

	public static bool CheckConvert(string value, VariableDataType type)
	{
		switch (type)
		{
		case VariableDataType.Bool:
			value = TrimDecimal(value);
			if (!(value == "0") && !(value == "1") && !"true".Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				return "false".Equals(value, StringComparison.OrdinalIgnoreCase);
			}
			return true;
		case VariableDataType.SByte:
		{
			sbyte result10;
			return sbyte.TryParse(TrimDecimal(value), out result10);
		}
		case VariableDataType.Byte:
		{
			byte result9;
			return byte.TryParse(TrimDecimal(value), out result9);
		}
		case VariableDataType.Int16:
		{
			short result8;
			return short.TryParse(TrimDecimal(value), out result8);
		}
		case VariableDataType.UInt16:
		case VariableDataType.BCD16:
		{
			ushort result7;
			return ushort.TryParse(TrimDecimal(value), out result7);
		}
		case VariableDataType.Int32:
		{
			int result6;
			return int.TryParse(TrimDecimal(value), out result6);
		}
		case VariableDataType.UInt32:
		case VariableDataType.Timer:
		case VariableDataType.BCD32:
		case VariableDataType.S5Timer:
		{
			uint result5;
			return uint.TryParse(TrimDecimal(value), out result5);
		}
		case VariableDataType.Int64:
		{
			long result4;
			return long.TryParse(TrimDecimal(value), out result4);
		}
		case VariableDataType.UInt64:
		{
			ulong result3;
			return ulong.TryParse(TrimDecimal(value), out result3);
		}
		case VariableDataType.Float:
		{
			float result2;
			return float.TryParse(value, out result2);
		}
		case VariableDataType.Double:
		{
			double result;
			return double.TryParse(value, out result);
		}
		case VariableDataType.Date:
			return DateTimeCheck(value).Succeed;
		case VariableDataType.Time:
			return DateTimeCheck(value).Succeed;
		case VariableDataType.DateTime:
		case VariableDataType.DateAndTime:
			return DateTimeCheck(value).Succeed;
		default:
			return true;
		}
	}

	internal static string TrimDecimal(string valStr)
	{
		if (decimal.TryParse(valStr, out var result))
		{
			return decimal.Truncate(result).ToString();
		}
		return valStr;
	}

	public static VarValueCheckResult Check(string value, VariableDataType type, double? zoom)
	{
		double num = ((!zoom.HasValue) ? 1.0 : zoom.Value);
		switch (type)
		{
		case VariableDataType.Bool:
		{
			value = TrimDecimal(value);
			bool succeed = value == "0" || value == "1";
			bool result10;
			if (!(value == "0"))
			{
				if (value == "1")
				{
					result10 = true;
				}
				else
				{
					succeed = bool.TryParse(value, out result10);
				}
			}
			else
			{
				result10 = false;
			}
			return new VarValueCheckResult(succeed, result10, "true", "false");
		}
		case VariableDataType.SByte:
		{
			decimal max3 = 127m;
			decimal min3 = -128m;
			decimal result3;
			return new VarValueCheckResult(decimal.TryParse(value, out result3) && CheckRange(result3, (decimal)num, ref max3, ref min3), result3, max3, min3);
		}
		case VariableDataType.Byte:
		{
			decimal max10 = 255m;
			decimal min10 = 0m;
			decimal result11;
			return new VarValueCheckResult(decimal.TryParse(value, out result11) && CheckRange(result11, (decimal)num, ref max10, ref min10), result11, max10, min10);
		}
		case VariableDataType.Int16:
		{
			decimal max8 = 32767m;
			decimal min8 = -32768m;
			decimal result8;
			return new VarValueCheckResult(decimal.TryParse(value, out result8) && CheckRange(result8, (decimal)num, ref max8, ref min8), result8, max8, min8);
		}
		case VariableDataType.UInt16:
		case VariableDataType.BCD16:
		{
			decimal max4 = 65535m;
			decimal min4 = 0m;
			decimal result4;
			return new VarValueCheckResult(decimal.TryParse(value, out result4) && CheckRange(result4, (decimal)num, ref max4, ref min4), result4, max4, min4);
		}
		case VariableDataType.Int32:
		{
			decimal max6 = 2147483647m;
			decimal min6 = -2147483648m;
			decimal result6;
			return new VarValueCheckResult(decimal.TryParse(value, out result6) && CheckRange(result6, (decimal)num, ref max6, ref min6), result6, max6, min6);
		}
		case VariableDataType.UInt32:
		case VariableDataType.Timer:
		case VariableDataType.BCD32:
		case VariableDataType.S5Timer:
		{
			decimal max7 = 4294967295m;
			decimal min7 = 0m;
			decimal result7;
			return new VarValueCheckResult(decimal.TryParse(value, out result7) && CheckRange(result7, (decimal)num, ref max7, ref min7), result7, max7, min7);
		}
		case VariableDataType.Int64:
		{
			decimal max2 = 9223372036854775807m;
			decimal min2 = -9223372036854775808m;
			decimal result2;
			return new VarValueCheckResult(decimal.TryParse(value, out result2) && CheckRange(result2, (decimal)num, ref max2, ref min2), result2, max2, min2);
		}
		case VariableDataType.UInt64:
		{
			decimal max9 = 18446744073709551615m;
			decimal min9 = 0m;
			decimal result9;
			return new VarValueCheckResult(decimal.TryParse(value, out result9) && CheckRange(result9, (decimal)num, ref max9, ref min9), result9, max9, min9);
		}
		case VariableDataType.Float:
		{
			double max5 = 3.4028234663852886E+38;
			double min5 = -3.4028234663852886E+38;
			double result5;
			return new VarValueCheckResult(double.TryParse(value, out result5) && CheckRange(result5, num, ref max5, ref min5), result5, max5, min5);
		}
		case VariableDataType.Double:
		{
			double max = double.MaxValue;
			double min = double.MinValue;
			double result;
			return new VarValueCheckResult(double.TryParse(value, out result) && CheckRange(result, num, ref max, ref min), result, max, min);
		}
		case VariableDataType.Date:
			return DateTimeCheck(value);
		case VariableDataType.Time:
			return DateTimeCheck(value);
		case VariableDataType.DateTime:
		case VariableDataType.DateAndTime:
			return DateTimeCheck(value);
		default:
			return new VarValueCheckResult(succeed: true, value, null, null);
		}
	}

	public static object? FitValueToDataType(object? value, VariableDataType dataType)
	{
		if (value == null)
		{
			return null;
		}
		if (VariableDataType.Bool.HasFlag(dataType))
		{
			return ConvertTo<bool>(value);
		}
		if (VariableDataType.IntegerTypes.HasFlag(dataType))
		{
			return ConvertTo<decimal>(value);
		}
		if (VariableDataType.Float.HasFlag(dataType))
		{
			return ConvertTo<float>(value);
		}
		if (VariableDataType.Double.HasFlag(dataType))
		{
			return ConvertTo<double>(value);
		}
		if (VariableDataType.DateTimeTypes.HasFlag(dataType))
		{
			return ConvertTo<DateTime>(value);
		}
		if (VariableDataType.StringTypes.HasFlag(dataType))
		{
			return ConvertTo<string>(value);
		}
		throw new NotSupportedException("dataType");
	}

	private static object? ConvertTo<T>(object value) where T : IConvertible
	{
		try
		{
			if (value is T)
			{
				return value;
			}
			if (value is IConvertible)
			{
				return Convert.ChangeType(value, typeof(T));
			}
			return default(T);
		}
		catch
		{
			return default(T);
		}
	}

	public static object? ToValueCLR(object? value, VariableDataType type, bool numberTypeAutoConvertNumber = false, bool enableNotZeroIsTrue = true)
	{
		if (value == null)
		{
			return value;
		}
		string text = value.ToString();
		if (((text != null) & numberTypeAutoConvertNumber) && VariableDataType.IntegerTypes.HasFlag(type) && decimal.TryParse(text, out var _))
		{
			text = TrimDecimal(text);
		}
		switch (type)
		{
		case VariableDataType.Bool:
			if (value is bool flag)
			{
				return flag;
			}
			text = TrimDecimal(text);
			if (text == "0" || "false".Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			if (enableNotZeroIsTrue)
			{
				if (text != "0" || "true".Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			else if (text == "1" || "true".Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			throw new FormatException();
		case VariableDataType.SByte:
			text = TrimDecimal(text);
			if (value is sbyte b2)
			{
				return b2;
			}
			return sbyte.Parse(text);
		case VariableDataType.Byte:
			text = TrimDecimal(text);
			if (value is byte b)
			{
				return b;
			}
			return byte.Parse(text);
		case VariableDataType.Int16:
			text = TrimDecimal(text);
			if (value is short num8)
			{
				return num8;
			}
			return short.Parse(text);
		case VariableDataType.UInt16:
		case VariableDataType.BCD16:
			text = TrimDecimal(text);
			if (value is ushort num9)
			{
				return num9;
			}
			return ushort.Parse(text);
		case VariableDataType.Int32:
			text = TrimDecimal(text);
			if (value is int num3)
			{
				return num3;
			}
			return int.Parse(text);
		case VariableDataType.UInt32:
		case VariableDataType.Timer:
		case VariableDataType.BCD32:
		case VariableDataType.S5Timer:
			text = TrimDecimal(text);
			if (value is uint num7)
			{
				return num7;
			}
			return uint.Parse(text);
		case VariableDataType.Int64:
			text = TrimDecimal(text);
			if (value is long num4)
			{
				return num4;
			}
			return long.Parse(text);
		case VariableDataType.UInt64:
			text = TrimDecimal(text);
			if (value is ulong num10)
			{
				return num10;
			}
			return ulong.Parse(text);
		case VariableDataType.Float:
		{
			if (value is float num)
			{
				return num;
			}
			float num2 = float.Parse(text);
			if (float.IsNaN(num2) || float.IsInfinity(num2) || float.IsNegativeInfinity(num2) || float.IsPositiveInfinity(num2))
			{
				throw new FormatException("Nan or inf is not invalid");
			}
			return num2;
		}
		case VariableDataType.Double:
		{
			if (value is double num5)
			{
				return num5;
			}
			double num6 = double.Parse(text);
			if (double.IsNaN(num6) || double.IsInfinity(num6) || double.IsNegativeInfinity(num6) || double.IsPositiveInfinity(num6))
			{
				throw new FormatException("Nan or inf is not invalid");
			}
			return num6;
		}
		case VariableDataType.Date:
			if (value is DateTime dateTime2)
			{
				return new DateTime(dateTime2.Year, dateTime2.Month, dateTime2.Day);
			}
			return DateTime.Parse(text);
		case VariableDataType.Time:
		case VariableDataType.DateTime:
		case VariableDataType.DateAndTime:
			if (value is DateTime dateTime)
			{
				return dateTime;
			}
			return DateTime.Parse(text);
		case VariableDataType.String:
		case VariableDataType.WString:
		case VariableDataType.Text8:
		case VariableDataType.Text16:
			return text;
		default:
			return value;
		}
	}

	public static object? ToValue(string? value, VariableDataType type, bool truncate = false)
	{
		if (string.IsNullOrEmpty(value))
		{
			switch (type)
			{
			case VariableDataType.String:
			case VariableDataType.WString:
			case VariableDataType.Text8:
			case VariableDataType.Text16:
				return value;
			default:
				return null;
			}
		}
		switch (type)
		{
		case VariableDataType.Bool:
		{
			if (decimal.TryParse(value, out var result))
			{
				result = decimal.Truncate(result);
				if (result == 0m)
				{
					return false;
				}
				if (result == 1m)
				{
					return true;
				}
				return null;
			}
			if (value == "1")
			{
				return true;
			}
			if (value == "0")
			{
				return false;
			}
			return bool.Parse(value);
		}
		case VariableDataType.SByte:
		case VariableDataType.Byte:
		case VariableDataType.Int16:
		case VariableDataType.UInt16:
		case VariableDataType.Int32:
		case VariableDataType.UInt32:
		case VariableDataType.Int64:
		case VariableDataType.UInt64:
		case VariableDataType.Timer:
		case VariableDataType.BCD16:
		case VariableDataType.BCD32:
		case VariableDataType.S5Timer:
		{
			decimal num3 = decimal.Parse(value, NumberStyles.Float);
			if (truncate)
			{
				num3 = decimal.Truncate(num3);
			}
			return num3;
		}
		case VariableDataType.Float:
		{
			float num2 = float.Parse(value, NumberStyles.Float);
			if (float.IsNegativeInfinity(num2))
			{
				return float.MinValue;
			}
			if (float.IsInfinity(num2))
			{
				return float.MaxValue;
			}
			return num2;
		}
		case VariableDataType.Double:
		{
			double num = double.Parse(value, NumberStyles.Float);
			if (double.IsNegativeInfinity(num))
			{
				return double.MinValue;
			}
			if (double.IsInfinity(num))
			{
				return double.MaxValue;
			}
			return num;
		}
		case VariableDataType.Date:
			try
			{
				return DateTime.ParseExact(value, "yyyyMMdd", null);
			}
			catch (Exception)
			{
				return DateTime.Parse(value);
			}
		case VariableDataType.Time:
			try
			{
				return DateTime.ParseExact(value, "HHmmss", null);
			}
			catch (Exception)
			{
				return DateTime.Parse(value);
			}
		case VariableDataType.DateTime:
		case VariableDataType.DateAndTime:
			try
			{
				return DateTime.ParseExact(value, "yyyyMMddTHHmmssZ", null);
			}
			catch (Exception)
			{
				return DateTime.Parse(value);
			}
		default:
			return value;
		}
	}

	public static string? ToSiotValue(string? value, object? valueObject, VariableDataType dataType)
	{
		string text = valueObject?.ToString();
		if (text == null)
		{
			return string.Empty;
		}
		string result = value;
		switch (dataType)
		{
		case VariableDataType.Bool:
			if (valueObject is string text2)
			{
				if (text2 != "0" && text2 != "1" && !"false".Equals(text2, StringComparison.OrdinalIgnoreCase) && !"true".Equals(text2, StringComparison.OrdinalIgnoreCase))
				{
					throw new FormatException();
				}
				result = ((text2 == "0" || text2.Equals("false", StringComparison.OrdinalIgnoreCase)) ? "0" : "1");
			}
			else
			{
				result = (((bool)valueObject) ? "1" : "0");
			}
			break;
		case VariableDataType.SByte:
			return ((sbyte)decimal.Parse(text)).ToString();
		case VariableDataType.Byte:
			return ((byte)decimal.Parse(text)).ToString();
		case VariableDataType.Int16:
			return ((short)decimal.Parse(text)).ToString();
		case VariableDataType.UInt16:
		case VariableDataType.BCD16:
			return ((ushort)decimal.Parse(text)).ToString();
		case VariableDataType.Int32:
			return ((int)decimal.Parse(text)).ToString();
		case VariableDataType.UInt32:
		case VariableDataType.Timer:
		case VariableDataType.BCD32:
		case VariableDataType.S5Timer:
			return ((uint)decimal.Parse(text)).ToString();
		case VariableDataType.Int64:
			return ((long)decimal.Parse(text)).ToString();
		case VariableDataType.UInt64:
			return ((ulong)decimal.Parse(text)).ToString();
		case VariableDataType.Float:
			return float.Parse(text).ToString();
		case VariableDataType.Double:
			return double.Parse(text).ToString();
		case VariableDataType.Date:
			if (valueObject is string s3)
			{
				valueObject = DateTime.Parse(s3);
			}
			result = ((DateTime)valueObject).ToString("yyyyMMdd");
			break;
		case VariableDataType.Time:
			if (valueObject is string s2)
			{
				valueObject = DateTime.Parse(s2);
			}
			result = ((DateTime)valueObject).ToString("HHmmss");
			break;
		case VariableDataType.DateTime:
		case VariableDataType.DateAndTime:
			if (valueObject is string s)
			{
				valueObject = DateTime.Parse(s);
			}
			result = ((DateTime)valueObject).ToUniversalTime().ToString("yyyyMMddTHHmmssZ");
			break;
		}
		return result;
	}
}
