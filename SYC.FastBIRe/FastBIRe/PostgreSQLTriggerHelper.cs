namespace FastBIRe;

public static class PostgreSQLTriggerHelper
{
	public static string GetNpgSqlFunName(string name)
	{
		return "fun_" + name.Replace('-', '_');
	}
}
