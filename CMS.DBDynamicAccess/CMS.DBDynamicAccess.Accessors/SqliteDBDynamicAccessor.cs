using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using CMS.DBDynamicAccess.Abstractions.Helpers;
using CMS.DBDynamicAccess.Abstractions.Models;
using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using MySqlConnector;

namespace CMS.DBDynamicAccess.Accessors;

public class SqliteDBDynamicAccessor : DBDynamicAccessor
{
	public class ColumnInfo
	{
		public int cid { get; set; }

		public string name { get; set; } = string.Empty;

		public string type { get; set; } = string.Empty;

		public int notnull { get; set; }

		public string dflt_value { get; set; } = string.Empty;

		public int pk { get; set; }
	}

	public SqliteDBDynamicAccessor(ILogger<DBDynamicAccessor> logger, DynamicDbContext dbContext, DynamicAccessDatabaseType databaseType, string connectionString)
		: base(logger, dbContext, databaseType, connectionString)
	{
	}

	public override async Task<bool> CheckDatabaseExists(string dbName)
	{
		try
		{
			using MySqlConnection connection = new MySqlConnection(_connectionString);
			string sql = "SELECT name FROM sqlite_master WHERE type='table' AND name='" + dbName + "'";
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
		using DbConnection connection = new SqliteConnection(_connectionString);
		await connection.OpenAsync();
		string text = ComputeMD5Hash(businessIdentification);
		string viewName = "cms_" + text;
		return await ViewCreate(connection, businessIdentification, sql, viewName);
	}

	public override async Task<List<string>> DBTablesGet(string dbName, string schema = "")
	{
		List<string> result = new List<string>();
		using (DbConnection connection = new SqliteConnection(_connectionString))
		{
			string sql = "SELECT name FROM sqlite_master WHERE type = 'table';";
			result = await DBTablesGet(connection, sql);
		}
		return result;
	}

	public override async Task<List<TableFieldModel>> TableFieldsGet(string dbName, string tableName, string schema = "")
	{
		List<TableFieldModel> tableFieldModels = new List<TableFieldModel>();
		using (DbConnection connection = new SqliteConnection(_connectionString))
		{
			string sql = "PRAGMA table_info(" + tableName + ");";
			try
			{
				_ = 1;
				try
				{
					await connection.OpenAsync();
					foreach (ColumnInfo item in await connection.QueryAsync<ColumnInfo>(sql))
					{
						TableFieldModel tableFieldModel = new TableFieldModel();
						tableFieldModel.TableName = dbName;
						tableFieldModel.ColumnName = item.name;
						tableFieldModel.DataType = item.type;
						tableFieldModel.IsPrimaryKey = item.pk == 1;
						tableFieldModel.ClrType = DbTypeConverter.GetClrType(tableFieldModel.DataType, DatabaseType);
						tableFieldModels.Add(tableFieldModel);
					}
				}
				catch (Exception ex)
				{
					_logger.LogError("动态访问器获取表字段信息失败，详细信息：" + ex.ToString());
				}
			}
			finally
			{
				await connection.CloseAsync();
			}
		}
		return tableFieldModels;
	}

	public override async Task BatchInsert(string tableName, List<IDictionary<string, object?>> datas, string schema = "")
	{
		if (datas.Count != 0 && datas[0].Keys.Count != 0)
		{
			string value = string.Join(",", datas[0].Keys.Select((string a) => "`" + a + "`").ToList());
			string value2 = string.Join(",", datas[0].Keys.Select((string a) => "@" + a).ToList());
			using DbConnection connection = new SqliteConnection(_connectionString);
			string sql = $"INSERT INTO `{tableName}` ({value}) VALUES ({value2});";
			await BatchInsert(connection, sql, datas);
		}
	}

	public override async Task<List<IDictionary<string, object>>> DataAdaptConvert(List<TableFieldModel> fields, List<IDictionary<string, object>> datas)
	{
		await Task.CompletedTask;
		foreach (IDictionary<string, object> data in datas)
		{
			foreach (string itemKey in data.Keys)
			{
				TableFieldModel tableFieldModel = fields.FirstOrDefault((TableFieldModel a) => a.ColumnName == itemKey);
				if (tableFieldModel != null)
				{
					if (tableFieldModel.DataType.ToLower() == "date")
					{
						data[itemKey] = ((DateTime)data[itemKey]).ToString("yyyy-MM-dd");
					}
					else if (tableFieldModel.DataType.ToLower() == "datetime")
					{
						data[itemKey] = ((DateTime)data[itemKey]).ToString("yyyy-MM-dd HH:mm:ss");
					}
				}
			}
		}
		return datas;
	}

	public override async Task<List<TableFieldModel>> TableFieldsGetBySql(string querySql, IDictionary<string, object?>? parameters = null)
	{
		using DbConnection connection = new SqliteConnection(_connectionString);
		return await TableFieldsGetBySql(connection, querySql, parameters);
	}

	public override async Task<IEnumerable<IDictionary<string, object?>>> QueryData(string querySql, IDictionary<string, object?> parameters)
	{
		using DbConnection connection = new SqliteConnection(_connectionString);
		return await QueryData(connection, querySql, parameters);
	}

	public override async Task<object> ExecuteReader(string querySql, IDictionary<string, object?> parameters, Func<IDataReader, object> func)
	{
		using DbConnection connection = new SqliteConnection(_connectionString);
		return await ExecuteReader(connection, querySql, parameters, func);
	}
}
