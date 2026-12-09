namespace CMS.Framework.Variable.VariableConfig;

public static class ReadWriteModeConvertor
{
	public static string? ToString(ReadWriteMode valueType)
	{
		return valueType switch
		{
			ReadWriteMode.ReadWrite => "读写", 
			ReadWriteMode.Read => "只读", 
			ReadWriteMode.Write => "只写", 
			_ => null, 
		};
	}

	public static ReadWriteMode? FromString(string valueString)
	{
		return valueString switch
		{
			"读写" => (ReadWriteMode?)ReadWriteMode.ReadWrite, 
			"只读" => ReadWriteMode.Read, 
			"只写" => ReadWriteMode.Write, 
			_ => null, 
		};
	}
}
