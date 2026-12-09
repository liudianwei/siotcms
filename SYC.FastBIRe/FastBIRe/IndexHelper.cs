using System;
using System.Collections.Generic;
using Ao.Stock.Querying;
using DatabaseSchemaReader.DataSchema;

namespace FastBIRe;

public class IndexHelper
{
	private readonly IMethodWrapper _methodWrapper;

	public SqlType SqlType { get; }

	public IndexHelper(SqlType sqlType)
	{
		SqlType = sqlType;
		_methodWrapper = MethodWrapperHelper.GetMethodWrapper(sqlType);
	}

	public string Create(string name, string table, string[] fields, bool[]? descs = null, bool unique = false)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < fields.Length; i++)
		{
			string input = fields[i];
			if (descs == null || descs.Length < i)
			{
				list.Add(_methodWrapper.Quto(input));
			}
			else
			{
				list.Add(_methodWrapper.Quto(input) + " " + (descs[i] ? "DESC" : "ASC"));
			}
		}
		string value = string.Empty;
		if (unique)
		{
			value = "UNIQUE ";
		}
		return $"CREATE {value}INDEX {_methodWrapper.Quto(name)} ON {_methodWrapper.Quto(table)} ({string.Join(",", list)});";
	}

	public IList<string> CreateIfNotExists(string name, string database, string table, string[] fields, bool[]? descs = null, bool unique = false)
	{
		List<string> list = new List<string>();
		switch (SqlType)
		{
		case SqlType.MySql:
			list.AddRange(CreateIfNotExistsMySql(name, database, table, fields, descs, unique));
			break;
		case SqlType.SQLite:
		case SqlType.PostgreSql:
			list.Add(CreateIfNotExists(name, table, fields, descs, unique));
			break;
		case SqlType.SqlServer:
			list.Add(CreateIfNotExistsSqlServer(name, table, fields, descs, unique));
			break;
		case SqlType.Oracle:
			list.Add(CreateIfNotExistsOracle(name, table, fields, descs, unique));
			break;
		}
		return list;
	}

	public string Drop(string name, string table)
	{
		return $"DROP INDEX {_methodWrapper.Quto(name)} ON {_methodWrapper.Quto(table)};";
	}

	private string CreateIfNotExists(string name, string table, string[] fields, bool[]? descs = null, bool unique = false)
	{
		string text = Create(name, table, fields, descs, unique);
		int num = text.IndexOf("INDEX", StringComparison.OrdinalIgnoreCase);
		if (num > 0)
		{
			text = text.Insert(num + 5, " IF NOT EXISTS");
		}
		return text;
	}

	private IList<string> CreateIfNotExistsMySql(string name, string database, string table, string[] fields, bool[]? descs = null, bool unique = false)
	{
		List<string> list = new List<string>();
		string text = Guid.NewGuid().ToString().Replace("-", "");
		string value = Create(name, table, fields, descs, unique);
		string item = $"CREATE PROCEDURE create_index_{text}()\nBEGIN\n  IF NOT EXISTS (\n    SELECT 1 FROM INFORMATION_SCHEMA.STATISTICS\n    WHERE table_schema = '{database}'\n      AND table_name = '{table}'\n      AND index_name = '{name}'\n  ) THEN\n    {value}\n  END IF;\nEND";
		string item2 = "CALL create_index_" + text + "();";
		string item3 = "DROP PROCEDURE IF EXISTS create_index_" + text + ";";
		list.Add(item);
		list.Add(item2);
		list.Add(item3);
		return list;
	}

	private string CreateIfNotExistsSqlServer(string name, string table, string[] fields, bool[]? descs = null, bool unique = false)
	{
		string value = Create(name, table, fields, descs, unique);
		return $"IF NOT EXISTS (\n  SELECT 1 FROM sys.indexes\n  WHERE name = '{name}' AND object_id = OBJECT_ID('{table}')\n)\nBEGIN\n  {value}\nEND";
	}

	private string CreateIfNotExistsOracle(string name, string table, string[] fields, bool[]? descs = null, bool unique = false)
	{
		string text = Create(name, table, fields, descs, unique);
		return "BEGIN\n  EXECUTE IMMEDIATE '\n    " + text + "\n  ';\nEXCEPTION\n  WHEN OTHERS THEN\n    IF SQLCODE = -955 THEN  -- ORA-00955: 名称已被现有对象使用\n      NULL;  -- 索引已存在，忽略错误\n    ELSE\n      RAISE;\n    END IF;\nEND;";
	}
}
