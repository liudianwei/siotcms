using System;
using System.Data.Common;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using DatabaseSchemaReader.DataSchema;

namespace FastBIRe;

public static class IndexByteLenHelper
{
	public static async Task<int> GetIndexByteLenAsync(DbConnection connection, SqlType sqlType, int timeOut = 300, CancellationToken token = default(CancellationToken))
	{
		string sql;
		switch (sqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			sql = SqlServer();
			break;
		case SqlType.MySql:
			sql = MySql();
			break;
		case SqlType.SQLite:
			sql = Sqlite();
			break;
		case SqlType.PostgreSql:
			sql = PostgreSQL();
			break;
		default:
			throw new NotSupportedException(sqlType.ToString());
		}
		using (DbCommand command = connection.CreateCommand(sql))
		{
			command.CommandTimeout = timeOut;
			token.ThrowIfCancellationRequested();
			object obj = await command.ExecuteScalarAsync(token);
			switch (sqlType)
			{
			case SqlType.SqlServer:
			case SqlType.SQLite:
			case SqlType.SqlServerCe:
			case SqlType.PostgreSql:
				return Convert.ToInt32(obj);
			case SqlType.MySql:
				if (obj == null)
				{
					return 768;
				}
				return 3072;
			}
		}
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string SqlServer()
	{
		return "SELECT\n    CASE WHEN CONVERT(NVARCHAR(128),SERVERPROPERTY('Edition')) LIKE '%Enterprise Edition%'\n        THEN 900\n        WHEN CONVERT(NVARCHAR(128),SERVERPROPERTY('Edition')) LIKE '%Developer Edition%'\n        THEN 900\n        WHEN CONVERT(NVARCHAR(128),SERVERPROPERTY('Edition')) LIKE '%Standard Edition%'\n        THEN 700\n        WHEN CONVERT(NVARCHAR(128),SERVERPROPERTY('Edition')) LIKE '%Web Edition%'\n        THEN 700\n        ELSE 400\n    END AS max_index_length;";
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string MySql()
	{
		return "SHOW VARIABLES LIKE 'innodb_large_prefix';";
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string Sqlite()
	{
		return "PRAGMA page_size;";
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string PostgreSQL()
	{
		return "SELECT current_setting('block_size')::int * 32767;";
	}
}
