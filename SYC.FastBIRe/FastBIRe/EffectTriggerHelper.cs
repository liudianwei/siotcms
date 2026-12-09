using System;
using System.Collections.Generic;
using System.Linq;
using DatabaseSchemaReader.DataSchema;

namespace FastBIRe;

public class EffectTriggerHelper
{
	public const string Update = "_update";

	public const string Insert = "_insert";

	public static readonly EffectTriggerHelper Instance = new EffectTriggerHelper();

	public string[] Drop(string name, string sourceTable, SqlType sqlType)
	{
		switch (sqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return DropSqlServer(name);
		case SqlType.MySql:
			return DropMySql(name);
		case SqlType.SQLite:
			return DropSqlite(name);
		case SqlType.PostgreSql:
			return DropPostgreSQL(name, sourceTable);
		default:
			return Array.Empty<string>();
		}
	}

	public string[] Create(string name, string sourceTable, string targetTable, IEnumerable<TriggerField> columns, SqlType sqlType)
	{
		switch (sqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return CreateSqlServer(name, sourceTable, targetTable, columns);
		case SqlType.MySql:
			return CreateMySql(name, sourceTable, targetTable, columns);
		case SqlType.SQLite:
			return CreateSqlite(name, sourceTable, targetTable, columns);
		case SqlType.PostgreSql:
			return CreatePostgreSQL(name, sourceTable, targetTable, columns);
		default:
			return Array.Empty<string>();
		}
	}

