namespace CMS.Framework.Variable;

public static class VariableDataTypeHelpers
{
	public static object? GetDefaultValue(VariableDataType dataType)
	{
		switch (dataType)
		{
		case VariableDataType.Bool:
			return true;
		case VariableDataType.SByte:
			return (sbyte)0;
		case VariableDataType.Byte:
			return (byte)0;
		case VariableDataType.Int16:
			return (short)0;
		case VariableDataType.UInt16:
		case VariableDataType.BCD16:
			return (ushort)0;
		case VariableDataType.Int32:
			return 0;
		case VariableDataType.UInt32:
		case VariableDataType.Timer:
		case VariableDataType.BCD32:
		case VariableDataType.S5Timer:
			return 0u;
		case VariableDataType.Int64:
			return 0L;
		case VariableDataType.UInt64:
			return 0uL;
		case VariableDataType.Float:
			return 0f;
		case VariableDataType.Double:
			return 0.0;
		default:
			return null;
		}
	}

	public static (string? minSize, string? maxSize) GetSizeString(VariableDataType type)
	{
		string item = null;
		string item2 = null;
		switch (type)
		{
		case VariableDataType.Bool:
			item = bool.FalseString;
			item2 = bool.TrueString;
			break;
		case VariableDataType.SByte:
			item = sbyte.MinValue.ToString();
			item2 = sbyte.MaxValue.ToString();
			break;
		case VariableDataType.Byte:
			item = ((byte)0).ToString();
			item2 = byte.MaxValue.ToString();
			break;
		case VariableDataType.Int16:
			item = short.MinValue.ToString();
			item2 = short.MaxValue.ToString();
			break;
		case VariableDataType.UInt16:
		case VariableDataType.BCD16:
			item = ((ushort)0).ToString();
			item2 = ushort.MaxValue.ToString();
			break;
		case VariableDataType.Int32:
			item = int.MinValue.ToString();
			item2 = int.MaxValue.ToString();
			break;
		case VariableDataType.UInt32:
		case VariableDataType.Timer:
		case VariableDataType.BCD32:
		case VariableDataType.S5Timer:
			item = 0u.ToString();
			item2 = uint.MaxValue.ToString();
			break;
		case VariableDataType.Int64:
			item = long.MinValue.ToString();
			item2 = long.MaxValue.ToString();
			break;
		case VariableDataType.UInt64:
			item = 0uL.ToString();
			item2 = ulong.MaxValue.ToString();
			break;
		case VariableDataType.Float:
			item = (-3.4028234663852886E+38).ToString();
			item2 = 3.4028234663852886E+38.ToString();
			break;
		case VariableDataType.Double:
			item = double.MinValue.ToString();
			item2 = double.MaxValue.ToString();
			break;
		}
		return (minSize: item, maxSize: item2);
	}
}
