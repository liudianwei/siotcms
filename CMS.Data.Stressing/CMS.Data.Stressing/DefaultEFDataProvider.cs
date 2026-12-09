using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using CMS.DataPersistence.Data;
using CMS.Project;

namespace CMS.Data.Stressing;

public class DefaultEFDataProvider : IEFDataProvider, IDisposable
{
	public string DatabaseTail { get; }

	public string EFMigrationTableName { get; }

	public IDataRuntimeConfig Config { get; }

	public string ProviderName { get; }

	public DefaultEFDataProvider(string providerName, string databaseTail, string eFMigrationTableName, IDataRuntimeConfig config)
	{
		EFMigrationTableName = eFMigrationTableName;
		Config = config;
		ProviderName = providerName;
		DatabaseTail = databaseTail;
	}

	public void Dispose()
	{
	}

	public IList<EFMigrationItem> GetMigrationItems(ProjectInfo projectInfo)
	{
		string dbName = Config.CreateConnectionString(projectInfo.Id + DatabaseTail);
		using DbConnection dbConnection = Config.GetDbConnection(dbName);
		dbConnection.Open();
		string commandText = "SELECT * FROM " + Config.GetMethodWrapper().Quto(EFMigrationTableName);
		using DbCommand dbCommand = dbConnection.CreateCommand();
		dbCommand.CommandText = commandText;
		using DbDataReader dbDataReader = dbCommand.ExecuteReader();
		List<EFMigrationItem> list = new List<EFMigrationItem>();
		while (dbDataReader.Read())
		{
			list.Add(new EFMigrationItem(dbDataReader.GetString(0), dbDataReader.GetString(1)));
		}
		return list;
	}

	public void Restore(ProjectInfo projectInfo, IList<EFMigrationItem> items)
	{
		if (items.Count == 0)
		{
			return;
		}
		string dbName = Config.CreateConnectionString(projectInfo.Id + DatabaseTail);
		using DbConnection dbConnection = Config.GetDbConnection(dbName);
		dbConnection.Open();
		using DbTransaction dbTransaction = dbConnection.BeginTransaction();
		using (DbCommand dbCommand = dbConnection.CreateCommand())
		{
			dbCommand.CommandText = "DELETE FROM " + Config.GetMethodWrapper().Quto(EFMigrationTableName);
			dbCommand.Transaction = dbTransaction;
			dbCommand.ExecuteNonQuery();
		}
		string commandText = "INSERT INTO " + Config.GetMethodWrapper().Quto(EFMigrationTableName) + " VALUES " + string.Join(",", items.Select((EFMigrationItem x) => $"('{x.MigrationId}','{x.ProductVersion}')"));
		using (DbCommand dbCommand2 = dbConnection.CreateCommand())
		{
			dbCommand2.CommandText = commandText;
			dbCommand2.Transaction = dbTransaction;
			dbCommand2.ExecuteNonQuery();
		}
		dbTransaction.Commit();
	}
}