	public string[] CreateMySql(string name, string sourceTable, string targetTable, IEnumerable<TriggerField> columns)
	{
		return new string[2]
		{
			GenSql(update: false),
			GenSql(update: true)
		};
		string GenSql(bool update)
		{
			return $"CREATE TRIGGER `{name}{(update ? "_update" : "_insert")}` AFTER {(update ? "UPDATE" : "INSERT")} ON `{sourceTable}`\nFOR EACH ROW\nBEGIN\n    IF {string.Join(" AND ", from x in columns.Select((TriggerField x) => x.Target).Distinct()
				select "NEW.`" + x + "` IS NOT NULL")} THEN\n\tINSERT IGNORE INTO `{targetTable}`({string.Join(",", columns.Select((TriggerField x) => "`" + x.Field + "`"))}) VALUES({string.Join(",", columns.Select((TriggerField x) => x.Raw))});\n    END IF;\nEND;\n";
		}
	}

	public string[] CreateSqlServer(string name, string sourceTable, string targetTable, IEnumerable<TriggerField> columns)
	{
		return new string[2]
		{
			GenSql(update: false),
			GenSql(update: true)
		};
		string GenSql(bool update)
		{
			return $"CREATE TRIGGER [{name}{(update ? "_update" : "_insert")}] ON [{sourceTable}] AFTER {(update ? "UPDATE" : "INSERT")}\nAS\nBEGIN\n    SET NOCOUNT ON;\n    INSERT INTO [{targetTable}] ({string.Join(",", columns.Select((TriggerField x) => "[" + x.Field + "]"))})\n    SELECT {string.Join(",", columns.Select((TriggerField x) => x.Raw))}\n    FROM (\n        SELECT {string.Join(",", columns.Select((TriggerField x) => string.Format(x.RawFormat, "[NEW].[" + x.Field + "]") + " AS [" + x.Field + "]"))} \n        FROM INSERTED AS [NEW] \n        WHERE {string.Join(" AND ", from x in columns.Select((TriggerField x) => x.Target).Distinct()
				select "[NEW].[" + x + "] IS NOT NULL")}\n        GROUP BY {string.Join(",", columns.Select((TriggerField x) => string.Format(x.RawFormat, "[NEW].[" + x.Field + "]")))}\n        HAVING NOT EXISTS(\n            SELECT 1 FROM [{targetTable}] AS [t] \n            WHERE {string.Join(" AND ", columns.Select((TriggerField x) => string.Format(x.RawFormat, "[t].[" + x.Field + "]") + " = " + string.Format(x.RawFormat, "[NEW].[" + x.Field + "]")))}\n        )\n    ) AS [NEW];\nEND;\n";
		}
	}

	public string[] CreateSqlite(string name, string sourceTable, string targetTable, IEnumerable<TriggerField> columns)
	{
		return new string[2]
		{
			GenSql(update: false),
			GenSql(update: true)
		};
		string GenSql(bool update)
		{
			return $"CREATE TRIGGER [{name}{(update ? "_update" : "_insert")}] {(update ? "UPDATE" : "INSERT")} ON [{sourceTable}]\nWHEN {string.Join(" AND ", from x in columns.Select((TriggerField x) => x.Target).Distinct()
				select "[NEW].[" + x + "] IS NOT NULL")}\nBEGIN\n    INSERT OR IGNORE INTO [{targetTable}] ({string.Join(",", columns.Select((TriggerField x) => "[" + x.Field + "]"))}) VALUES({string.Join(",", columns.Select((TriggerField x) => x.Raw))});\nEND;\n";
		}
	}

	public string[] CreatePostgreSQL(string name, string sourceTable, string targetTable, IEnumerable<TriggerField> columns)
	{
		PostgreSQLTriggerHelper.GetNpgSqlFunName(name);
		return new string[2]
		{
			GenSql(update: false),
			GenSql(update: true)
		};
		string GenSql(bool update)
		{
			string npgSqlFunName = PostgreSQLTriggerHelper.GetNpgSqlFunName(name + (update ? "_update" : "_insert"));
			return $"CREATE OR REPLACE FUNCTION {npgSqlFunName}() RETURNS TRIGGER AS $$\nBEGIN\n  IF {string.Join(" AND ", from x in columns.Select((TriggerField x) => x.Target).Distinct()
				select "NEW.\"" + x + "\" IS NOT NULL")} THEN\n  INSERT INTO \"{targetTable}\" ({string.Join(",", columns.Select((TriggerField x) => "\"" + x.Field + "\""))}) VALUES ({string.Join(",", columns.Select((TriggerField x) => x.Raw))})\n    ON CONFLICT DO NOTHING;\n  END IF;\n  RETURN NEW;\nEND;\n$$ LANGUAGE plpgsql;\n\nCREATE OR REPLACE TRIGGER \"{name + (update ? "_update" : "_insert")}\" AFTER {(update ? "UPDATE" : "INSERT")} ON \"{sourceTable}\"\nFOR EACH ROW\nEXECUTE FUNCTION {npgSqlFunName}();\n";
		}
	}

	public string[] DropMySql(string name)
	{
		return new string[2]
		{
			"DROP TRIGGER IF EXISTS `" + name + "_insert`;",
			"DROP TRIGGER IF EXISTS `" + name + "_update`;"
		};
	}

	public string[] DropSqlServer(string name)
	{
		return new string[2]
		{
			"DROP TRIGGER IF EXISTS [" + name + "_insert];",
			"DROP TRIGGER IF EXISTS [" + name + "_update];"
		};
	}

	public string[] DropSqlite(string name)
	{
		return new string[2]
		{
			"DROP TRIGGER IF EXISTS [" + name + "_insert];",
			"DROP TRIGGER IF EXISTS [" + name + "_update];"
		};
	}

	public string[] DropPostgreSQL(string name, string sourceTable)
	{
		return new string[4]
		{
			$"DROP TRIGGER IF EXISTS \"{name}{"_insert"}\" ON \"{sourceTable}\";",
			"DROP FUNCTION IF EXISTS " + PostgreSQLTriggerHelper.GetNpgSqlFunName(name + "_insert") + "();",
			$"DROP TRIGGER IF EXISTS \"{name}{"_update"}\" ON \"{sourceTable}\";",
			"DROP FUNCTION IF EXISTS " + PostgreSQLTriggerHelper.GetNpgSqlFunName(name + "_update") + "();"
		};
	}
}
