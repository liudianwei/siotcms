namespace CMS.Framework.Variable.VariableConfig;

public static class ReadWriteRuleConvertor
{
	public static string? ToString(ReadWriteRule valueType)
	{
		return valueType switch
		{
			ReadWriteRule.RoundDown => "舍位取数", 
			ReadWriteRule.Round => "四舍五入", 
			ReadWriteRule.RoundUp => "进位取数", 
			ReadWriteRule.Trim => "去除前后空白字符", 
			ReadWriteRule.TrimAll => "去除全部空白字符", 
			_ => null, 
		};
	}

	public static ReadWriteRule? FromString(string valueString)
	{
		return valueString switch
		{
			"舍位取数" => (ReadWriteRule?)ReadWriteRule.RoundDown, 
			"四舍五入" => ReadWriteRule.Round, 
			"进位取数" => ReadWriteRule.RoundUp, 
			"去除前后空白字符" => ReadWriteRule.Trim, 
			"去除全部空白字符" => ReadWriteRule.TrimAll, 
			_ => null, 
		};
	}
}
