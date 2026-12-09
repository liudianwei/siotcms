using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using CMS.DBDynamicAccess.Abstractions;
using CMS.DBDynamicAccess.Abstractions.Helpers;
using CMS.DBDynamicAccess.Abstractions.Models;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CMS.DBDynamicAccess.Accessors;

public abstract class DBDynamicAccessor : IDBDynamicAccessor, IDisposable
{
	protected ILogger _logger;

	protected DynamicDbContext _dbContext;

	protected Dictionary<string, Type> _dynamicEntityTypeDic = new Dictionary<string, Type>();

	protected Dictionary<string, IQueryable<object>> _dbSetDic = new Dictionary<string, IQueryable<object>>();

	protected string _connectionString = string.Empty;

	public DynamicAccessDatabaseType DatabaseType { get; set; }

	public DBDynamicAccessor(ILogger<DBDynamicAccessor> logger, DynamicDbContext dbContext, DynamicAccessDatabaseType databaseType, string connectionString)
	{
		_logger = logger;
		_dbContext = dbContext;
		DatabaseType = databaseType;
		_connectionString = connectionString;
	}

	public abstract Task<bool> CheckDatabaseExists(string dbName);

	public abstract Task<string> ViewCreate(string businessIdentification, string sql);

	public async Task<string> ViewCreate(DbConnection connection, string businessIdentification, string sql, string viewName)
	{
		try
		{
			string sql2 = "CREATE VIEW " + viewName + " AS " + sql;
			await connection.ExecuteAsync(sql2);
		}
		catch (Exception ex)
		{
			_logger.LogError("动态访问器创建视图失败，详细信息：" + ex.ToString());
			throw;
		}
		finally
		{
			await connection.CloseAsync();
		}
		return viewName;
	}

	public virtual async Task DBSetsAdd(List<DBSetsAddModel> entitySets)
	{
		await Task.CompletedTask;
		new List<Type>();
		foreach (DBSetsAddModel entitySet in entitySets)
		{
			string key = GetDynamicEntityNamespace(entitySet.BusinessIdentification) + "." + entitySet.EntityClassName;
			Type dynamicEntityType = GetDynamicEntityType(entitySet);
			_dynamicEntityTypeDic.Add(key, dynamicEntityType);
			_dbContext.AddDynamicType(dynamicEntityType, entitySet.PrimaryKey);
		}
		foreach (KeyValuePair<string, Type> item in _dynamicEntityTypeDic)
		{
			try
			{
				object obj = typeof(DbContext).GetMethod("Set", new Type[1] { typeof(string) }).MakeGenericMethod(item.Value).Invoke(_dbContext, new object[1]);
				if (!_dbSetDic.ContainsKey(item.Key))
				{
					_dbSetDic.TryAdd(item.Key, (IQueryable<object>)obj);
				}
			}
			catch (Exception ex)
			{
				_logger.LogError("动态添加模型出现异常，详细信息：" + ex.Message);
				throw;
			}
		}
	}

	public virtual async Task AddRange(params object[] entities)
	{
		_dbContext.AddRange(entities);
		await _dbContext.SaveChangesAsync();
	}

	public abstract Task BatchInsert(string tableName, List<IDictionary<string, object?>> datas, string schema = "");

	protected async Task BatchInsert(DbConnection connection, string sql, List<IDictionary<string, object?>> datas)
	{
		try
		{
			await connection.OpenAsync();
			connection.Execute(sql, datas);
		}
		catch (Exception ex)
		{
			_logger.LogError("动态访问器插入数据失败，详细信息：" + ex.ToString());
			throw;
		}
		finally
		{
			await connection.CloseAsync();
		}
	}

	public virtual async Task UpdateRange(params object[] entities)
	{
		_dbContext.UpdateRange(entities);
		await _dbContext.SaveChangesAsync();
	}

	public virtual async Task RemoveRange(params object[] entities)
	{
		_dbContext.RemoveRange(entities);
		await _dbContext.SaveChangesAsync();
	}

	public abstract Task<List<TableFieldModel>> TableFieldsGetBySql(string querySql, IDictionary<string, object?>? parameters = null);

	protected async Task<List<TableFieldModel>> TableFieldsGetBySql(DbConnection connection, string querySql, IDictionary<string, object?>? parameters = null)
	{
		List<TableFieldModel> result = new List<TableFieldModel>();
		try
		{
			await connection.OpenAsync();
			using DbCommand dbCommand = connection.CreateCommand();
			dbCommand.CommandText = querySql;
			if (parameters != null)
			{
				foreach (KeyValuePair<string, object> parameter in parameters)
				{
					DbParameter dbParameter = dbCommand.CreateParameter();
					dbParameter.ParameterName = parameter.Key;
					dbParameter.Value = parameter.Value;
					dbCommand.Parameters.Add(dbParameter);
				}
			}
			using DbDataReader dbDataReader = dbCommand.ExecuteReader();
			foreach (DataRow row in dbDataReader.GetSchemaTable().Rows)
			{
				TableFieldModel item = new TableFieldModel
				{
					ColumnName = row["ColumnName"].ToString(),
					DataType = ProviderTypeToDbTypeConverter.GetDbType(row["ProviderType"].ToString(), DatabaseType),
					IsNullable = row["AllowDBNull"].ToString(),
					TableName = row["BaseTableName"].ToString()
				};
				result.Add(item);
			}
		}
		catch (Exception ex)
		{
			_logger.LogError("根据sql获取字段信息失败，sql语句：" + querySql + ";详细信息：" + ex.ToString());
			throw;
		}
		finally
		{
			await connection.CloseAsync();
		}
		return result;
	}

