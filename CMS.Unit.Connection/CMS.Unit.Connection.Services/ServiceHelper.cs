using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using CMS.DBDynamicAccess.Abstractions.Models;
using CMS.DataPersistence;
using CMS.DataPersistence.Data;
using CMS.Project.Abstractions;
using CMS.Unit.Connection.Models;
using CMS.Unit.Connection.Models.Entities;
using CMS.Unit.Connection.Models.Enums;
using DatabaseSchemaReader.DataSchema;

namespace CMS.Unit.Connection.Services;

public static class ServiceHelper
{
	public static string BusinessIdentificationGet(DBConnectionItem dbConnectionItem)
	{
		return dbConnectionItem.Id + dbConnectionItem.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss");
	}

	public static DBDynamicAccessorOptions CreateDynamicAccessorOptions(ConnectionItem connectionItem, IProjectConnectionStringProvider projectConnectionStringProvider, IDataRuntimeConfig dataRuntimeConfig, IProjectAccessor projectAccessor)
	{
		DBDynamicAccessorOptions dBDynamicAccessorOptions = new DBDynamicAccessorOptions
		{
			Ip = connectionItem.Server,
			Port = connectionItem.Port.GetValueOrDefault(),
			UserName = connectionItem.UserName,
			Password = connectionItem.Password,
			DbName = connectionItem.Database,
			DbPath = connectionItem.DatabasePath
		};
		string databaseName = BuiltinDatabaseHelper.GetDatabaseName(connectionItem.Name);
		if (string.IsNullOrEmpty(databaseName))
		{
			return dBDynamicAccessorOptions;
		}
		(string, int, string, string, string, DatabaseType, string) runtimeDbconfig = GetRuntimeDbconfig(projectConnectionStringProvider, dataRuntimeConfig, databaseName);
		string dbName = projectAccessor.GetProjectAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
			.GetResult()
			.Info.Id + "_" + databaseName;
		dBDynamicAccessorOptions.DbName = dbName;
		dBDynamicAccessorOptions.DatabaseType = DatabaseTypeConvert(runtimeDbconfig.Item6);
		(dBDynamicAccessorOptions.Ip, dBDynamicAccessorOptions.Port, dBDynamicAccessorOptions.UserName, dBDynamicAccessorOptions.Password, dBDynamicAccessorOptions.DbPath, _, _) = runtimeDbconfig;
		return dBDynamicAccessorOptions;
	}

	public static void FixDatabaseType(ConnectionItem connectionItem, IProjectConnectionStringProvider projectConnectionStringProvider, IDataRuntimeConfig dataRuntimeConfig)
	{
		string databaseName = BuiltinDatabaseHelper.GetDatabaseName(connectionItem.Name);
		if (!string.IsNullOrEmpty(databaseName))
		{
			connectionItem.DatabaseType = GetRuntimeDbconfig(projectConnectionStringProvider, dataRuntimeConfig, databaseName).databaseType;
		}
	}

