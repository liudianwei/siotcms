using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using Ao.Stock.Querying;
using CMS.Data.Stressing;
using CMS.DataPersistence;
using CMS.DataPersistence.Data;
using CMS.Project;
using CMS.Project.Abstractions;
using DatabaseSchemaReader;
using DatabaseSchemaReader.DataSchema;
using Microsoft.Extensions.Logging;
using NLog;
using SqlKata;
using SqlKata.Compilers;

namespace CMS.Unit.DataConfig.Jobs;

public class DataOperatorHelper
{
	private readonly ILogger<DataOperatorHelper> _logger;

	public IProjectAccessor ProjectAccessor { get; }

	public IDataSourceProvider DataSourceProvider { get; }

	public DataOperatorHelper(IProjectAccessor projectAccessor, IDataSourceProvider dataSourceProvider, ILogger<DataOperatorHelper> logger)
	{
		ProjectAccessor = projectAccessor;
		DataSourceProvider = dataSourceProvider;
		_logger = logger;
	}

	public Task CleanUpAsync(CleanInput input)
	{
		return CleanUpAsync(DataSourceProvider, input);
	}

	public Task BackupAsync(BackupInput input)
	{
		return BackupAsync(DataSourceProvider, input);
	}

	public async Task<int> ExportAsync(string sql, TextWriter writer)
	{
		CMS.Project.Project project = await ProjectAccessor.GetProjectAsync();
		return await ExportAsync(DataSourceProvider, project.Info.Id + "_data", sql, writer);
	}

	public async Task<int> ExportAsync(string table, DateTime rightTime, TextWriter writer)
	{
		string text = (await ProjectAccessor.GetProjectAsync()).Info.Id + "_data";
		using DbConnection conn = DataSourceProvider.GetDbConnection(text);
		DatabaseTable databaseTable = new DatabaseReader(conn)
		{
			Owner = text
		}.Table(table);
		IMethodWrapper methodWrapper = DataSourceProvider.GetMethodWrapper();
		IEnumerable<string> values = from x in databaseTable.Columns
			where !x.Name.StartsWith("__$")
			select methodWrapper.Quto(x.Name);
		string value = string.Join(",", values);
		string sql = $"SELECT {value} FROM {methodWrapper.Quto(table)} WHERE {methodWrapper.Quto("记录时间")} <= '{rightTime:yyyy-MM-dd HH:mm:ss}'";
		return await ExportAsync(sql, writer);
	}

	public async Task<int> ExportAsync(IDataSourceProvider dataSourceProvider, string databaseName, string sql, TextWriter writer)
	{
		using DbConnection conn = dataSourceProvider.GetDbConnection(databaseName);
		await conn.OpenAsync();
		using DbCommand comm = conn.CreateCommand();
		comm.CommandText = sql;
		comm.CommandTimeout = 300;
		using DbDataReader reader = await comm.ExecuteReaderAsync();
		return FastCsvHelper.Write(writer, reader, true);
	}

	public async Task CleanUpAsync(IDataSourceProvider dataSourceProvider, CleanInput input)
	{
		using (ScopeContext.PushProperty("tableId", input?.Table))
		{
			_logger.LogInformation("Cleaning up table {Table}", input?.Table);
			SemaphoreSlim locker = LockerManager.Default.Get(input?.Database + "_" + input?.Table);
			await locker.WaitAsync();
			try
			{
				string input2 = dataSourceProvider.CreateConnectionString(input?.Database ?? string.Empty);
				Compiler compiler = dataSourceProvider.Get<Compiler, int>(0);
				using DbConnection conn = dataSourceProvider.Get<DbConnection, string>(input2);
				await conn.OpenAsync();
				DateTime? dateTime = input?.KeepsFunction(DateTime.Now);
				Query query = new Query().From(input?.Table ?? string.Empty);
				if (!input.CleanAll)
				{
					query = query.Where("记录时间", "<", dateTime);
				}
				query = query.AsDelete();
				SqlResult sqlResult = compiler.Compile(query);
				using DbCommand command = conn.CreateCommand();
				command.CommandTimeout = 3600;
				command.CommandText = sqlResult.ToString();
				_logger.LogInformation("Executing SQL: {Sql}", command.CommandText);
				await command.ExecuteNonQueryAsync();
				_logger.LogInformation("Clean up of table {TableId} completed", input.Table);
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, "Error occured while cleaning up table {TableId}", input?.Table);
			}
			finally
			{
				locker.Release();
			}
		}
	}

	public async Task BackupAsync(IDataSourceProvider dataSourceProvider, BackupInput input)
	{
		using (ScopeContext.PushProperty("tableId", input?.Table))
		{
			_logger.LogInformation("Backing up table {Table}", input?.Table);
			string dir = input.EnsureFolderCreate("backup");
			SemaphoreSlim locker = LockerManager.Default.Get(input.Database + "_" + input.Table);
			await locker.WaitAsync();
			try
			{
				string text = input.ProjectId + "_data";
				DateTime nowToday = DateTime.Now;
				using (DbConnection conn = dataSourceProvider.Get<DbConnection, string>(dataSourceProvider.CreateConnectionString(text)))
				{
					IMethodWrapper methodWraper = dataSourceProvider.Get<IMethodWrapper, int>(0);
					IEnumerable<string> values = from x in new DatabaseReader(conn)
						{
							Owner = text
						}.Table(input.Table).Columns
						where !x.Name.StartsWith("__$")
						select methodWraper.Quto(x.Name);
					string text2 = string.Join(",", values);
					string text3 = "SELECT " + text2 + " FROM " + methodWraper.Quto(input.Table);
					_logger.LogInformation("Executing SQL: {Sql}", text3);
					using DbCommand comm = conn.CreateCommand(text3);
					comm.CommandTimeout = 3600;
					using DbDataReader reader = await comm.ExecuteReaderAsync();
					using FileStream fi = File.Create(Path.Combine(dir, input.Table + ".sql"));
					using StreamWriter sw = new StreamWriter(fi);
					bool isSqlServer = KnowsDbCode.IsSqlServer(dataSourceProvider.Name);
					if (isSqlServer)
					{
						sw.WriteLine("SET IDENTITY_INSERT " + methodWraper.Quto(input.Table) + " ON;");
					}
					await new DirectDelegateSQLBackup(methodWraper, input.Table, sw).ConvertAsync(reader);
					if (isSqlServer)
					{
						sw.WriteLine("SET IDENTITY_INSERT " + methodWraper.Quto(input.Table) + " OFF;");
					}
				}
				LastTimeHelper.SetLastBackupTime(dir, nowToday, input.Table);
				_logger.LogInformation("Backup of table {TableId} completed", input.Table);
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, "Error occured while backing up table {TableId}", input.Table);
			}
			finally
			{
				locker.Release();
			}
		}
	}
}
