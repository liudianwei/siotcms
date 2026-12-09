using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using Ao.Stock.Querying;
using CMS.DataPersistence.Data;
using Dapper;
using DatabaseSchemaReader.DataSchema;
using DatabaseSchemaReader.SqlGen;
using Microsoft.Extensions.Logging;
using MySqlConnector;

namespace CMS.Data.Stressing;

public static class DataStoreHelper
{
	private const int DefaultCommandTimeoutSeconds = 300;

	private const int DefaultBulkSize = 20;

	private const int DefaultDbTimeoutMs = 60000;

	private const string SqlServerIdentityInsertOn = "SET IDENTITY_INSERT [{0}] ON;";

	private const string SqlServerIdentityInsertOff = "SET IDENTITY_INSERT [{0}] OFF;";

	private const string SqlServerNoCheckConstraint = "ALTER TABLE [{0}] NOCHECK CONSTRAINT ALL;";

	private const string SqlServerCheckConstraint = "ALTER TABLE [{0}] CHECK CONSTRAINT ALL;";

	private const string MySqlDisableForeignKeys = "SET FOREIGN_KEY_CHECKS = 0;";

	private const string MySqlEnableForeignKeys = "SET FOREIGN_KEY_CHECKS = 1;";

	private const string CommentPrefix = "--";

	private const string SqlGo = "GO";

	private const string ExtendedPropertyPrefix = "EXEC sys.sp_addextendedproperty";

	private const string DataSuffix = "_data";

	public static async Task ClearAsync(DbConnection connection, IEnumerable<TableIdentity> tableIdentities, IDataRuntimeConfig config, IDbTransaction transaction, ILogger logger)
	{
		if (connection.State != ConnectionState.Open)
		{
			await connection.OpenAsync();
		}
		IMethodWrapper wrapper = config.GetMethodWrapper();
		IEnumerable<IGrouping<string, TableIdentity>> enumerable = from x in tableIdentities
			group x by x.DatabaseName;
		foreach (IGrouping<string, TableIdentity> item in enumerable)
		{
			foreach (TableIdentity item2 in item)
			{
				string text = "DELETE FROM " + wrapper.Quto(item2.TableName) + ";";
				logger.LogInformation("Executing sql {sql}", text);
				await connection.ExecuteAsync(text, null, transaction);
			}
		}
	}

	public static async Task ChangeDatabaseAsync(DbConnection connection, string database)
	{
		await Task.CompletedTask;
	}

