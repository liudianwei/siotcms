using System;
using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.DataPersistence;
using CMS.DataPersistence.Data;
using CMS.Project;
using CMS.Project.Abstractions;
using CMS.Unit.Connection.Models;
using CMS.Unit.Connection.Models.Dtos.OpcUa;
using CMS.Unit.Connection.Models.Enums;
using CMS.Unit.Connection.Services;
using DatabaseSchemaReader.DataSchema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace CMS.Unit.Connection;

public class ConnectionProjectRuntimeMigrator : IProjectRuntimeMigrator
{
	private readonly ILogger<ConnectionProjectRuntimeMigrator> _logger;

	public ConnectionProjectRuntimeMigrator(ILogger<ConnectionProjectRuntimeMigrator> logger)
	{
		_logger = logger;
	}

	public async Task UpgradeAsync(CMS.Project.Project project, IServiceProvider serviceProvider)
	{
		ConfigDbContext configDbContext = serviceProvider.GetRequiredService<ConfigDbContext>();
		using IDbContextTransaction tran = await configDbContext.Database.BeginTransactionAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			await CreateOrUpdateBuiltinDatabases(serviceProvider, project).ConfigureAwait(continueOnCapturedContext: false);
			await CreateDefautOpcUa(configDbContext).ConfigureAwait(continueOnCapturedContext: false);
			await tran.CommitAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception exception)
		{
			await tran.RollbackAsync().ConfigureAwait(continueOnCapturedContext: false);
			_logger.LogError(exception, "互联模块工程数据迁移失败");
		}
	}

	private async Task CreateOrUpdateBuiltinDatabases(IServiceProvider serviceProvider, CMS.Project.Project project)
	{
		string[] connectionNames = BuiltinDatabaseHelper.GetConnectionNames();
		ConfigDbContext dbContext = serviceProvider.GetRequiredService<ConfigDbContext>();
		SqlType sqlType = KnowsDbCode.GetSqlType(serviceProvider.GetService<IDataRuntimeConfig>().GetCurrentProvider().Name);
		DatabaseType databaseType = DatabaseTypeConvert(sqlType);
		string[] array = connectionNames;
		foreach (string connectionName in array)
		{
			string databaseName = BuiltinDatabaseHelper.GetDatabaseName(connectionName);
			string dbName = project.Info.Id + "_" + databaseName;
			ConnectionItem connectionItem = await dbContext.ConnectionItems.FirstOrDefaultAsync((ConnectionItem a) => a.Name == connectionName).ConfigureAwait(continueOnCapturedContext: false);
			if (connectionItem == null)
			{
				connectionItem = new ConnectionItem();
				connectionItem.Name = connectionName;
				connectionItem.DatabaseType = databaseType;
				connectionItem.Database = dbName;
				connectionItem.ConnectionType = ConnectionType.DBConnection;
				connectionItem.Status = StatusType.Active;
				dbContext.ConnectionItems.Add(connectionItem);
			}
			else
			{
				connectionItem.Database = dbName;
				dbContext.ConnectionItems.Update(connectionItem);
			}
		}
		await dbContext.SaveChangesAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task CreateDefautOpcUa(ConfigDbContext configDbContext)
	{
		if (await configDbContext.ConnectionItems.FirstOrDefaultAsync((ConnectionItem a) => (int)a.ConnectionType == 6).ConfigureAwait(continueOnCapturedContext: false) == null)
		{
			OpcUaConfigDto value = new OpcUaConfigDto
			{
				None = true
			};
			ConnectionItem entity = new ConnectionItem
			{
				Name = "OPCUA SERVER",
				ConnectionType = ConnectionType.OpcUa,
				Port = 6900,
				UserName = "SuperAdmin",
				Password = "SYC888888",
				ConfigParams = JsonConvert.SerializeObject(value),
				Status = StatusType.Disabled
			};
			configDbContext.Add(entity);
			await configDbContext.SaveChangesAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private DatabaseType DatabaseTypeConvert(SqlType sqlType)
	{
		return sqlType switch
		{
			SqlType.MySql => DatabaseType.MySQL, 
			SqlType.SQLite => DatabaseType.Sqlite, 
			SqlType.SqlServer => DatabaseType.SqlServer, 
			SqlType.PostgreSql => DatabaseType.PostgreSql, 
			_ => throw new Exception("暂不支持传入格式的数据库"), 
		};
	}
}
