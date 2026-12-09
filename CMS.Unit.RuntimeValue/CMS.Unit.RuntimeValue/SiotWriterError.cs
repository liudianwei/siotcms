using System;
using Ao.Lang;
using CMS.Framework.Variable;

namespace CMS.Unit.RuntimeValue;

public static class SiotWriterError
{
	public static string GetErrorString(ILanguageRoot root, VariableDataType type, string? minSize, string? maxSize)
	{
		switch (type)
		{
		case VariableDataType.Date:
			return root["RuntimeVariable:Errors:WriteVariableWithDate", Array.Empty<object>()];
		case VariableDataType.Time:
			return root["RuntimeVariable:Errors:WriteVariableWithTime", Array.Empty<object>()];
		case VariableDataType.DateTime:
		case VariableDataType.DateAndTime:
			return root["RuntimeVariable:Errors:WriteVariableWithDateTime", Array.Empty<object>()];
		default:
			if (minSize == null && maxSize == null)
			{
				(minSize, maxSize) = VariableDataTypeHelpers.GetSizeString(type);
			}
			if (minSize != null && maxSize != null)
			{
				return root["RuntimeVariable:Errors:WriteVariableWithRange", new object[2] { minSize, maxSize }];
			}
			return root["RuntimeVariable:Errors:WriteVariable", Array.Empty<object>()];
		}
	}
}