	public static async Task RestoreAsync(string tableName, Stream structStream, Stream dataStream, DbConnection connection, IDataRuntimeConfig dataRuntimeConfig, ILogger logger, bool onlyStruct = false, bool all = true)
	{
		if (connection.State != ConnectionState.Open)
		{
			try
			{
				await connection.OpenAsync();
			}
			catch (Exception)
			{
				return;
			}
		}
		string ignoreCheck = TableDataStore.GetIgnoreCheck(dataRuntimeConfig.CurrentIntangible.Get<SqlType, int>(0));
		if (!string.IsNullOrEmpty(ignoreCheck))
		{
			await connection.ExecuteAsync(ignoreCheck);
		}
		IMethodWrapper methodWrapper = dataRuntimeConfig.GetMethodWrapper();
		if (structStream != null && structStream.CanRead)
		{
			structStream.Seek(0L, SeekOrigin.Begin);
			string[] array = (await new StreamReader(structStream).ReadToEndAsync()).Split(global::System.Environment.NewLine);
			List<string> list = new List<string>();
			bool flag = false;
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text.StartsWith("EXEC sys.sp_addextendedproperty"))
				{
					flag = true;
					continue;
				}
				if (string.IsNullOrEmpty(text) & flag)
				{
					flag = false;
				}
				if (!flag && !text.StartsWith("GO", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(text))
				{
					list.Add(text);
				}
			}
			await ExecuteNonQueryAsync(connection, string.Join(global::System.Environment.NewLine, list), 300, showError: true, logger);
		}
		if (onlyStruct)
		{
			return;
		}
		string dropSql = "DELETE FROM " + methodWrapper.Quto(tableName);
		logger.LogInformation("Dropping table data with {sql}", dropSql);
		try
		{
			await connection.ExecuteNonQueryAsync(dropSql, null, 60000);
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Failed to drop table data with {sql}", dropSql);
		}
		if (dataStream != null && dataStream.CanRead)
		{
			using StreamReader sr = new StreamReader(dataStream);
			await PagingExecuteNonQueryAsync(connection, sr, 300, logger);
		}
	}

	internal static async Task<int> PagingExecuteNonQueryAsync(DbConnection connection, StreamReader sql, int timeout, ILogger logger)
	{
		bool showError = global::System.Environment.GetEnvironmentVariable("CMS_SQL_ERR") == "1";
		int c = 0;
		string text = await sql.ReadLineAsync();
		do
		{
			if (text == null)
			{
				return c;
			}
			if (text.StartsWith("--"))
			{
				text = await sql.ReadLineAsync();
				continue;
			}
			int num = c;
			c = num + await ExecuteNonQueryAsync(connection, text, timeout, showError, logger);
			text = await sql.ReadLineAsync();
		}
		while (text != null);
		return c;
	}

	private static async Task BackupTableStructureAsync(string id, DatabaseTable table, string structPath, string databaseName, DdlGeneratorFactory ddl, ISQLDatabaseCreateAdapter adapter, List<string> sequences, DbConnection connection, SqlType sqlType, ILogger? logger)
	{
		string text = Path.Combine(structPath, ProjectBackupConsts.GetStructFileName(databaseName, table.Name));
		if (!File.Exists(text))
		{
			if (logger != null)
			{
				logger.LogInformation("Now backup struct {db}.{table}", table.SchemaOwner, table.Name);
			}
			await using FileStream fileStream = File.Open(text, FileMode.Create);
			StressEventSource.Instance.WritingDrop(id, structPath, databaseName, table.Name);
			if (sqlType == SqlType.MySql && connection is MySqlConnection mySqlConnection)
			{
				await using MySqlCommand cmd = new MySqlCommand();
				using MySqlBackup mb = new MySqlBackup(cmd);
				cmd.Connection = mySqlConnection;
				if (mySqlConnection.State != ConnectionState.Open)
				{
					await mySqlConnection.OpenAsync();
				}
				mb.ExportInfo.AddDropTable = true;
				mb.ExportInfo.ExportTableStructure = true;
				mb.ExportInfo.ExportRows = false;
				mb.ExportInfo.ExportViews = false;
				mb.ExportInfo.ExportEvents = false;
				mb.ExportInfo.ExportFunctions = false;
				mb.ExportInfo.ExportProcedures = false;
				mb.ExportInfo.ExportTriggers = false;
				mb.ExportInfo.TablesToBeExportedDic.Clear();
				mb.ExportInfo.TablesToBeExportedDic[table.Name] = "SELECT * FROM `" + table.Name + "`;";
				mb.ExportToStream(fileStream);
			}
			else
			{
				await using StreamWriter streamWriter = new StreamWriter(fileStream);
				ITableGenerator tableGenerator = ddl.TableGenerator(table);
				tableGenerator.IncludeSchema = false;
				await streamWriter.WriteLineAsync("-- Drop table " + table.Name);
				await streamWriter.WriteLineAsync(adapter.GenericDropTableIfExistsSql(table.Name));
				List<string> list = sequences.Where((string x) => x.StartsWith(table.Name, StringComparison.OrdinalIgnoreCase)).ToList();
				foreach (string item in list)
				{
					await streamWriter.WriteLineAsync("DROP SEQUENCE IF EXISTS \"" + item + "\";");
				}
				await streamWriter.WriteLineAsync(tableGenerator.Write());
			}
			StressEventSource.Instance.WritedDrop(id, structPath, databaseName, table.Name);
		}
		else if (logger != null)
		{
			logger.LogInformation("File {path} exists, ignoring table struct {tableName} backup", text, table.Name);
		}
	}

	private static async Task BackupTableDataAsync(string id, DatabaseTable table, string dataPath, string databaseName, DbConnection connection, IMethodWrapper methodWrapper, SqlType sqlType, ILogger? logger)
	{
		string text = Path.Combine(dataPath, ProjectBackupConsts.GetDataFileName(databaseName, table.Name));
		if (!File.Exists(text))
		{
			if (logger != null)
			{
				logger.LogInformation("Now backup data {db}.{table}", table.SchemaOwner, table.Name);
			}
			await using FileStream dataFile = File.Create(text);
			StressEventSource.Instance.WritingBackup(id, dataPath, databaseName, table.Name);
			if (sqlType == SqlType.MySql && connection is MySqlConnection mySqlConnection)
			{
				await using MySqlCommand cmd = new MySqlCommand();
				using MySqlBackup mb = new MySqlBackup(cmd);
				cmd.Connection = mySqlConnection;
				if (mySqlConnection.State != ConnectionState.Open)
				{
					await mySqlConnection.OpenAsync();
				}
				mb.ExportInfo.ExportTableStructure = false;
				mb.ExportInfo.ExportRows = true;
				mb.ExportInfo.ExportViews = false;
				mb.ExportInfo.ExportEvents = false;
				mb.ExportInfo.ExportFunctions = false;
				mb.ExportInfo.ExportProcedures = false;
				mb.ExportInfo.ExportTriggers = false;
				mb.ExportInfo.WrapWithinTransaction = true;
				mb.ExportInfo.TablesToBeExportedDic.Clear();
				string value = string.Join(",", table.Columns.Select((DatabaseColumn x) => "`" + x.Name + "`"));
				if (table.SchemaOwner.EndsWith("_data", StringComparison.OrdinalIgnoreCase) && table.HasAutoNumberColumn)
				{
					value = string.Join(",", from x in table.Columns
						where !x.IsPrimaryKey
						select "`" + x.Name + "`");
				}
				mb.ExportInfo.TablesToBeExportedDic[table.Name] = $"SELECT {value} FROM `{table.Name}`;";
				mb.ExportToStream(dataFile);
			}
			else
			{
				await using StreamWriter streamWriter = new StreamWriter(dataFile);
				await streamWriter.WriteLineAsync("-- " + table.Name);
				bool needIdentity = (sqlType == SqlType.SqlServer || sqlType == SqlType.SqlServerCe) && table.PrimaryKeyColumn?.IdentityDefinition != null;
				if (needIdentity)
				{
					await streamWriter.WriteLineAsync($"SET IDENTITY_INSERT [{table.Name}] ON;");
					await streamWriter.WriteLineAsync($"ALTER TABLE [{table.Name}] NOCHECK CONSTRAINT ALL;");
				}
				string text2 = string.Join(",", table.Columns.Select((DatabaseColumn x) => methodWrapper.Quto(x.Name)));
				if (table.SchemaOwner.EndsWith("_data", StringComparison.OrdinalIgnoreCase) && table.HasAutoNumberColumn)
				{
					text2 = string.Join(",", from x in table.Columns
						where !x.IsPrimaryKey
						select methodWrapper.Quto(x.Name));
				}
				await using DbCommand command = connection.CreateCommand("SELECT " + text2 + " FROM " + methodWrapper.Quto(table.Name));
				await using DbDataReader reader = await command.ExecuteReaderAsync();
				await new DirectDelegateSQLBackup(methodWrapper, table.Name, streamWriter)
				{
					BulkSize = 20
				}.ConvertAsync(reader);
				if (needIdentity)
				{
					await streamWriter.WriteLineAsync($"SET IDENTITY_INSERT [{table.Name}] OFF;");
					await streamWriter.WriteLineAsync($"ALTER TABLE [{table.Name}] CHECK CONSTRAINT ALL;");
				}
			}
			StressEventSource.Instance.WritedBackup(id, dataPath, databaseName, table.Name);
		}
		else if (logger != null)
		{
			logger.LogInformation("File {path} exists, ignoring table data {tableName} backup", text, table.Name);
		}
	}

	internal static async Task BackupAsync(string id, PathInfo pathInfo, IList<DatabaseTable> tables, DbConnection connection, IDataRuntimeConfig dataRuntimeConfig, List<string>? backupDataTableNames = null, ILogger? logger = null)
	{
		IMethodWrapper methodWrapper = dataRuntimeConfig.GetMethodWrapper();
		SqlType sqlType = dataRuntimeConfig.CurrentIntangible.Get<SqlType, int>(0);
		DdlGeneratorFactory ddl = new DdlGeneratorFactory(sqlType);
		ISQLDatabaseCreateAdapter adapter = dataRuntimeConfig.CurrentIntangible.Get<ISQLDatabaseCreateAdapter, int>(0);
		List<string> sequences = new List<string>();
		if (sqlType == SqlType.PostgreSql)
		{
			await using DbCommand command = connection.CreateCommand("SELECT sequencename FROM pg_sequences;");
			await using DbDataReader reader = await command.ExecuteReaderAsync();
			while (await reader.ReadAsync())
			{
				sequences.Add(reader.GetString(0));
			}
		}
		foreach (DatabaseTable table in tables)
		{
			await BackupTableStructureAsync(id, table, pathInfo.StructPath, connection.Database, ddl, adapter, sequences, connection, sqlType, logger);
		}
		IList<DatabaseTable> list2;
		if (backupDataTableNames != null)
		{
			IList<DatabaseTable> list = tables.Where((DatabaseTable x) => backupDataTableNames.Contains(x.Name.ToLower())).ToList();
			list2 = list;
		}
		else
		{
			list2 = tables;
		}
		IList<DatabaseTable> list3 = list2;
		foreach (DatabaseTable item in list3)
		{
			await BackupTableDataAsync(id, item, pathInfo.DataPath, connection.Database, connection, methodWrapper, sqlType, logger);
		}
	}

	internal static async Task<int> ExecuteNonQueryAsync(DbConnection connection, string sql, int timeout, bool showError, ILogger logger)
	{
		if (string.IsNullOrWhiteSpace(sql) || sql == "GO" || sql == "GO;")
		{
			return 0;
		}
		using DbCommand command = connection.CreateCommand();
		command.CommandText = sql.Replace("DEFAULT 0001-01-01 00:00:00.000000", "");
		command.CommandTimeout = timeout;
		try
		{
			return await command.ExecuteNonQueryAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception exception)
		{
			if (showError)
			{
				logger.LogError(exception, "SQL execution failed: {sql}", sql);
			}
			return 0;
		}
	}
}
