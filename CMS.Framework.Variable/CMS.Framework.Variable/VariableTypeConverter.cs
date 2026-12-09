namespace CMS.Framework.Variable;

public static class VariableTypeConverter
{
	public static string? ToString(VariableType valueType)
	{
		return valueType switch
		{
			VariableType.IO => "外部变量", 
			VariableType.System => "系统变量", 
			VariableType.Inner => "内部变量", 
			VariableType.Mapping => "外部映射", 
			VariableType.Expression => "逻辑变量", 
			VariableType.Share => "共享站点", 
			_ => null, 
		};
	}

	public static VariableType? FromString(string valueString)
	{
		return valueString switch
		{
			"IO变量" => (VariableType?)VariableType.IO, 
			"外部变量" => VariableType.IO, 
			"系统变量" => VariableType.System, 
			"内部变量" => VariableType.Inner, 
			"外部映射" => VariableType.Mapping, 
			"逻辑变量" => VariableType.Expression, 
			"共享站点" => VariableType.Share, 
			_ => null, 
		};
	}

	public static string ToSourceString(VariableType? valueType)
	{
		if (!valueType.HasValue || valueType == VariableType.None)
		{
			return string.Empty;
		}
		if (valueType == VariableType.IO)
		{
			return "外部变量";
		}
		if (valueType == VariableType.Share)
		{
			return "共享变量";
		}
		return "内部变量";
	}
}
