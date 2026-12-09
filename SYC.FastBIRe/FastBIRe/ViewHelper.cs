using DatabaseSchemaReader.DataSchema;

namespace FastBIRe;

public static class ViewHelper
{
	public static string Create(string viewName, string script, SqlType sqlType)
	{
		string value = MergeHelper.GetMethodWrapper(sqlType).Quto(viewName);
		return $"CREATE VIEW {value} AS {script};";
	}

	public static string Drop(string viewName, SqlType sqlType)
	{
		string text = MergeHelper.GetMethodWrapper(sqlType).Quto(viewName);
		switch (sqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return $"IF EXISTS (SELECT * FROM sys.views WHERE object_id = OBJECT_ID(N'{text}')) DROP VIEW {text};";
		case SqlType.MySql:
		case SqlType.SQLite:
		case SqlType.PostgreSql:
			return "DROP VIEW IF EXISTS " + text + ";";
		default:
			return string.Empty;
		}
	}
}
