using System.Collections.Generic;
using System.Linq;
using DatabaseSchemaReader.DataSchema;

namespace FastBIRe;

public class RealTriggerHelper
{
	public static readonly RealTriggerHelper Instance = new RealTriggerHelper();

	public const string InsertTail = "_insert";

	public const string UpdateTail = "_update";

	public string Drop(string name, string destTable, SqlType sqlType)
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
			return DropPostgreSQL(name, destTable);
		default:
			return string.Empty;
		}
	}

	public string Create(string name, string destTable, SourceTableDefine table, SqlType sqlType)
	{
		switch (sqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return CreateSqlServer(name, destTable, table, sqlType);
		case SqlType.MySql:
			return CreateMySql(name, destTable, table, sqlType);
		case SqlType.SQLite:
			return CreateSqlite(name, destTable, table, sqlType);
		case SqlType.PostgreSql:
			return CreatePostgreSQL(name, destTable, table, sqlType);
		default:
			return string.Empty;
		}
	}

	private IEnumerable<WhereItem> GetWhereItems(SourceTableDefine table, SqlType sqlType)
	{
		MergeHelper helper = new MergeHelper(sqlType);
		foreach (SourceTableColumnDefine item in table.Columns.Where((SourceTableColumnDefine x) => !x.OnlySet && x.IsGroup))
		{
			if (item.ExpandDateTime)
			{
				string field = DefaultDateTimePartNames.GetField(item.Method, item.Field, out var ok);
				if (ok)
				{
					yield return new WhereItem(item.Field, helper.Wrap(field), helper.ToRaw(item.Method, "NEW." + helper.Wrap(item.Field), quto: false));
					continue;
				}
			}
			yield return new WhereItem(item.Field, item.Raw, helper.ToRaw(item.Method, "NEW." + helper.Wrap(item.Field), quto: false));
		}
	}

	public string CreateMySql(string name, string destTable, SourceTableDefine table, SqlType sqlType)
	{
		string value = name + "_insert";
		string value2 = name + "_update";
		MergeHelper mergeHelper = new MergeHelper(sqlType)
		{
			WhereItems = GetWhereItems(table, sqlType)
		};
		string value3 = mergeHelper.CompileInsert(destTable, table);
		string value4 = mergeHelper.CompileUpdate(destTable, table);
		return $"\nCREATE TRIGGER `{value}` AFTER UPDATE ON `{table.Table}`\nFOR EACH ROW\nBEGIN\n    {value3}\n    {value4}\nEND;\nCREATE TRIGGER `{value2}` AFTER INSERT ON `{table.Table}`\nFOR EACH ROW\nBEGIN\n    {value3}\n    {value4}\nEND;\n";
	}

	public string CreateSqlServer(string name, string destTable, SourceTableDefine table, SqlType sqlType)
	{
		string value = name + "_insert";
		string value2 = name + "_update";
		MergeHelper mergeHelper = new MergeHelper(sqlType);
		CompileOptions options = new CompileOptions
		{
			EffectTable = "INSERTED",
			IncludeEffectJoin = true
		};
		string value3 = mergeHelper.CompileInsert(destTable, table, options);
		string value4 = mergeHelper.CompileUpdate(destTable, table, options);
		return $"\nCREATE TRIGGER [{value2}] ON [{table.Table}] AFTER INSERT\nAS\nBEGIN\n    SET NOCOUNT ON;\n    {value3}\n    {value4}\nEND;\nCREATE TRIGGER [{value}] ON [{table.Table}] AFTER UPDATE\nAS\nBEGIN\n    SET NOCOUNT ON;\n    {value3}\n    {value4}\nEND;\n";
	}

	public string CreateSqlite(string name, string destTable, SourceTableDefine table, SqlType sqlType)
	{
		string value = name + "_insert";
		string value2 = name + "_update";
		MergeHelper mergeHelper = new MergeHelper(sqlType)
		{
			WhereItems = GetWhereItems(table, sqlType)
		};
		string value3 = mergeHelper.CompileInsert(destTable, table);
		string value4 = mergeHelper.CompileUpdate(destTable, table);
		return $"\nCREATE TRIGGER [{value2}] AFTER INSERT ON [{table.Table}]\nBEGIN\n    {value3}\n    {value4}\nEND;\n\nCREATE TRIGGER [{value}] AFTER UPDATE ON [{table.Table}]\nBEGIN\n    {value3}\n    {value4}\nEND;\n";
	}

	private bool IsTimePartMethod(ToRawMethod method)
	{
		if ((uint)(method - 7) <= 7u)
		{
			return true;
		}
		return false;
	}

	public string CreatePostgreSQL(string name, string destTable, SourceTableDefine table, SqlType sqlType)
	{
		string value = name + "_update";
		string value2 = name + "_insert";
		string funName = PostgresqlHelper.GetFunName(name);
		MergeHelper mergeHelper = new MergeHelper(sqlType)
		{
			WhereItems = GetWhereItems(table, sqlType)
		};
		string value3 = mergeHelper.CompileInsert(destTable, table);
		string value4 = mergeHelper.CompileUpdate(destTable, table);
		return $"\nCREATE FUNCTION {funName}() RETURNS TRIGGER AS $$\nBEGIN\n    {string.Join("\n", from x in table.Columns
			where x.IsGroup && IsTimePartMethod(x.Method)
			select $"NEW.\"{x.Field}\" := TO_CHAR(NEW.\"{x.Field}\", 'yyyy-MM-dd HH24:MI');")}\n  {value3}\n  {value4}\n  RETURN NEW;\nEND;\n$$ LANGUAGE plpgsql;\n\nCREATE TRIGGER \"{value2}\" AFTER INSERT ON \"{table.Table}\"\nFOR EACH ROW\nEXECUTE FUNCTION {funName}();\n\nCREATE TRIGGER \"{value}\" AFTER UPDATE ON \"{table.Table}\"\nFOR EACH ROW\nEXECUTE FUNCTION {funName}();\n";
	}

	public string DropMySql(string name)
	{
		return $"\nDROP TRIGGER IF EXISTS `{name}{"_insert"}`;\nDROP TRIGGER IF EXISTS `{name}{"_update"}`;";
	}

	public string DropSqlServer(string name)
	{
		return $"\nDROP TRIGGER IF EXISTS [{name}{"_insert"}];\nDROP TRIGGER IF EXISTS [{name}{"_update"}];";
	}

	public string DropSqlite(string name)
	{
		return $"\nDROP TRIGGER IF EXISTS [{name}{"_insert"}];\nDROP TRIGGER IF EXISTS [{name}{"_update"}];\n";
	}

	public string DropPostgreSQL(string name, string sourceTable)
	{
		string funName = PostgresqlHelper.GetFunName(name);
		return $"\nDROP TRIGGER IF EXISTS \"{name}{"_insert"}\" ON \"{sourceTable}\";\nDROP TRIGGER IF EXISTS \"{name}{"_update"}\" ON \"{sourceTable}\";\nDROP FUNCTION IF EXISTS {funName}();\n";
	}
}
