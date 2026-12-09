using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using Ao.Stock.Querying;
using CMS.DataPersistence;
using CMS.DataPersistence.Data;
using Dapper;
using DatabaseSchemaReader;
using DatabaseSchemaReader.DataSchema;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Data.Stressing;

public class TableDataStore : DataPackage
{
	public ILogger Logger { get; }

	public IList<TableIdentity> TableIdentitys { get; }

	public IEnumerable<IGrouping<string, TableIdentity>> DatabaseTableGroups => from x in TableIdentitys
		group x by x.DatabaseName;

	public override DataTypes Type { get; }

	public Dictionary<string, List<List<object>>> AdditionDatas { get; set; }

	public Dictionary<string, List<string>> AdditionDataColumns { get; set; }

	public TableDataStore(string id, string name, DataTypes type, IList<TableIdentity> tableIdentitys, PathInfo pathInfo, ILogger logger)
		: base(id, name, pathInfo)
	{
		TableIdentitys = tableIdentitys;
		Type = type;
		Logger = logger;
	}

	public override Task BackupAsync(IServiceProvider provider)
	{
		return BackupAsync(provider, BackupMode.Default);
	}

	public override async Task BackupAsync(IServiceProvider provider, BackupMode mode)
	{
		string id = Guid.NewGuid().ToString("N");
		IDataRuntimeConfig config = provider.GetRequiredService<IDataRuntimeConfig>();
		TableMapsEntity entity = new TableMapsEntity
		{
			LogId = id,
			TableIdentities = DatabaseTableGroups.ToDictionary((IGrouping<string, TableIdentity> x) => x.Key, (IGrouping<string, TableIdentity> x) => x.ToList())
		};
		foreach (IGrouping<string, TableIdentity> databaseTableGroup in DatabaseTableGroups)
		{
			using DbConnection connection = config.GetDbConnection(databaseTableGroup.Key);
			IList<DatabaseTable> list = new DatabaseReader(connection)
			{
				Owner = connection.Database
			}.AllTables();
			List<DatabaseTable> tables = (from x in DatabaseHelper.SortTable(list)
				select x.Table).ToList();
			List<string> list2 = (from x in databaseTableGroup
				where x.BackupMode == BackupMode.Full
				select x.TableName.ToLower()).ToList();
			switch (mode)
			{
			case BackupMode.Full:
				list2 = databaseTableGroup.Select((TableIdentity x) => x.TableName.ToLower()).ToList();
				break;
			case BackupMode.OnlyStruct:
				list2 = new List<string>(0);
				break;
			}
			Logger.LogInformation("Now backup datas:{tables}, origins:{origins}, inpus:{inputs}", string.Join(",", list2), string.Join(",", list.Select((DatabaseTable x) => x.Name)), string.Join(",", databaseTableGroup.Select((TableIdentity x) => x.DatabaseName + "." + x.TableName)));
			await DataStoreHelper.BackupAsync(id, PathInfo, tables, connection, config, list2, Logger);
		}
		string path = Path.Combine(PathInfo.RootPath, Id + ".tablemaps");
		string contents = JsonSerializer.Serialize(entity);
		File.WriteAllText(path, contents);
	}

