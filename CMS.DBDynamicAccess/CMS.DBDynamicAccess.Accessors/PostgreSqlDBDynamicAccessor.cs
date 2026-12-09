using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using CMS.DBDynamicAccess.Abstractions.Helpers;
using CMS.DBDynamicAccess.Abstractions.Models;
using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace CMS.DBDynamicAccess.Accessors;

public class PostgreSqlDBDynamicAccessor : DBDynamicAccessor
{
	public PostgreSqlDBDynamicAccessor(ILogger<DBDynamicAccessor> logger, DynamicDbContext dbContext, DynamicAccessDatabaseType databaseType, string connectionString)
		: base(logger, dbContext, databaseType, connectionString)
	{
	}

	public override async Task<bool> CheckDatabaseExists(string dbName)
	{
		try
		{
			using NpgsqlConnection connection = new NpgsqlConnection(_connectionString);
			string sql = "SELECT datname FROM pg_database WHERE datname = '" + dbName + "'";
			if ((await connection.QueryAsync<string>(sql)).Any())
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			_logger.LogError("检查数据库是否存在出现异常，详细信息：" + ex.ToString());
			return false;
		}
	}

	public override async Task<string> ViewCreate(string businessIdentification, string sql)
	{
		using DbConnection connection = new NpgsqlConnection(_connectionString);
		await connection.OpenAsync();
		string text = ComputeMD5Hash(businessIdentification);
		string viewName = "cms_" + text;
		return await ViewCreate(connection, businessIdentification, sql, viewName);
	}

	public override async Task<List<string>> DBTablesGet(string dbName, string schema = "")
	{
		schema = "public";
		List<string> result = new List<string>();
		using (DbConnection connection = new NpgsqlConnection(_connectionString))
		{
			string sql = "SELECT table_name FROM information_schema.tables WHERE table_schema = '" + schema + "'  AND table_type = 'BASE TABLE';";
			result = await DBTablesGet(connection, sql);
		}
		return result;
	}

	public override async Task<List<TableFieldModel>> TableFieldsGet(string dbName, string tableName, string schema = "")
	{
		schema = "public";
		List<TableFieldModel> list = new List<TableFieldModel>();
		using (DbConnection connection = new NpgsqlConnection(_connectionString))
		{
			string sql = $"\r\n                    SELECT\r\n                        c.column_name AS ColumnName ,\r\n                        c.data_type AS DataType,\r\n                        c.is_nullable AS IsNullable,\r\n                        CASE\r\n                            WHEN kcu.column_name IS NOT NULL THEN 'PRI'\r\n                            ELSE ''\r\n                        END AS ColumnKey\r\n                    FROM\r\n                        information_schema.columns c\r\n                        LEFT JOIN information_schema.key_column_usage kcu\r\n                            ON c.column_name = kcu.column_name\r\n                            AND c.table_name = kcu.table_name\r\n                            AND c.table_schema = kcu.table_schema\r\n                        LEFT JOIN information_schema.table_constraints tc\r\n                            ON kcu.constraint_name = tc.constraint_name\r\n                            AND kcu.table_schema = tc.table_schema\r\n                            AND tc.constraint_type = 'PRIMARY KEY'\r\n                    WHERE\r\n                        c.table_schema = '{schema}'\r\n                        AND c.table_name = '{tableName}';";
			list = await TableFieldsGet(connection, sql);
			foreach (TableFieldModel item in list)
			{
				item.ClrType = DbTypeConverter.GetClrType(item.DataType, DatabaseType);
				item.IsPrimaryKey = item.ColumnKey.ToUpper() == "PRI";
			}
		}
		return list;
	}

	public override async Task BatchInsert(string tableName, List<IDictionary<string, object?>> datas, string schema = "")
	{
		schema = "public";
		if (datas.Count != 0 && datas[0].Keys.Count != 0)
		{
			string value = string.Join(",", datas[0].Keys.Select((string a) => "\"" + a + "\"").ToList());
			string value2 = string.Join(",", datas[0].Keys.Select((string a) => "@" + a).ToList());
			using DbConnection connection = new NpgsqlConnection(_connectionString);
			string sql = $"INSERT INTO \"{tableName}\" ({value}) VALUES ({value2});";
			await BatchInsert(connection, sql, datas);
		}
	}

	public override async Task<List<IDictionary<string, object?>>> DataAdaptConvert(List<TableFieldModel> fields, List<IDictionary<string, object?>> datas)
	{
		await Task.CompletedTask;
		foreach (IDictionary<string, object> data in datas)
		{
			foreach (string itemKey in data.Keys)
			{
				TableFieldModel tableFieldModel = fields.FirstOrDefault((TableFieldModel a) => a.ColumnName == itemKey);
				if (tableFieldModel != null && data[itemKey] != null)
				{
					if (tableFieldModel.DataType.ToLower() == "date")
					{
						DateTime.TryParse(data[itemKey].ToString(), out var result);
						data[itemKey] = result.ToString("yyyy-MM-dd");
					}
					else if (tableFieldModel.DataType.ToLower() == "timestamp with time zone" || tableFieldModel.DataType.ToLower() == "timestamp without time zone" || tableFieldModel.DataType.ToLower() == "timestamp")
					{
						DateTime.TryParse(data[itemKey].ToString(), out var result2);
						data[itemKey] = result2.ToString("yyyy-MM-dd HH:mm:ss");
					}
				}
			}
		}
		return datas;
	}

	public override async Task<List<TableFieldModel>> TableFieldsGetBySql(string querySql, IDictionary<string, object?>? parameters = null)
	{
		using DbConnection connection = new NpgsqlConnection(_connectionString);
		return await TableFieldsGetBySql(connection, querySql, parameters);
	}

	public override async Task<IEnumerable<IDictionary<string, object?>>> QueryData(string querySql, IDictionary<string, object?> parameters)
	{
		using DbConnection connection = new NpgsqlConnection(_connectionString);
		return await QueryData(connection, querySql, parameters);
	}

	public override async Task<object> ExecuteReader(string querySql, IDictionary<string, object?> parameters, Func<IDataReader, object> func)
	{
		using DbConnection connection = new NpgsqlConnection(_connectionString);
		return await ExecuteReader(connection, querySql, parameters, func);
	}
}
