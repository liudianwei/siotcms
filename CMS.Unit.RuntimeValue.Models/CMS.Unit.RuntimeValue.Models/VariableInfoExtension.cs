using System;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;

namespace CMS.Unit.RuntimeValue.Models;

public static class VariableInfoExtension
{
	public static object? ToValue(this VariableInfo tag, string? value, bool truncate = false)
	{
		if (value == null || tag == null)
		{
			return value;
		}
		return VarValueConverter.ToValue(value, tag.DataType, truncate);
	}

	/// <summary>
	/// 转换值为显示对象
	/// </summary>
	/// <param name="tag"></param>
	/// <param name="value"></param>
	/// <returns></returns>
	public static object? ToDisplayObject(this VariableInfo tag, object? value)
	{
		if (value == null)
		{
			return null;
		}
		try
		{
			switch (tag.DataType)
			{
			case VariableDataType.Float:
				if (value is float f && (float.IsNaN(f) || float.IsInfinity(f)))
				{
					return null;
				}
				return value;
			case VariableDataType.Double:
				if (value is double d && (double.IsNaN(d) || double.IsInfinity(d)))
				{
					return null;
				}
				return value;
			case VariableDataType.Date:
				if (value is string s2)
				{
					value = DateTime.Parse(s2);
				}
				return ((DateTime)value).ToString("yyyy-MM-dd");
			case VariableDataType.Time:
				if (value is string s3)
				{
					value = DateTime.Parse(s3);
				}
				return ((DateTime)value).ToString("HH:mm:ss");
			case VariableDataType.DateTime:
			case VariableDataType.DateAndTime:
				if (value is string s)
				{
					value = DateTime.Parse(s);
				}
				return ((DateTime)value).ToString("yyyy-MM-dd HH:mm:ss");
			default:
				return value;
			}
		}
		catch (Exception)
		{
			return value;
		}
	}

	/// <summary>
	/// 转换值为显示字符串
	/// </summary>
	/// <param name="tag"></param>
	/// <param name="value"></param>
	/// <returns></returns>
	public static string? ToDisplayString(this VariableInfo tag, object? value)
	{
		if (value == null)
		{
			return null;
		}
		try
		{
			switch (tag.DataType)
			{
			case VariableDataType.Float:
				if (tag.Type == VariableType.IO)
				{
					IOVariableConfig config2 = tag.GetConfig<IOVariableConfig>();
					if (config2 != null && config2.Digit.HasValue)
					{
						if (value is string s3)
						{
							value = float.Parse(s3);
						}
						return ((float)value).ToString($"F{config2.Digit.Value}");
					}
				}
				return value?.ToString();
			case VariableDataType.Double:
				if (tag.Type == VariableType.IO)
				{
					IOVariableConfig config = tag.GetConfig<IOVariableConfig>();
					if (config != null && config.Digit.HasValue)
					{
						if (value is string s2)
						{
							value = double.Parse(s2);
						}
						return ((double)value).ToString($"F{config.Digit.Value}");
					}
				}
				return value?.ToString();
			case VariableDataType.Date:
				if (value is string s5)
				{
					value = DateTime.Parse(s5);
				}
				return ((DateTime)value).ToString("d");
			case VariableDataType.Time:
				if (value is string s)
				{
					value = DateTime.Parse(s);
				}
				return ((DateTime)value).ToString("T");
			case VariableDataType.DateTime:
			case VariableDataType.DateAndTime:
				if (value is string s4)
				{
					value = DateTime.Parse(s4);
				}
				return ((DateTime)value).ToString("G");
			default:
				return value?.ToString();
			}
		}
		catch (Exception)
		{
			return null;
		}
	}
}
