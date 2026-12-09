namespace CMS.Framework.Variable.VariableConfig;

public static class InitValueTypeConvertor
{
	public static string? ToString(InitValueType valueType)
	{
		return valueType switch
		{
			InitValueType.None => "无", 
			InitValueType.Set => "设定值", 
			InitValueType.Exit => "保存值", 
			_ => null, 
		};
	}

	public static InitValueType? FromString(string valueString)
	{
		return valueString switch
		{
			"无" => (InitValueType?)InitValueType.None, 
			"设定值" => InitValueType.Set, 
			"保存值" => InitValueType.Exit, 
			_ => null, 
		};
	}
}
