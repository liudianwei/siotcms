using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using CMS.DBDynamicAccess.Abstractions.Helpers;
using CMS.DBDynamicAccess.Abstractions.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace CMS.DBDynamicAccess.Accessors;

public class SqlServerDBDynamicAccessor : DBDynamicAccessor
{
	public SqlServerDBDynamicAccessor(ILogger<DBDynamicAccessor> logger, DynamicDbContext dbContext, DynamicAccessDatabaseType databaseType, string connectionString)
		: base(logger, dbContext, databaseType, connectionString)
	{
	}

	public override async Task<bool> CheckDatabaseExists(string dbName)
	{
		try
		{
			using SqlConnection connection = new SqlConnection(_connectionString);
			string sql = "SELECT name FROM sys.databases WHERE name = '" + dbName + "'";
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
		using DbConnection connection = new SqlConnection(_connectionString);
		await connection.OpenAsync();
		string text = ComputeMD5Hash(businessIdentification);
		string viewName = "cms_" + text;
		return await ViewCreate(connection, businessIdentification, sql, viewName);
	}

	public override async Task<List<string>> DBTablesGet(string dbName, string schema = "")
	{
		schema = "dbo";
		List<string> result = new List<string>();
		using (DbConnection connection = new SqlConnection(_connectionString))
		{
			string sql = $"SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' AND TABLE_CATALOG = '{dbName}'  AND TABLE_SCHEMA = '{schema}';";
			result = await DBTablesGet(connection, sql);
		}
		return result;
	}

	public override async Task<List<TableFieldModel>> TableFieldsGet(string dbName, string tableName, string schema = "")
	{
		schema = "dbo";
		List<TableFieldModel> list = new List<TableFieldModel>();
		using (DbConnection connection = new SqlConnection(_connectionString))
		{
			string sql = $"\r\n                SELECT \r\n                    c.COLUMN_NAME AS ColumnName, \r\n                    c.DATA_TYPE AS DataType, \r\n                    c.IS_NULLABLE AS IsNullable, \r\n                    CASE WHEN kcu.COLUMN_NAME IS NOT NULL THEN 'PRI' ELSE '' END AS ColumnKey\r\n                FROM \r\n                    INFORMATION_SCHEMA.COLUMNS c\r\n                LEFT JOIN \r\n                    INFORMATION_SCHEMA.KEY_COLUMN_USAGE kcu\r\n                    ON c.TABLE_NAME = kcu.TABLE_NAME \r\n                    AND c.COLUMN_NAME = kcu.COLUMN_NAME \r\n                    AND kcu.TABLE_SCHEMA = c.TABLE_SCHEMA\r\n                LEFT JOIN \r\n                    INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc\r\n                    ON kcu.CONSTRAINT_NAME = tc.CONSTRAINT_NAME\r\n                    AND tc.CONSTRAINT_TYPE = 'PRIMARY KEY'\r\n                WHERE \r\n                    c.TABLE_NAME = N'{tableName}'\r\n                    AND c.TABLE_SCHEMA = '{schema}';";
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
		schema = "dbo";
		if (datas.Count != 0 && datas[0].Keys.Count != 0)
		{
			string value = string.Join(",", datas[0].Keys.Select((string a) => "[" + a + "]").ToList());
			string value2 = string.Join(",", datas[0].Keys.Select((string a) => "@" + a).ToList());
			using DbConnection connection = new SqlConnection(_connectionString);
			string sql = $"INSERT INTO [{tableName}] ({value}) VALUES ({value2});";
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
					else if (tableFieldModel.DataType.ToLower() == "datetime" || tableFieldModel.DataType.ToLower() == "datetime2")
					{
						DateTime.TryParse(data[itemKey].ToString(), out var result2);
						data[itemKey] = result2.ToString("yyyy-MM-dd HH:mm:ss");
					}
					else if (tableFieldModel.DataType.ToLower() == "smalldatetime")
					{
						DateTime.TryParse(data[itemKey].ToString(), out var result3);
						data[itemKey] = result3.ToString("yyyy-MM-dd HH:mm");
					}
				}
			}
		}
		return datas;
	}

	public override async Task<List<TableFieldModel>> TableFieldsGetBySql(string querySql, IDictionary<string, object?>? parameters = null)
	{
		using DbConnection connection = new SqlConnection(_connectionString);
		return await TableFieldsGetBySql(connection, querySql, parameters);
	}

	public override async Task<IEnumerable<IDictionary<string, object?>>> QueryData(string querySql, IDictionary<string, object?> parameters)
	{
		using DbConnection connection = new SqlConnection(_connectionString);
		return await QueryData(connection, querySql, parameters);
	}

	public override async Task<object> ExecuteReader(string querySql, IDictionary<string, object?> parameters, Func<IDataReader, object> func)
	{
		using DbConnection connection = new SqlConnection(_connectionString);
		return await ExecuteReader(connection, querySql, parameters, func);
	}
}
