namespace CMS.Framework.Variable;

public static class VariableDataTypeConverter
{
	public static string? ToTypeString(VariableDataType type)
	{
		return type switch
		{
			VariableDataType.Bool => "二进制变量", 
			VariableDataType.SByte => "有符号8位整型", 
			VariableDataType.Byte => "无符号8位整型", 
			VariableDataType.Int16 => "有符号16位整型", 
			VariableDataType.UInt16 => "无符号16位整型", 
			VariableDataType.Int32 => "有符号32位整型", 
			VariableDataType.UInt32 => "无符号32位整型", 
			VariableDataType.Int64 => "有符号64位整型", 
			VariableDataType.UInt64 => "无符号64位整型", 
			VariableDataType.Float => "F32位浮点数IEEE754", 
			VariableDataType.Double => "F64位浮点数IEEE754", 
			VariableDataType.Date => "日期", 
			VariableDataType.Time => "时间", 
			VariableDataType.DateTime => "日期时间", 
			VariableDataType.String => "字符串", 
			VariableDataType.WString => "宽字符串", 
			VariableDataType.Text8 => "文本变量8位字符集", 
			VariableDataType.Text16 => "文本变量16位字符集", 
			VariableDataType.Timer => "定时器", 
			VariableDataType.Ascii => "ASCII字符集", 
			VariableDataType.BCD16 => "16位BCD", 
			VariableDataType.BCD32 => "32位BCD", 
			VariableDataType.DateAndTime => "DT日期时间", 
			VariableDataType.S5Timer => "S5定时器", 
			VariableDataType.Array => "数组", 
			VariableDataType.Struct => "结构体", 
			VariableDataType.Object => "对象", 
			_ => null, 
		};
	}

	public static VariableDataType FromTypeString(string typeString)
	{
		return typeString switch
		{
			"二进制变量" => VariableDataType.Bool, 
			"有符号8位整型" => VariableDataType.SByte, 
			"无符号8位整型" => VariableDataType.Byte, 
			"有符号16位整型" => VariableDataType.Int16, 
			"无符号16位整型" => VariableDataType.UInt16, 
			"有符号32位整型" => VariableDataType.Int32, 
			"无符号32位整型" => VariableDataType.UInt32, 
			"有符号64位整型" => VariableDataType.Int64, 
			"无符号64位整型" => VariableDataType.UInt64, 
			"F32位浮点数IEEE754" => VariableDataType.Float, 
			"F64位浮点数IEEE754" => VariableDataType.Double, 
			"日期" => VariableDataType.Date, 
			"时间" => VariableDataType.Time, 
			"日期时间" => VariableDataType.DateTime, 
			"字符串" => VariableDataType.String, 
			"宽字符串" => VariableDataType.WString, 
			"文本变量8位字符集" => VariableDataType.Text8, 
			"文本变量16位字符集" => VariableDataType.Text16, 
			"定时器" => VariableDataType.Timer, 
			"ASCII字符集" => VariableDataType.Ascii, 
			"16位BCD" => VariableDataType.BCD16, 
			"32位BCD" => VariableDataType.BCD32, 
			"DT日期时间" => VariableDataType.DateAndTime, 
			"S5定时器" => VariableDataType.S5Timer, 
			"数组" => VariableDataType.Array, 
			"结构体" => VariableDataType.Struct, 
			"对象" => VariableDataType.Object, 
			_ => VariableDataType.None, 
		};
	}

	public static int? ToTypeIndex(VariableDataType type)
	{
		return type switch
		{
			VariableDataType.None => (int?)null, 
			VariableDataType.Bool => 0, 
			VariableDataType.SByte => 1, 
			VariableDataType.Byte => 2, 
			VariableDataType.Int16 => 3, 
			VariableDataType.UInt16 => 4, 
			VariableDataType.Int32 => 5, 
			VariableDataType.UInt32 => 6, 
			VariableDataType.Int64 => 7, 
			VariableDataType.UInt64 => 8, 
			VariableDataType.Float => 9, 
			VariableDataType.Double => 10, 
			VariableDataType.Date => 11, 
			VariableDataType.Time => 12, 
			VariableDataType.DateTime => 13, 
			VariableDataType.String => 14, 
			VariableDataType.WString => 15, 
			VariableDataType.Text8 => 16, 
			VariableDataType.Text16 => 17, 
			VariableDataType.Timer => 18, 
			VariableDataType.Ascii => 19, 
			VariableDataType.BCD16 => 20, 
			VariableDataType.BCD32 => 21, 
			VariableDataType.DateAndTime => 22, 
			VariableDataType.S5Timer => 23, 
			VariableDataType.Array => 29, 
			VariableDataType.Struct => 30, 
			VariableDataType.Object => 31, 
			_ => null, 
		};
	}

	public static VariableDataType FromTypeIndex(int index)
	{
		return index switch
		{
			0 => VariableDataType.Bool, 
			1 => VariableDataType.SByte, 
			2 => VariableDataType.Byte, 
			3 => VariableDataType.Int16, 
			4 => VariableDataType.UInt16, 
			5 => VariableDataType.Int32, 
			6 => VariableDataType.UInt32, 
			7 => VariableDataType.Int64, 
			8 => VariableDataType.UInt64, 
			9 => VariableDataType.Float, 
			10 => VariableDataType.Double, 
			11 => VariableDataType.Date, 
			12 => VariableDataType.Time, 
			13 => VariableDataType.DateTime, 
			14 => VariableDataType.String, 
			15 => VariableDataType.WString, 
			16 => VariableDataType.Text8, 
			17 => VariableDataType.Text16, 
			18 => VariableDataType.Timer, 
			19 => VariableDataType.Ascii, 
			20 => VariableDataType.BCD16, 
			21 => VariableDataType.BCD32, 
			22 => VariableDataType.DateAndTime, 
			23 => VariableDataType.S5Timer, 
			29 => VariableDataType.Array, 
			30 => VariableDataType.Struct, 
			31 => VariableDataType.Object, 
			_ => VariableDataType.None, 
		};
	}

	public static int ToSdkDataType(VariableDataType dataType)
	{
		return dataType switch
		{
			VariableDataType.Bool => 0, 
			VariableDataType.SByte => 1, 
			VariableDataType.Byte => 2, 
			VariableDataType.Int16 => 3, 
			VariableDataType.UInt16 => 4, 
			VariableDataType.Int32 => 5, 
			VariableDataType.UInt32 => 6, 
			VariableDataType.Int64 => 7, 
			VariableDataType.UInt64 => 8, 
			VariableDataType.Float => 9, 
			VariableDataType.Double => 10, 
			VariableDataType.Date => 16, 
			VariableDataType.Time => 17, 
			VariableDataType.DateTime => 18, 
			VariableDataType.String => 11, 
			VariableDataType.WString => 12, 
			VariableDataType.Text8 => 13, 
			VariableDataType.Text16 => 14, 
			VariableDataType.Timer => 15, 
			VariableDataType.Ascii => 19, 
			VariableDataType.BCD16 => 25, 
			VariableDataType.BCD32 => 26, 
			VariableDataType.DateAndTime => 27, 
			VariableDataType.S5Timer => 28, 
			_ => -1, 
		};
	}
}