	public abstract Task<IEnumerable<IDictionary<string, object?>>> QueryData(string querySql, IDictionary<string, object?> parameters);

	protected async Task<IEnumerable<IDictionary<string, object?>>> QueryData(DbConnection connection, string querySql, IDictionary<string, object?> parameters)
	{
		IEnumerable<IDictionary<string, object?>> result;
		try
		{
			_ = 1;
			try
			{
				await connection.OpenAsync();
				DynamicParameters param = new DynamicParameters(parameters);
				IEnumerable<object> enumerable = await connection.QueryAsync(querySql, param);
				List<IDictionary<string, object>> list = new List<IDictionary<string, object>>();
				foreach (object item in enumerable)
				{
					list.Add(item as IDictionary<string, object>);
				}
				result = list;
			}
			catch (Exception ex)
			{
				_logger.LogError("根据sql查询数据失败，sql语句：" + querySql + ";详细信息：" + ex.ToString());
				throw;
			}
		}
		finally
		{
			await connection.CloseAsync();
		}
		return result;
	}

	public abstract Task<object> ExecuteReader(string querySql, IDictionary<string, object?> parameters, Func<IDataReader, object> func);

	public async Task<object> ExecuteReader(DbConnection connection, string querySql, IDictionary<string, object?> parameters, Func<IDataReader, object> func)
	{
		object result2;
		try
		{
			await connection.OpenAsync();
			DynamicParameters param = new DynamicParameters(parameters);
			DbDataReader dbDataReader = await connection.ExecuteReaderAsync(querySql, param);
			object result = func(dbDataReader);
			await dbDataReader.CloseAsync();
			result2 = result;
		}
		finally
		{
			await connection.CloseAsync();
		}
		return result2;
	}

	public virtual async Task<IQueryable<object>> DbSetGet(string businessIdentification, string entityClassName)
	{
		await Task.CompletedTask;
		string key = GetDynamicEntityNamespace(businessIdentification) + "." + entityClassName;
		return _dbSetDic[key];
	}

	public virtual async Task<Type?> DbSetTypeGet(string businessIdentification, string entityClassName)
	{
		await Task.CompletedTask;
		string key = GetDynamicEntityNamespace(businessIdentification) + "." + entityClassName;
		_dynamicEntityTypeDic.TryGetValue(key, out Type value);
		return value;
	}

	public abstract Task<List<string>> DBTablesGet(string dbName, string schema = "");

	public abstract Task<List<TableFieldModel>> TableFieldsGet(string dbName, string tableName, string schema = "");

	protected virtual async Task<List<string>> DBTablesGet(DbConnection connection, string sql)
	{
		List<string> tableNames = new List<string>();
		try
		{
			_ = 1;
			try
			{
				await connection.OpenAsync();
				tableNames = (await connection.QueryAsync<string>(sql)).ToList();
			}
			catch (Exception ex)
			{
				_logger.LogError("动态访问器获取数据表名称列表失败，详细信息：" + ex.ToString());
				throw;
			}
		}
		finally
		{
			await connection.CloseAsync();
		}
		return tableNames;
	}

	protected virtual async Task<List<TableFieldModel>> TableFieldsGet(DbConnection connection, string sql)
	{
		List<TableFieldModel> tableFields = new List<TableFieldModel>();
		try
		{
			_ = 1;
			try
			{
				await connection.OpenAsync();
				tableFields = (await connection.QueryAsync<TableFieldModel>(sql)).ToList();
			}
			catch (Exception ex)
			{
				_logger.LogError("动态访问器获取表字段信息失败，详细信息：" + ex.ToString());
				throw;
			}
		}
		finally
		{
			await connection.CloseAsync();
		}
		return tableFields;
	}

	public abstract Task<List<IDictionary<string, object?>>> DataAdaptConvert(List<TableFieldModel> fields, List<IDictionary<string, object?>> datas);

	public void Dispose()
	{
		_dbContext.Dispose();
	}

	private string GetDynamicEntityNamespace(string businessIdentification)
	{
		string text = ComputeMD5Hash(businessIdentification);
		return Assembly.GetExecutingAssembly().GetName().Name + ".Bll" + text;
	}

	private Type GetDynamicEntityType(DBSetsAddModel dbSetsAddModel)
	{
		string typeName = GetDynamicEntityNamespace(dbSetsAddModel.BusinessIdentification) + "." + dbSetsAddModel.EntityClassName;
		if (DynamicTypeBuilder.IsTypeExists(typeName))
		{
			return Type.GetType(typeName);
		}
		return DynamicTypeBuilder.CreateType(typeName, dbSetsAddModel.EntityProperties, dbSetsAddModel.AttributeBuilders);
	}

	private string ToDbType(string clrType)
	{
		string empty = string.Empty;
		switch (clrType)
		{
		case "System.String":
			return "varchar";
		case "System.UInt64":
		case "System.Int32":
			return "int";
		case "System.Int64":
			return "bigint";
		case "System.Decimal":
			return "decimal";
		case "System.Single":
			return "float";
		case "System.Double":
			return "double";
		case "System.DateTime":
		case "System.TimeSpan":
			return "datetime";
		case "System.Boolean":
			return "bit";
		default:
			return "varchar";
		}
	}

	protected string ComputeMD5Hash(string input)
	{
		using MD5 mD = MD5.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		byte[] array = mD.ComputeHash(bytes);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}
}
