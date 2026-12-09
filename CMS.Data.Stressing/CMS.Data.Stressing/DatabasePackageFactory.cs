using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using CMS.DataPersistence.Data;
using DatabaseSchemaReader;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Data.Stressing;

public class DatabasePackageFactory : DataStore, IBackupPackageFactory
{
	public DataTypes Types { get; }

	public string DatabaseTail { get; }

	public DataStore DataStore => this;

	public IServiceProvider Provider { get; }

	public Func<string, BackupMode> BackupModeSelector { get; set; }

	public DatabasePackageFactory(string id, string name, DataTypes types, string databaseTail, IServiceProvider provider)
		: base(id, name)
	{
		Types = types;
		DatabaseTail = databaseTail;
		Provider = provider;
	}

	public DataPackage CreateDataPackage(ProjectIdentity identity, PathInfo pathInfo)
	{
		IDataRuntimeConfig requiredService = Provider.GetRequiredService<IDataRuntimeConfig>();
		string dbName = identity.ProjectId + DatabaseTail;
		List<TableIdentity> tableIdentitys = new List<TableIdentity>();
		try
		{
			using DbConnection dbConnection = requiredService.GetDbConnection(dbName);
			tableIdentitys = (from x in DatabaseHelper.SortTable(new DatabaseReader(dbConnection)
				{
					Owner = dbConnection.Database
				}.AllTables())
				select new TableIdentity(dbName, x.Table.Name, BackupModeSelector?.Invoke(x.Table.Name) ?? BackupMode.Full)).ToList();
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
		}
		return new TableDataStore(Id, Name, Types, tableIdentitys, pathInfo, Provider.GetRequiredService<ILogger<TableDataStore>>());
	}
}
