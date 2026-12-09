using System;
using System.Collections.Generic;
using System.ComponentModel;
using Ao.Stock;
using CMS.Framework.Variable;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.Trend.Models;

namespace CMS.Unit.Trend;

public static class ServiceUtils
{
	public static bool IsBool(VariableInfo tag)
	{
		if (!VariableDataType.Bool.HasFlag(tag.DataType))
		{
			return VariableDataType.IntegerTypes.HasFlag(tag.DataType);
		}
		return true;
	}

	public static EBusinessLabelType? GetType(VariableInfo tag)
	{
		if (VariableDataType.DecimalTypes.HasFlag(tag.DataType))
		{
			return EBusinessLabelType.Value;
		}
		if (VariableDataType.DateTimeTypes.HasFlag(tag.DataType))
		{
			return EBusinessLabelType.Time;
		}
		if (VariableDataType.StringTypes.HasFlag(tag.DataType))
		{
			return EBusinessLabelType.Text;
		}
		return null;
	}

	public static bool IsValid(this Enum? val)
	{
		if (val != null)
		{
			return Enum.IsDefined(val.GetType(), val.ToString());
		}
		return false;
	}

	public static List<Tuple<T, string>> GetDescription<T>(params T[] vals) where T : Enum
	{
		List<Tuple<T, string>> list = new List<Tuple<T, string>>();
		foreach (T val in vals)
		{
			list.Add(new Tuple<T, string>(val, ((Enum)val).GetDescription()));
		}
		return list;
	}

	public static string GetDescription(this Enum val)
	{
		Attribute customAttribute = Attribute.GetCustomAttribute(val.GetType().GetField(val.ToString()), typeof(DescriptionAttribute));
		if (customAttribute == null)
		{
			return val.ToString();
		}
		return ((DescriptionAttribute)customAttribute).Description;
	}

	public static List<Tuple<T, string>> GetList<T>() where T : Enum
	{
		List<Tuple<T, string>> list = new List<Tuple<T, string>>();
		foreach (T value in Enum.GetValues(typeof(T)))
		{
			list.Add(new Tuple<T, string>(value, ((Enum)value).GetDescription()));
		}
		return list;
	}

	public static string GetTableName(int curveGroupId)
	{
		return $"Trend_BusinessLabel_Data{curveGroupId}";
	}

	public static FieldType Convert(EBusinessLabelType? type)
	{
		return type switch
		{
			EBusinessLabelType.Text => FieldType.文本, 
			EBusinessLabelType.Time => FieldType.日期, 
			EBusinessLabelType.Value => FieldType.数值, 
			_ => FieldType.Unknow, 
		};
	}

	public static string? Convert(EBusinessLabelType? type, object? obj)
	{
		string text = obj?.ToString();
		if (obj != null)
		{
			switch (type)
			{
			case EBusinessLabelType.Value:
			{
				decimal result2;
				if (obj is decimal)
				{
					result2 = (decimal)obj;
				}
				else if (!decimal.TryParse(text, out result2))
				{
					break;
				}
				if (Math.Round(result2) == result2)
				{
					text = ((long)result2).ToString();
				}
				break;
			}
			case EBusinessLabelType.Time:
			{
				DateTime result;
				if (obj is DateTime)
				{
					result = (DateTime)obj;
				}
				else if (!DateTime.TryParse(text, out result))
				{
					break;
				}
				text = DateTimeToStringHelper.ToFullString(result);
				break;
			}
			}
		}
		return text;
	}
}
