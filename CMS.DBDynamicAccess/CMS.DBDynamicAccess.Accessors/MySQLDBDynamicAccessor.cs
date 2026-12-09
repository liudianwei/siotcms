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
using MySqlConnector;

namespace CMS.DBDynamicAccess.Accessors;

public class MySQLDBDynamicAccessor : DBDynamicAccessor
{
	public MySQLDBDynamicAccessor(ILogger<DBDynamicAccessor> logger, DynamicDbContext dbContext, DynamicAccessDatabaseType databaseType, string connectionString)
		: base(logger, dbContext, databaseType, connectionString)
	{
	}

	public override async Task<bool> CheckDatabaseExists(string dbName)
	{
		try
		{
			using MySqlConnection connection = new MySqlConnection(_connectionString);
			string sql = "SELECT SCHEMA_NAME FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME ='" + dbName + "'";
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
		using DbConnection connection = new MySqlConnection(_connectionString);
		await connection.OpenAsync();
		string text = ComputeMD5Hash(businessIdentification);
		string text2 = "cms_" + text;
		connection.Execute("DROP VIEW IF EXISTS " + text2);
		return await ViewCreate(connection, businessIdentification, sql, text2);
	}

	public override async Task<List<string>> DBTablesGet(string dbName, string schema = "")
	{
		List<string> result = new List<string>();
		using (DbConnection connection = new MySqlConnection(_connectionString))
		{
			string sql = "SELECT table_name FROM information_schema.tables WHERE table_schema = '" + dbName + "'";
			result = await DBTablesGet(connection, sql);
		}
		return result;
	}

	public override async Task<List<TableFieldModel>> TableFieldsGet(string dbName, string tableName, string schema = "")
	{
		List<TableFieldModel> list = new List<TableFieldModel>();
		using (DbConnection connection = new MySqlConnection(_connectionString))
		{
			string sql = $"\r\n                SELECT \r\n                    column_name AS ColumnName, \r\n                    data_type AS DataType, \r\n                    is_nullable AS IsNullable,\r\n                    column_key AS ColumnKey\r\n                FROM information_schema.columns \r\n                WHERE table_schema = '{dbName}' AND table_name = '{tableName}'";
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
		if (datas.Count != 0 && datas[0].Keys.Count != 0)
		{
			string value = string.Join(",", datas[0].Keys.Select((string a) => "`" + a + "`").ToList());
			string value2 = string.Join(",", datas[0].Keys.Select((string a) => "@" + a).ToList());
			using DbConnection connection = new MySqlConnection(_connectionString);
			string sql = $"INSERT INTO `{tableName}` ({value}) VALUES ({value2});";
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
					object value;
					if (tableFieldModel.DataType.ToLower() == "date")
					{
						DateTime.TryParse(data[itemKey].ToString(), out var result);
						data[itemKey] = result.ToString("yyyy-MM-dd");
					}
					else if (tableFieldModel.DataType.ToLower() == "datetime" || tableFieldModel.DataType.ToLower() == "timestamp")
					{
						DateTime.TryParse(data[itemKey].ToString(), out var result2);
						data[itemKey] = result2.ToString("yyyy-MM-dd HH:mm:ss");
					}
					else if ((tableFieldModel.DataType.ToLower() == "float" || tableFieldModel.DataType.ToLower() == "double" || tableFieldModel.DataType.ToLower() == "decimal") && data.TryGetValue(itemKey, out value) && value != null)
					{
						data[itemKey] = Convert.ToDecimal(value.ToString()).ToString("0.####");
					}
				}
			}
		}
		return datas;
	}

	public override async Task<List<TableFieldModel>> TableFieldsGetBySql(string querySql, IDictionary<string, object?>? parameters = null)
	{
		using DbConnection connection = new MySqlConnection(_connectionString);
		return await TableFieldsGetBySql(connection, querySql, parameters);
	}

	public override async Task<IEnumerable<IDictionary<string, object?>>> QueryData(string querySql, IDictionary<string, object?> parameters)
	{
		using DbConnection connection = new MySqlConnection(_connectionString);
		return await QueryData(connection, querySql, parameters);
	}

	public override async Task<object> ExecuteReader(string querySql, IDictionary<string, object?> parameters, Func<IDataReader, object> func)
	{
		DbConnection connection = new MySqlConnection(_connectionString);
		return await ExecuteReader(connection, querySql, parameters, func);
	}
}
