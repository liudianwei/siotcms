using System;

namespace CMS.Framework.DataPipline.Const;

public static class FieldDataTypeExtension
{
	public static Type ToType(this FieldDataType type, bool nullable = true)
	{
		switch (type)
		{
		case FieldDataType.Numeric:
			if (!nullable)
			{
				return typeof(decimal);
			}
			return typeof(decimal?);
		case FieldDataType.Text:
			return typeof(string);
		case FieldDataType.DateTime:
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
