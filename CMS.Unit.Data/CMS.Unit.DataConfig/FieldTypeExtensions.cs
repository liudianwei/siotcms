using System;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.DataConfig;

public static class FieldTypeExtensions
{
	public static Type? ToType(this FieldType type, bool nullable)
	{
		switch (type)
		{
		case FieldType.数值:
			if (!nullable)
			{
				return typeof(decimal);
			}
			return typeof(decimal?);
		case FieldType.文本:
			return typeof(string);
		case FieldType.日期:
			if (!nullable)
			{
				return typeof(DateTime);
			}
			return typeof(DateTime?);
		default:
			return null;
		}
	}
}
