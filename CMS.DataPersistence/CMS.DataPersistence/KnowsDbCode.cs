using System;
using DatabaseSchemaReader.DataSchema;

namespace CMS.DataPersistence;

public static class KnowsDbCode
{
	public const string Mysql = "mysql";

	public const string MariaDB = "mariadb";

	public const string SqlServer = "sqlserver";

	public const string Sqlite = "sqlite";

	public const string PostgreSql = "postgresql";

	public const string Oracle = "oracle";

	public static SqlType GetSqlType(string type)
	{
		if (IsMysql(type) || IsMariaDB(type))
		{
			return SqlType.MySql;
		}
		if (IsOracle(type))
		{
			return SqlType.Oracle;
		}
		if (IsSqlServer(type))
		{
			return SqlType.SqlServer;
		}
		if (IsSqlite(type))
		{
			return SqlType.SQLite;
		}
		if (IsPostgreSql(type))
		{
			return SqlType.PostgreSql;
		}
		throw new NotSupportedException(type);
	}

	public static bool IsMysql(string? type)
	{
		return NoCastEquals(type, "mysql");
	}

	public static bool IsMariaDB(string? type)
	{
		return NoCastEquals(type, "mariadb");
	}

	public static bool IsSqlServer(string? type)
	{
		return NoCastEquals(type, "sqlserver");
	}

	public static bool IsSqlite(string? type)
	{
		return NoCastEquals(type, "sqlite");
	}

	public static bool IsPostgreSql(string? type)
	{
		return NoCastEquals(type, "postgresql");
	}

	public static bool IsOracle(string? type)
	{
		return NoCastEquals(type, "oracle");
	}

	private static bool NoCastEquals(string? a, string? b)
	{
		return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
	}
}
