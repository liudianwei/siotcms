using System;
using System.Collections.Generic;
using System.Linq;
using DatabaseSchemaReader.DataSchema;

namespace FastBIRe;

public class TableHelper
{
	public SqlType SqlType { get; }

	public TableHelper(SqlType sqlType)
	{
		SqlType = sqlType;
	}

	public string CreateIndex(string name, string table, string[] fields, bool[]? descs = null, bool unique = false)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < fields.Length; i++)
		{
			string input = fields[i];
			if (descs == null || descs.Length < i)
			{
				list.Add(Wrap(input));
			}
			else
			{
				list.Add(Wrap(input) + " " + (descs[i] ? "DESC" : "ASC"));
			}
		}
		string value = string.Empty;
		if (unique)
		{
			value = "UNIQUE ";
		}
		return $"CREATE {value}INDEX {Wrap(name)} ON {Wrap(table)} ({string.Join(",", list)});";
	}

	private string Wrap(string input)
	{
		switch (SqlType)
		{
		case SqlType.MySql:
			return "`" + input + "`";
		case SqlType.SQLite:
		case SqlType.PostgreSql:
			return "\"" + input + "\"";
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "[" + input + "]";
		default:
			return input;
		}
	}

	public string DropIndex(string name, string table)
	{
		switch (SqlType)
		{
		case SqlType.MySql:
			return $"DROP INDEX `{name}` ON `{table}`;";
		case SqlType.SqlServer:
			return $"DROP INDEX [{table}].[{name}];";
		case SqlType.SQLite:
		case SqlType.PostgreSql:
			return "DROP INDEX \"" + name + "\";";
		default:
			throw new NotSupportedException(SqlType.ToString());
		}
	}

	public string CreateDropTable(string table)
	{
		return "DROP TABLE " + Wrap(table) + ";";
	}

	public string CreateTable(string table, IEnumerable<SourceTableColumnDefine> columns)
	{
		return $"\nCREATE TABLE {Wrap(table)} (\n    {string.Join(",\n    ", columns.Select((SourceTableColumnDefine x) => Wrap(x.Field) + " " + x.Type))},\n    PRIMARY KEY ({string.Join(",", columns.Select((SourceTableColumnDefine x) => Wrap(x.Field)))})\n);";
	}
}
