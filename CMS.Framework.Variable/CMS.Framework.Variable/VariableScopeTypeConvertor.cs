namespace CMS.Framework.Variable;

public static class VariableScopeTypeConvertor
{
	public static string? ToString(VariableScopeType valueType)
	{
		return valueType switch
		{
			VariableScopeType.Server => "服务端", 
			VariableScopeType.Client => "客户端", 
			_ => null, 
		};
	}

	public static VariableScopeType? FromString(string valueString)
	{
		if (!(valueString == "服务端"))
		{
			if (valueString == "客户端")
			{
				return VariableScopeType.Client;
			}
			return null;
		}
		return VariableScopeType.Server;
	}
}
