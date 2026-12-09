using System;

namespace CMS.Framework.DataPipline;

public static class ObjectConverter
{
	public static decimal? ToDecimal(object? value, decimal? defaultValue = null)
	{
		if (value == null)
		{
			return defaultValue;
		}
		if (value is decimal)
		{
			return (decimal)value;
		}
		if (decimal.TryParse(value.ToString(), out var result))
		{
			return result;
		}
		return defaultValue;
	}

	public static int? ToInt(object? value, int? defaultValue = null)
	{
		if (value == null)
		{
			return defaultValue;
		}
		if (value is int)
		{
			return (int)value;
		}
		if (int.TryParse(value.ToString(), out var result))
		{
			return result;
		}
		return defaultValue;
	}

	public static DateTime? ToDateTime(object? value, DateTime? defaultValue = null)
	{
		if (value == null)
		{
			return defaultValue;
		}
		if (value is DateTime)
		{
			return (DateTime)value;
		}
		if (DateTime.TryParse(value.ToString(), out var result))
		{
			return result;
		}
		return defaultValue;
	}

	public static string? ToString(object? value, string? defaultValue = null)
	{
		if (value == null)
		{
			return defaultValue;
		}
		if (value is string result)
		{
			return result;
		}
		return value.ToString();
	}

	public static bool ToBool(object? value, bool defaultValue = false)
	{
		if (value == null)
		{
			return defaultValue;
		}
		if (value is bool)
		{
			return (bool)value;
		}
		if (bool.TryParse(value.ToString(), out var result))
		{
			return result;
		}
		return defaultValue;
	}
}