	public static (string IP, int Port, string UserName, string Password, string DatabasePath, DatabaseType databaseType, string Database) GetRuntimeDbconfig(IProjectConnectionStringProvider projectConnectionStringProvider, IDataRuntimeConfig dataRuntimeConfig, string dbTag)
	{
		(string, int, string, string, string, DatabaseType, string) result = ("", 0, "", "", "", DatabaseType.None, "");
		string text = projectConnectionStringProvider.CreateConnectionString(dbTag);
		switch (KnowsDbCode.GetSqlType(dataRuntimeConfig.GetCurrentProvider().Name))
		{
		case SqlType.MySql:
		{
			result.Item1 = ExtractValue(text, "Server");
			int.TryParse(ExtractValue(text, "Port"), out var result3);
			result.Item2 = result3;
			result.Item3 = ExtractValue(text, "User Id");
			if (string.IsNullOrEmpty(result.Item3))
			{
				result.Item3 = ExtractValue(text, "User");
			}
			result.Item4 = ExtractValue(text, "Password");
			result.Item6 = DatabaseType.MySQL;
			result.Item7 = ExtractValue(text, "Database");
			break;
		}
		case SqlType.SQLite:
			result.Item5 = text;
			result.Item6 = DatabaseType.Sqlite;
			break;
		case SqlType.PostgreSql:
		{
			result.Item1 = ExtractValue(text, "Host");
			int.TryParse(ExtractValue(text, "Port"), out var result4);
			result.Item2 = result4;
			result.Item4 = ExtractValue(text, "Password");
			result.Item3 = ExtractValue(text, "Username");
			if (string.IsNullOrEmpty(result.Item3))
			{
				result.Item3 = ExtractValue(text, "User Id");
			}
			result.Item6 = DatabaseType.PostgreSql;
			result.Item7 = ExtractValue(text, "Database");
			break;
		}
		case SqlType.SqlServer:
		{
			result.Item3 = ExtractValue(text, "User Id");
			if (string.IsNullOrEmpty(result.Item3))
			{
				result.Item3 = ExtractValue(text, "Username");
			}
			if (string.IsNullOrEmpty(result.Item3))
			{
				result.Item3 = ExtractValue(text, "User");
			}
			result.Item4 = ExtractValue(text, "Password");
			result.Item7 = ExtractValue(text, "Database");
			string text2 = ExtractValue(text, "Data Source");
			if (string.IsNullOrEmpty(text2))
			{
				text2 = ExtractValue(text, "Server");
			}
			if (!string.IsNullOrEmpty(text2))
			{
				string[] array = text2.Split(',');
				if (array.Length == 2)
				{
					result.Item1 = array[0];
					int.TryParse(array[1], out var result2);
					result.Item2 = result2;
				}
				else
				{
					result.Item1 = text2;
					result.Item2 = 1433;
				}
			}
			result.Item6 = DatabaseType.SqlServer;
			break;
		}
		}
		return result;
	}

	public static string ExtractValue(string connectionString, string key)
	{
		string pattern = key + "=([^;]+)";
		Match match = Regex.Match(connectionString, pattern);
		if (match.Success)
		{
			return match.Groups[1].Value;
		}
		pattern = key.ToLower() + "=([^;]+)";
		match = Regex.Match(connectionString, pattern);
		if (match.Success)
		{
			return match.Groups[1].Value;
		}
		return null;
	}

	private static DynamicAccessDatabaseType DatabaseTypeConvert(DatabaseType databaseType)
	{
		return databaseType switch
		{
			DatabaseType.MySQL => DynamicAccessDatabaseType.MySQL, 
			DatabaseType.Sqlite => DynamicAccessDatabaseType.Sqlite, 
			DatabaseType.SqlServer => DynamicAccessDatabaseType.SqlServer, 
			DatabaseType.PostgreSql => DynamicAccessDatabaseType.PostgreSql, 
			_ => throw new Exception("暂不支持传入格式的数据库"), 
		};
	}

	public static Dictionary<string, CustomAttributeBuilder> ResolveAttributes(List<DBTableField> fields)
	{
		Dictionary<string, CustomAttributeBuilder> dictionary = new Dictionary<string, CustomAttributeBuilder>();
		foreach (DBTableField field in fields)
		{
			if (field.FieldType == "json" || field.FieldType == "jsonb")
			{
				CustomAttributeBuilder value = CreateColumnAttributeBuilder();
				dictionary.Add(field.FieldName, value);
			}
			else if (field.FieldType == "xml")
			{
				CustomAttributeBuilder value2 = CreateColumnAttributeBuilder("xml");
				dictionary.Add(field.FieldName, value2);
			}
		}
		return dictionary;
	}

	private static CustomAttributeBuilder CreateColumnAttributeBuilder(string typeName = "json")
	{
		ConstructorInfo? constructor = typeof(ColumnAttribute).GetConstructor(new Type[0]);
		PropertyInfo property = typeof(ColumnAttribute).GetProperty("TypeName");
		return new CustomAttributeBuilder(constructor, new object[0], new PropertyInfo[1] { property }, new object[1] { typeName });
	}
}