	public override async Task ClearAsync(IServiceProvider provider)
	{
		IDataRuntimeConfig config = provider.GetRequiredService<IDataRuntimeConfig>();
		IMethodWrapper wrapper = config.GetMethodWrapper();
		SqlType sqlType = config.Get<SqlType>();
		foreach (IGrouping<string, TableIdentity> item in DatabaseTableGroups)
		{
			try
			{
				Logger.LogInformation("Begining database clean {item}", item.Key);
				using DbConnection connection = config.GetDbConnection(item.Key);
				await connection.OpenAsync();
				using DbTransaction trans = await connection.BeginTransactionAsync();
				try
				{
					if (KnowsDbCode.IsMysql(config.GetCurrentProvider().Name))
					{
						await connection.ExecuteAsync("SET FOREIGN_KEY_CHECKS = 0;", null, trans, 0);
					}
					else if (KnowsDbCode.IsPostgreSql(config.GetCurrentProvider().Name))
					{
						await connection.ExecuteAsync("SET session_replication_role = replica;", null, trans, 0);
					}
					else if (KnowsDbCode.IsSqlServer(config.GetCurrentProvider().Name))
					{
						await connection.ExecuteAsync("EXEC sp_msforeachtable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL';", null, trans, 0);
					}
				}
				catch (Exception ex)
				{
					Logger.LogError(ex.ToString());
				}
				await DataStoreHelper.ClearAsync(connection, item, config, trans, Logger);
				if (AdditionDatas != null)
				{
					foreach (TableIdentity table in item)
					{
						if (!AdditionDatas.TryGetValue(table.TableName, out List<List<object>> value))
						{
							continue;
						}
						string columns = string.Empty;
						if (AdditionDataColumns != null && AdditionDataColumns.TryGetValue(table.TableName, out List<string> value2))
						{
							columns = "(" + string.Join(",", value2.Select((string x) => wrapper.Quto(x))) + ")";
						}
						foreach (List<object> item2 in value)
						{
							string text = $"INSERT INTO {wrapper.Quto(table.TableName)}{columns} VALUES({string.Join(", ", item2.Select((object x) =>
							{
								if (x is string text2 && sqlType == SqlType.MySql)
								{
									x = text2.Replace("'", "''").Replace("\\", "\\\\").Replace(global::System.Environment.NewLine, "\\n");
								}
								return wrapper.WrapValue(x);
							}))})";
							Logger.LogInformation("Executing addintion datas {sql}", text);
							await connection.ExecuteAsync(text, null, trans, 0);
						}
					}
				}
				try
				{
					if (KnowsDbCode.IsMysql(config.GetCurrentProvider().Name))
					{
						await connection.ExecuteAsync("SET FOREIGN_KEY_CHECKS = 1;", null, trans, 0);
					}
					else if (KnowsDbCode.IsPostgreSql(config.GetCurrentProvider().Name))
					{
						await connection.ExecuteAsync("SET session_replication_role = origin;", null, trans, 0);
					}
					else if (KnowsDbCode.IsSqlServer(config.GetCurrentProvider().Name))
					{
						await connection.ExecuteAsync("EXEC sp_msforeachtable 'ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL';", null, trans, 0);
					}
				}
				catch (Exception ex2)
				{
					Logger.LogError(ex2.ToString());
				}
				await trans.CommitAsync();
				Logger.LogInformation("Commit clean");
			}
			catch (Exception ex3)
			{
				Logger.LogError(ex3.ToString());
			}
		}
	}

	public override async Task<RestoreResultItem> RestoreAsync(IServiceProvider provider, RestoreMode mode)
	{
		IDataRuntimeConfig config = provider.GetRequiredService<IDataRuntimeConfig>();
		ISQLDatabaseCreateAdapter adapter = config.GetCurrentProvider().GetDatabaseCreateAdapter();
		IMethodWrapper wrapper = config.GetMethodWrapper();
		SqlType sqlType = config.Get<SqlType>();
		string json = File.ReadAllText(Path.Combine(PathInfo.RootPath, Id + ".tablemaps"));
		RestoreResultItem res = new RestoreResultItem
		{
			Id = Id
		};
		TableMapsEntityDesc tableMapsEntityDesc = JsonSerializer.Deserialize<TableMapsEntityDesc>(json);
		foreach (KeyValuePair<string, List<TableIdentityDesc>> item in tableMapsEntityDesc.TableIdentities)
		{
			RestoreTablesOperator resultItem = new RestoreTablesOperator
			{
				Database = item.Key,
				TableNames = item.Value.Select((TableIdentityDesc x) => x.TableName).ToList()
			};
			string dbName = item.Key;
			if (!string.IsNullOrEmpty(OriginProjectId) && Project != null)
			{
				dbName = dbName.Replace(OriginProjectId, Project.Info.Id);
			}
			List<TableIdentityDesc> tbs = item.Value;
			string text = Guid.NewGuid().ToString("N").Substring(0, 4);
			string copyDb = dbName + text;
			Logger.LogInformation("The copy db is {db}", copyDb);
			using (DbConnection connection = config.GetDbConnection(null))
			{
				await connection.OpenAsync();
				try
				{
					string sql = adapter.GenericDropDatabaseSql(copyDb);
					await connection.ExecuteAsync(sql, null, null, 0);
				}
				catch (Exception)
				{
				}
				try
				{
					string sql2 = adapter.GenericCreateDatabaseSql(dbName);
					sql2 = ReplaceCreateDatabaseSqlForMySql5(sql2, dbName, config);
					await connection.ExecuteAsync(sql2, null, null, 0);
				}
				catch (Exception)
				{
				}
				string sql3 = adapter.GenericCreateDatabaseSql(copyDb);
				sql3 = ReplaceCreateDatabaseSqlForMySql5(sql3, copyDb, config);
				await connection.ExecuteAsync(sql3, null, null, 0);
			}
			try
			{
				try
				{
					using (DbConnection connection = config.GetDbConnection(dbName))
					{
						using DbConnection connection2 = config.GetDbConnection(copyDb);
						await connection.OpenAsync();
						await connection2.OpenAsync();
						IList<DatabaseTable> source = new DatabaseReader(connection)
						{
							Owner = connection.Database
						}.TablesQuickView();
						HashSet<string> allTableNames = new HashSet<string>(source.Select((DatabaseTable x) => x.Name), StringComparer.OrdinalIgnoreCase);
						string ignoreSql = GetIgnoreCheck(sqlType);
						if (!string.IsNullOrEmpty(ignoreSql))
						{
							await connection.ExecuteAsync(ignoreSql, null, null, 0);
							await connection2.ExecuteAsync(ignoreSql, null, null, 0);
						}
						List<string> structTableNames = new List<string>();
						foreach (TableIdentityDesc table in tbs)
						{
							string text2 = Path.Combine(PathInfo.StructPath, ProjectBackupConsts.GetStructFileName(item.Key, table.TableName));
							string dataFile = Path.Combine(PathInfo.DataPath, ProjectBackupConsts.GetDataFileName(item.Key, table.TableName));
							Stream dataStream = Stream.Null;
							Stream structStream = Stream.Null;
							if (File.Exists(text2))
							{
								structStream = File.OpenRead(text2);
							}
							if (File.Exists(dataFile))
							{
								dataStream = File.OpenRead(dataFile);
							}
							Logger.LogInformation("Begin restore {table}, {structPath} {dataPath}", table.TableName, text2, dataFile);
							using (dataStream)
							{
								using (structStream)
								{
									Logger.LogInformation("Begin restore struct to copyDb");
									await DataStoreHelper.ChangeDatabaseAsync(connection2, copyDb);
									Logger.LogInformation("Begin restore data to copyDb");
									await DataStoreHelper.RestoreAsync(table.TableName, structStream, dataStream, connection2, config, Logger, !File.Exists(dataFile));
									bool flag = mode == RestoreMode.DeleteStruct;
									if (!flag && !allTableNames.Contains(table.TableName))
									{
										flag = true;
									}
									await DataStoreHelper.RestoreAsync(table.TableName, flag ? structStream : Stream.Null, dataStream, connection, config, Logger, onlyStruct: true);
								}
							}
							structTableNames.Add(table.TableName);
						}
						if (mode == RestoreMode.DeleteStruct)
						{
							res.Operators.Add(new RestoreTableStructsOperator
							{
								Database = item.Key,
								TableNames = structTableNames
							});
						}
						IList<TableRef> list = DatabaseHelper.SortTable(new DatabaseReader(connection2)
						{
							Owner = copyDb
						}.AllTables());
						Logger.LogInformation("Now copy tables {tables} from {db}", string.Join(",", list.Select((TableRef x) => x.Table.Name)), copyDb);
						foreach (TableRef @ref in list)
						{
							string path = Path.Combine(PathInfo.DataPath, ProjectBackupConsts.GetDataFileName(item.Key, @ref.Table.Name));
							bool hasDataFile = File.Exists(path);
							try
							{
								int rowCount = 0;
								using DbTransaction trans = await connection.BeginTransactionAsync();
								if (!string.IsNullOrEmpty(ignoreSql))
								{
									await connection.ExecuteAsync(ignoreSql, null, trans, 0);
								}
								if (hasDataFile)
								{
									try
									{
										string sql4 = "DELETE FROM " + wrapper.Quto(@ref.Table.Name);
										await connection.ExecuteAsync(sql4, null, trans, 0);
									}
									catch (Exception exception)
									{
										Logger.LogWarning(exception, "Fail to delete data");
									}
									bool needIdentity = config.CurrentIntangible.Get<SqlType, bool>(input: false) == SqlType.SqlServer && @ref.Table.HasAutoNumberColumn;
									if (needIdentity)
									{
										connection.Execute("SET IDENTITY_INSERT [" + @ref.Table.Name + "] ON;", null, trans);
									}
									using (DbCommand cmd = connection2.CreateCommand())
									{
										cmd.CommandText = "SELECT * FROM " + wrapper.Quto(@ref.Table.Name);
										using DbDataReader dataReader = await cmd.ExecuteReaderAsync();
										object[] values = new object[dataReader.FieldCount];
										string dataFile = $"INSERT INTO {wrapper.Quto(@ref.Table.Name)}({string.Join(",", @ref.Table.Columns.Select((DatabaseColumn y) => wrapper.Quto(y.Name)))}) VALUES (";
										while (dataReader.Read())
										{
											rowCount++;
											dataReader.GetValues(values);
											string text3 = dataFile + string.Join(",", values.Select((object x) =>
											{
												if (x is string text5 && sqlType == SqlType.MySql)
												{
													x = text5.Replace("'", "''").Replace("\\", "\\\\");
												}
												return wrapper.WrapValue(x);
											})) + ")";
											if (Logger.IsEnabled(LogLevel.Trace))
											{
												Logger.LogTrace("Executing sql {sql}", text3);
											}
											await connection.ExecuteAsync(text3, null, trans, 0);
										}
									}
									if (needIdentity)
									{
										connection.Execute("SET IDENTITY_INSERT [" + @ref.Table.Name + "] OFF;", null, trans);
									}
									Logger.LogInformation("Copy from {table} {copyDb} ==> {db}", @ref.Table.Name, copyDb, item.Key);
								}
								else
								{
									Logger.LogInformation("Skip {database}.{table} data restore, because the table has no data file", @ref.Table.SchemaOwner, @ref.Table.Name);
								}
								if (!hasDataFile && AdditionDatas != null && AdditionDatas.TryGetValue(@ref.Table.Name, out List<List<object>> value))
								{
									string dataFile = string.Empty;
									if (AdditionDataColumns != null && AdditionDataColumns.TryGetValue(@ref.Table.Name, out List<string> value2))
									{
										dataFile = "(" + string.Join(",", value2.Select((string x) => wrapper.Quto(x))) + ")";
									}
									foreach (List<object> item2 in value)
									{
										string sql5 = $"INSERT INTO {wrapper.Quto(@ref.Table.Name)}{dataFile} VALUES({string.Join(", ", item2.Select((object x) =>
										{
											if (x is string text5 && sqlType == SqlType.MySql)
											{
												x = text5.Replace("'", "''").Replace("\\", "\\\\").Replace(global::System.Environment.NewLine, "\\n");
											}
											return wrapper.WrapValue(x);
										}))})";
										Logger.LogInformation("Executing addintion datas {sql}", sql5);
										try
										{
											await connection.ExecuteAsync(sql5, null, trans, 0);
										}
										catch (Exception exception2)
										{
											Logger.LogWarning(exception2, sql5);
										}
									}
								}
								await trans.CommitAsync();
								Logger.LogInformation("Succeed commited");
								string enableCheck = GetEnableCheck(sqlType);
								if (!string.IsNullOrEmpty(enableCheck))
								{
									await connection.ExecuteAsync(enableCheck, null, null, 0);
								}
								resultItem.TableDataCount[@ref.Table.Name] = rowCount;
							}
							catch (Exception ex3)
							{
								Logger.LogError(ex3.ToString());
								resultItem.FailTableNames.Add(@ref.Table.Name);
							}
						}
					}
					res.Operators.Add(resultItem);
				}
				catch (Exception ex4)
				{
					Logger.LogError(ex4.ToString());
					throw;
				}
			}
			finally
			{
				if (global::System.Environment.GetEnvironmentVariable("CMS_KEEY_COPYDB") != "1")
				{
					using DbConnection connection = config.GetDbConnection(null);
					await connection.OpenAsync();
					try
					{
						string text4 = adapter.GenericDropDatabaseSql(copyDb);
						Logger.LogInformation("Begin drop copydb with {sql}", text4);
						await connection.ExecuteAsync(text4, null, null, 0);
					}
					catch (Exception ex5)
					{
						Logger.LogError(ex5.ToString());
					}
				}
			}
		}
		return res;
	}

	public override Task<RestoreResultItem> RestoreAsync(IServiceProvider provider)
	{
		return RestoreAsync(provider, RestoreMode.DeleteStruct);
	}

	public static string GetEnableCheck(SqlType sqlType)
	{
		switch (sqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "EXEC sp_msforeachtable 'ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL';";
		case SqlType.MySql:
			return "SET FOREIGN_KEY_CHECKS = 1;";
		case SqlType.SQLite:
			return "PRAGMA foreign_keys=on;";
		case SqlType.PostgreSql:
			return "SET session_replication_role = origin;";
		default:
			return null;
		}
	}

	public static string GetIgnoreCheck(SqlType sqlType)
	{
		switch (sqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "EXEC sp_msforeachtable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL';";
		case SqlType.MySql:
			return "SET FOREIGN_KEY_CHECKS=0;";
		case SqlType.SQLite:
			return "PRAGMA foreign_keys=off;";
		case SqlType.PostgreSql:
			return "SET session_replication_role = replica;";
		default:
			return null;
		}
	}

	private string ReplaceCreateDatabaseSqlForMySql5(string sql, string database, IDataRuntimeConfig config)
	{
		if (!KnowsDbCode.IsMysql(config.GetCurrentProvider().Name))
		{
			return sql;
		}
		if (!config.DatabaseVersion.StartsWith("5"))
		{
			return sql;
		}
		return "CREATE DATABASE `" + database + "` DEFAULT CHARACTER SET utf8mb4 DEFAULT COLLATE utf8mb4_general_ci;";
	}
}
