using System;
using System.Globalization;
using DynamicExpresso;

namespace CMS.Framework.Expression;

public static class ExpressionTemplateFunctions
{
	public static void RegisterDefaultFunctions(Interpreter interpreter)
	{
		interpreter.SetFunction("pad_left", new Func<object, int, string>(PadLeft));
		interpreter.SetFunction("pad_right", new Func<object, int, string>(PadRight));
		interpreter.SetFunction("to_hex", new Func<object, string>(ToHex));
		interpreter.SetFunction("to_oct", new Func<object, string>(ToOct));
		interpreter.SetFunction("to_bin", new Func<object, string>(ToBin));
		interpreter.SetFunction("from_hex", new Func<string, int>(FromHex));
		interpreter.SetFunction("from_oct", new Func<string, int>(FromOct));
		interpreter.SetFunction("from_bin", new Func<string, int>(FromBin));
		interpreter.SetFunction("round", new Func<double, int, double>(Round));
		interpreter.SetFunction("floor", new Func<double, double>(Floor));
		interpreter.SetFunction("ceiling", new Func<double, double>(Ceiling));
		interpreter.SetFunction("abs", new Func<double, double>(Abs));
		interpreter.SetFunction("to_upper", new Func<string, string>(ToUpper));
		interpreter.SetFunction("to_lower", new Func<string, string>(ToLower));
		interpreter.SetFunction("substring", new Func<string, int, int, string>(Substring));
		interpreter.SetFunction("concat", new Func<string, string, string>(Concat));
	}

	public static string PadLeft(object value, int length)
	{
		return value?.ToString()?.PadLeft(length, '0') ?? new string('0', length);
	}

	public static string PadRight(object value, int length)
	{
		return value?.ToString()?.PadRight(length, '0') ?? new string('0', length);
	}

	public static string ToHex(object value)
	{
		return Convert.ToInt32(value).ToString("X");
	}

	public static string ToOct(object value)
	{
		return Convert.ToString(Convert.ToInt32(value), 8);
	}

	public static string ToBin(object value)
	{
		return Convert.ToString(Convert.ToInt32(value), 2);
	}

	public static int FromHex(string hexValue)
	{
		return int.Parse(hexValue, NumberStyles.HexNumber);
	}

	public static int FromOct(string octValue)
	{
		return Convert.ToInt32(octValue, 8);
	}

	public static int FromBin(string binValue)
	{
		return Convert.ToInt32(binValue, 2);
	}

	public static double Round(double value, int decimals)
	{
		return Math.Round(value, decimals);
	}

	public static double Floor(double value)
	{
		return Math.Floor(value);
	}

	public static double Ceiling(double value)
	{
		return Math.Ceiling(value);
	}

	public static double Abs(double value)
	{
		return Math.Abs(value);
	}

	public static string ToUpper(string value)
	{
		return value?.ToUpper() ?? "";
	}

	public static string ToLower(string value)
	{
		return value?.ToLower() ?? "";
	}

	public static string Substring(string value, int startIndex, int length)
	{
		return value?.Substring(startIndex, length) ?? "";
	}

	public static string Concat(string value1, string value2)
	{
		return value1 + value2;
	}
}
