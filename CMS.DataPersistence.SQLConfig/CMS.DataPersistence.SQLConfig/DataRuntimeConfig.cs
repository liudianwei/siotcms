using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Ao.Stock;
using CMS.DataPersistence.Data;

namespace CMS.DataPersistence.SQLConfig;

public class DataRuntimeConfig : StockEnvironment, IDataRuntimeConfig, IStockEnvironment, IEnumerable<IStockIntangible>, IEnumerable
{
	public string SqliteFolder { get; }

	public string SqliteFullPath { get; }

	public string DatabaseVersion { get; }

	public string OriginConnectionString { get; }

	public DataRuntimeConfig(string originConnectionString, string sqliteFolder, string databaseVersion)
	{
		OriginConnectionString = originConnectionString;
		SqliteFolder = sqliteFolder;
		DatabaseVersion = databaseVersion;
		if (OperatingSystem.IsWindows() ? Path.IsPathFullyQualified(sqliteFolder) : Path.IsPathRooted(sqliteFolder))
		{
			SqliteFullPath = sqliteFolder;
		}
		else
		{
			SqliteFullPath = Path.Combine(AppContext.BaseDirectory, sqliteFolder);
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(SqliteFullPath);
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create();
		}
	}

	public IDataSourceProvider? GetCurrentProvider()
	{
		if (CurrentIntangible == null)
		{
			return null;
		}
		return new DataSourceProviderProxy(CurrentIntangible, this);
	}

	public string? CreateConnectionString(string database)
	{
		IDataSourceProvider currentProvider = GetCurrentProvider();
		if (currentProvider == null)
		{
			return null;
		}
		string name = currentProvider.Name;
		string text = EnsureEndSplit(OriginConnectionString);
		if (!string.IsNullOrEmpty(database))
		{
			if (KnowsDbCode.IsSqlServer(name))
			{
				return text + "Initial Catalog=" + database;
			}
			if (KnowsDbCode.IsSqlite(name))
			{
				return text + "Data Source=" + Path.Combine(SqliteFullPath, database);
			}
			if (KnowsDbCode.IsMariaDB(name) || KnowsDbCode.IsMysql(name) || KnowsDbCode.IsPostgreSql(name))
			{
				return text + "database=" + database;
			}
			if (KnowsDbCode.IsOracle(name))
			{
				return text + "Source=" + database;
			}
		}
		return text;
	}

	private static string EnsureEndSplit(string input)
	{
		if (input.EndsWith(';'))
		{
			return input;
		}
		return input + ";";
	}
}
