using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using Ao.Lang.Runtime;
using CMS.Supervisor.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MySqlConnector;
using Npgsql;

namespace CMS.Supervisor.Utils;

public static class CheckHelper
{
	public static bool PortInUse(int port)
	{
		bool result = false;
		IPEndPoint[] activeTcpListeners = IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners();
		for (int i = 0; i < activeTcpListeners.Length; i++)
		{
			if (activeTcpListeners[i].Port == port)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool TestDbConnect(IConfiguration configuration, ServerDatabaseConfig config, ILogger? logger = null)
	{
		DbConnection dbConnection = null;
		try
		{
			dbConnection = GetConnection(configuration, config);
			dbConnection.Open();
			dbConnection.Close();
			dbConnection.Dispose();
		}
		catch (Exception exception)
		{
			logger?.LogError(exception, "Test database connection failed: " + dbConnection?.ConnectionString);
			return false;
		}
		return true;
	}

	public static bool CheckDbVersion(IConfiguration configuration, ServerDatabaseConfig config, ILogger? logger, out string error)
	{
		error = string.Empty;
		string text = string.Empty;
		string text2 = config.Type switch
		{
			ServerDatabaseType.MySQL => "SELECT VERSION()", 
			ServerDatabaseType.SQLServer => "SELECT SERVERPROPERTY('ProductVersion')", 
			ServerDatabaseType.PostgreSQL => "SELECT setting FROM pg_settings WHERE name = 'server_version'", 
			_ => throw new NotSupportedException(config.Type.ToString()), 
		};
		using (DbConnection dbConnection = GetConnection(configuration, config))
		{
			dbConnection.Open();
			using DbCommand dbCommand = dbConnection.CreateCommand();
			dbCommand.CommandText = text2;
			using DbDataReader dbDataReader = dbCommand.ExecuteReader();
			if (dbDataReader.Read())
			{
				text = dbDataReader.GetString(0);
			}
		}
		logger?.LogInformation("数据库版本检查：执行语句：" + text2 + " 结果：" + text);
		bool flag = false;
		switch (config.Type)
		{
		case ServerDatabaseType.MySQL:
			flag = CompareVersion(text, "8.0.32") >= 0;
			break;
		case ServerDatabaseType.SQLServer:
			flag = CompareVersion(text, "13.0.0.0") >= 0;
			break;
		case ServerDatabaseType.PostgreSQL:
			flag = CompareVersion(text, "16.0") >= 0;
			break;
		}
		if (!flag)
		{
			error = LanguageManager.Instance.Root["Server:Message:DbVerionInvalid", new object[1] { LanguageManager.Instance.Root[$"Server:Database:ServerDatabaseType:{config.Type}", Array.Empty<object>()] }];
		}
		return flag;
	}

	public static DbConnection GetConnection(IConfiguration configuration, ServerDatabaseConfig config)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		string connectionString = GetConnectionString(configuration, config);
		return config.Type switch
		{
			ServerDatabaseType.MySQL => (DbConnection)new MySqlConnection(connectionString), 
			ServerDatabaseType.SQLServer => (DbConnection)new SqlConnection(connectionString), 
			ServerDatabaseType.PostgreSQL => (DbConnection)new NpgsqlConnection(connectionString), 
			_ => throw new NotSupportedException(config.Type.ToString()), 
		};
	}

	public static string GetConnectionString(IConfiguration configuration, ServerDatabaseConfig config)
	{
		return GetConnectionStringTemplate(configuration, config.Type).Replace("{server}", config.Host).Replace("{port}", config.Port.ToString()).Replace("{user}", config.User)
			.Replace("{password}", config.Password);
	}

	public static string GetConnectionStringTemplate(IConfiguration configuration, ServerDatabaseType databaseType)
	{
		Dictionary<string, string> dictionary = configuration.GetSection("ConnectionStringTemplate").Get<Dictionary<string, string>>();
		if (dictionary == null || !dictionary.ContainsKey(databaseType.ToString()))
		{
			throw new Exception($"ConnectionStringTemplate not found for {databaseType}");
		}
		return dictionary[databaseType.ToString()];
	}

	public static bool CheckFreeSpaceIsEnough(long availableFreeSpaceLimit)
	{
		return FileUtilHelper.AvailableFreeSpace(AppConsts.DataFolderPath) > availableFreeSpaceLimit;
	}

	public static int CompareVersion(string version1, string version2)
	{
		List<int> list = (from part in version1.Split('.')
			select int.Parse(part)).ToList();
		List<int> list2 = (from part in version2.Split('.')
			select int.Parse(part)).ToList();
		int num = Math.Max(list.Count, list2.Count);
		for (int num2 = 0; num2 < num; num2++)
		{
			int num3 = ((num2 < list.Count) ? list[num2] : 0);
			int num4 = ((num2 < list2.Count) ? list2[num2] : 0);
			if (num3 > num4)
			{
				return 1;
			}
			if (num3 < num4)
			{
				return -1;
			}
		}
		return 0;
	}
}
