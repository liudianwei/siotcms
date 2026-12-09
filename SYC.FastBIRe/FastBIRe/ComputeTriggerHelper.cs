using System.Collections.Generic;
using System.Linq;
using DatabaseSchemaReader.DataSchema;

namespace FastBIRe;

public class ComputeTriggerHelper
{
	public const string Update = "_update";

	public const string Insert = "_insert";

	public static readonly ComputeTriggerHelper Instance = new ComputeTriggerHelper();

	public string? DropRaw(string name, string sourceTable, SqlType sqlType)
	{
		switch (sqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return DropSqlServerRaw(name);
		case SqlType.MySql:
			return DropMySqlRaw(name);
		case SqlType.SQLite:
			return DropSqliteRaw(name);
		case SqlType.PostgreSql:
			return DropPostgreSQLRaw(name, sourceTable);
		default:
			return null;
		}
	}

	public IEnumerable<string> Create(string name, string sourceTable, IEnumerable<TriggerField> columns, string idColumn, SqlType sqlType)
	{
		switch (sqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return CreateSqlServer(name, sourceTable, columns, idColumn);
		case SqlType.MySql:
			return CreateMySql(name, sourceTable, columns);
		case SqlType.SQLite:
			return CreateSqlite(name, sourceTable, columns, idColumn);
		case SqlType.PostgreSql:
			return CreatePostgreSQL(name, sourceTable, columns);
		default:
			return Enumerable.Empty<string>();
		}
	}

	public IEnumerable<string> CreateMySql(string name, string sourceTable, IEnumerable<TriggerField> columns)
	{
		yield return GenSql(update: false);
		yield return GenSql(update: true);
		string GenSql(bool update)
		{
			return $"CREATE TRIGGER `{name}{(update ? "_insert" : "_update")}` BEFORE {(update ? "INSERT" : "UPDATE")} ON `{sourceTable}`\nFOR EACH ROW\nBEGIN\n    {string.Join("\n", columns.Select((TriggerField x) => $"SET NEW.`{x.Field}` = CASE WHEN `NEW`.`{x.Target}` IS NULL THEN NULL ELSE {x.Raw} END;"))}\nEND;\n";
		}
	}

	public IEnumerable<string> CreateSqlServer(string name, string sourceTable, IEnumerable<TriggerField> columns, string idColumn)
	{
		yield return GenSql(update: false);
		yield return GenSql(update: true);
		string GenSql(bool update)
		{
			return $"CREATE TRIGGER [{name}{(update ? "_insert" : "_update")}] ON [{sourceTable}] AFTER {(update ? "INSERT" : "UPDATE")}\n        AS\n        BEGIN\n            SET NOCOUNT ON;\n            UPDATE [{sourceTable}] SET {string.Join(", ", columns.Select((TriggerField x) => "[" + x.Field + "] = " + x.Raw))}\n            WHERE [{sourceTable}].[{idColumn}] IN(SELECT [{idColumn}] FROM INSERTED WHERE {string.Join(" AND ", from x in columns.Select((TriggerField x) => x.Target).Distinct()
				select "[" + x + "] IS NOT NULL")});\n            UPDATE [{sourceTable}] SET {string.Join(", ", columns.Select((TriggerField x) => "[" + x.Field + "] = NULL"))}\n            WHERE [{sourceTable}].[{idColumn}] IN(SELECT [{idColumn}] FROM INSERTED WHERE {string.Join(" AND ", from x in columns.Select((TriggerField x) => x.Target).Distinct()
				select "[" + x + "] IS NULL")});\n        END;\n";
		}
	}

	public IEnumerable<string> CreateSqlite(string name, string sourceTable, IEnumerable<TriggerField> columns, string idColumn)
	{
		yield return GenSql(update: false);
		yield return GenSql(update: true);
		string GenSql(bool update)
		{
			return $"CREATE TRIGGER [{name}{(update ? "_insert" : "_update")}] AFTER {(update ? "INSERT" : "UPDATE")} ON [{sourceTable}]\n        BEGIN\n            UPDATE [{sourceTable}] SET {string.Join(", ", columns.Select((TriggerField x) => $"[{x.Field}] = CASE WHEN NEW.[{x.Target}] IS NULL THEN NULL ELSE {x.Raw} END"))}\n            WHERE [{idColumn}]=NEW.[{idColumn}];\n        END;\n";
		}
	}

	public IEnumerable<string> CreatePostgreSQL(string name, string sourceTable, IEnumerable<TriggerField> columns)
	{
		foreach (string item in GenSql(update: false))
		{
			yield return item;
		}
		foreach (string item2 in GenSql(update: true))
		{
			yield return item2;
		}
		IEnumerable<string> GenSql(bool update)
		{
			string funName = PostgreSQLTriggerHelper.GetNpgSqlFunName(name);
			yield return $"CREATE OR REPLACE FUNCTION {funName}{(update ? "_insert" : "_update")}() RETURNS TRIGGER AS $$\n        BEGIN\n              {string.Join("\n", columns.Select((TriggerField x) => $"NEW.\"{x.Field}\" = CASE WHEN NEW.\"{x.Target}\" IS NULL THEN NULL ELSE {x.Raw} END;"))}\n              RETURN NEW;\n        END;\n        $$ LANGUAGE plpgsql;\n        ";
			yield return $"\n        CREATE OR REPLACE TRIGGER \"{name}{(update ? "_insert" : "_update")}\" BEFORE {(update ? "INSERT" : "UPDATE")} ON \"{sourceTable}\"\n        FOR EACH ROW\n        EXECUTE FUNCTION {funName}{(update ? "_insert" : "_update")}();\n        ";
		}
	}

	public string DropMySqlRaw(string name)
	{
		return "DROP TRIGGER IF EXISTS `" + name + "`;";
	}

	public string DropSqliteRaw(string name)
	{
		return "DROP TRIGGER IF EXISTS `" + name + "`;";
	}

	public string DropSqlServerRaw(string name)
	{
		return "DROP TRIGGER IF EXISTS [" + name + "];";
	}

	public string DropPostgreSQLRaw(string name, string sourceTable)
	{
		string npgSqlFunName = PostgreSQLTriggerHelper.GetNpgSqlFunName(name);
		return $"\n        DROP TRIGGER IF EXISTS \"{name}\" ON \"{sourceTable}\";\n        DROP FUNCTION IF EXISTS {npgSqlFunName}();\n        ";
	}
}
