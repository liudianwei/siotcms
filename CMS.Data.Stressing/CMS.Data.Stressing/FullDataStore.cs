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
using CMS.Project;
using CMS.Project.Abstractions;
using DatabaseSchemaReader;
using DatabaseSchemaReader.DataSchema;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Data.Stressing;

[Obsolete("备份还原拒绝固定模式的全量备份还原")]
public class FullDataStore : DataPackage
{
	public const string FullId = "____full____";

	public override DataTypes Type => DataTypes.Unknow;

	public FullDataStore(string id, string name, PathInfo dir)
		: base(id, name, dir)
	{
	}

	public override async Task BackupAsync(IServiceProvider provider)
	{
		IProjectAccessor requiredService = provider.GetRequiredService<IProjectAccessor>();
		IDataRuntimeConfig dataRuntimeConfig = provider.GetRequiredService<IDataRuntimeConfig>();
		string id = Guid.NewGuid().ToString("N");
		StressEventSource.Instance.BeginBackup(id, PathInfo.RootPath);
		try
		{
			CMS.Project.Project project = await requiredService.GetProjectAsync();
			StressEventSource.Instance.BackupProjectInfo(id, PathInfo.RootPath, project.Name, project.Info.Version, project.Info.Id);
			string[] projectSets = ProjectSetHelper.GetProjectSets(project.Info.Id);
			string dir = Path.Combine(PathInfo.RootPath, "data");
			if (KnowsDbCode.IsSqlite(dataRuntimeConfig.EngineCode))
			{
				string[] array = projectSets;
				foreach (string text in array)
				{
					string filePath = dataRuntimeConfig.GetCurrentProvider().GetFilePath(text);
					string text2 = Path.Combine(PathInfo.RootPath, text);
					StressEventSource.Instance.SqliteCoping(id, PathInfo.RootPath, filePath, text2);
					try
					{
						File.Copy(filePath, text2, overwrite: true);
						StressEventSource.Instance.SqliteCopyed(id, PathInfo.RootPath, filePath, text2);
					}
					catch (Exception ex)
					{
						StressEventSource.Instance.SqliteCopyError(id, PathInfo.RootPath, filePath, text2, ex.ToString());
						throw;
					}
				}
			}
			else
			{
				Directory.CreateDirectory(dir);
				StressEventSource.Instance.CreatedTempDirectory(id, PathInfo.RootPath, dir);
				string[] array2 = projectSets;
				foreach (string text3 in array2)
				{
					Directory.CreateDirectory(Path.Combine(dir, text3.Split('_')[1]));
					using DbConnection conn = dataRuntimeConfig.GetDbConnection(text3);
					try
					{
						conn.Open();
					}
					catch (Exception ex2)
					{
						StressEventSource.Instance.OpenConnectionFail(id, PathInfo.RootPath, text3, ex2.ToString());
						goto end_IL_02bd;
					}
					IList<DatabaseTable> list = new DatabaseReader(conn)
					{
						Owner = text3
					}.AllTables();
					StressEventSource.Instance.FoundTables(id, PathInfo.RootPath, text3, string.Join(", ", list.Select((DatabaseTable x) => x.Name)));
					await DataStoreHelper.BackupAsync(id, PathInfo, list, conn, dataRuntimeConfig);
					end_IL_02bd:;
				}
			}
			DataBackupModel value = new DataBackupModel
			{
				DataSourceProviderName = dataRuntimeConfig.EngineCode
			};
			File.WriteAllText(Path.Combine(PathInfo.RootPath, "data.design"), JsonSerializer.Serialize(value));
			StressEventSource.Instance.EndBackup(id, PathInfo.RootPath, dataRuntimeConfig.EngineCode);
		}
		catch (Exception ex3)
		{
			StressEventSource.Instance.BackupError(id, PathInfo.RootPath, ex3.ToString());
			throw;
		}
	}

	public override Task ClearAsync(IServiceProvider provider)
	{
		throw new NotSupportedException();
	}

	public override async Task<RestoreResultItem> RestoreAsync(IServiceProvider provider)
	{
		CMS.Project.Project project = await provider.GetRequiredService<IProjectAccessor>().GetProjectAsync();
		string[] sets = ProjectSetHelper.GetProjectSets(project.Info.Id);
		IDataRuntimeConfig dataRuntimeConfig = provider.GetRequiredService<IDataRuntimeConfig>();
		ILogger<FullDataStore> logger = provider.GetRequiredService<ILogger<FullDataStore>>();
		string id = Guid.NewGuid().ToString();
		StressEventSource.Instance.BeginRestore(id, PathInfo.RootPath);
		try
		{
			string dir = Path.Combine(PathInfo.RootPath, "data");
			string text = Directory.EnumerateFiles(Path.GetDirectoryName(PathInfo.RootPath), "*.cmsproj", SearchOption.TopDirectoryOnly).FirstOrDefault();
			string version = "9999.9999.9999";
			if (text != null)
			{
				try
				{
					StressEventSource.Instance.RestoreBeginFetchVersion(id, PathInfo.RootPath, project.Info.Id);
					using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
					sqliteConnection.Open();
					using DbCommand dbCommand = sqliteConnection.CreateCommand("SELECT value FROM \"project_infos\" WHERE key='Version'");
					using DbDataReader dbDataReader = dbCommand.ExecuteReader();
					dbDataReader.Read();
					version = dbDataReader.GetString(0);
					StressEventSource.Instance.RestoreFoundVersion(id, PathInfo.RootPath, project.Info.Id, version);
				}
				catch (Exception ex)
				{
					StressEventSource.Instance.RestoreFoundVersionError(id, PathInfo.RootPath, project.Info.Id, ex.ToString());
				}
			}
			IMethodWrapper wrapper = dataRuntimeConfig.GetMethodWrapper();
			string[] array;
			using (DbConnection conn = dataRuntimeConfig.GetDbConnection(null))
			{
				await conn.OpenAsync();
				array = sets;
				foreach (string item in array)
				{
					if (item.EndsWith("_project") && File.Exists(Path.Combine(Path.Combine(dir, item.Split('_')[1]), ".struct.sql")) && Version.Parse(version) < Version.Parse("2.4.0"))
					{
						StressEventSource.Instance.RestoreVersionLowThan240(id, PathInfo.RootPath, project.Info.Id, version);
						throw new Exception("备份包含插件数据，不支持" + version + "版本的插件数据还原");
					}
					string sql = "DROP DATABASE " + wrapper.Quto(item);
					try
					{
						StressEventSource.Instance.RestoreDropingDatabase(id, PathInfo.RootPath, project.Info.Id, item);
						await conn.ExecuteNonQueryAsync(sql, null, 60000);
						StressEventSource.Instance.RestoreDropedDatabase(id, PathInfo.RootPath, project.Info.Id, item);
					}
					catch (Exception ex2)
					{
						StressEventSource.Instance.RestoreDropeDatabaseError(id, PathInfo.RootPath, project.Info.Id, item, ex2.ToString());
					}
				}
			}
			array = sets;
			foreach (string item in array)
			{
				using (DbConnection conn = dataRuntimeConfig.GetDbConnection(null))
				{
					await conn.OpenAsync();
					string sql2 = "CREATE DATABASE " + wrapper.Quto(item);
					try
					{
						StressEventSource.Instance.RestoreCreatingDatabase(id, PathInfo.RootPath, project.Info.Id, item);
						await conn.ExecuteNonQueryAsync(sql2, null, 60000);
						StressEventSource.Instance.RestoreCreatedDatabase(id, PathInfo.RootPath, project.Info.Id, item);
					}
					catch (Exception ex3)
					{
						StressEventSource.Instance.RestoreCreateDatabaseError(id, PathInfo.RootPath, project.Info.Id, item, ex3.ToString());
					}
				}
				using (DbConnection conn = dataRuntimeConfig.GetDbConnection(item))
				{
					try
					{
						await conn.OpenAsync();
					}
					catch (Exception ex4)
					{
						StressEventSource.Instance.OpenConnectionFail(id, PathInfo.RootPath, item, ex4.ToString());
						goto end_IL_07f7;
					}
					string path = Path.Combine(dir, item.Split('_')[1]);
					string path2 = Path.Combine(path, ".struct.sql");
					string dataPath = Path.Combine(path, ".data.sql");
					bool flag = File.Exists(path2);
					StressEventSource.Instance.RestoreStructState(id, PathInfo.RootPath, project.Info.Id, item, flag);
					if (flag)
					{
						try
						{
							string sql3 = File.ReadAllText(path2);
							await DataStoreHelper.ExecuteNonQueryAsync(conn, sql3, 300, showError: true, logger);
						}
						catch (Exception ex5)
						{
							StressEventSource.Instance.RestoreStructExecuteFail(id, PathInfo.RootPath, project.Info.Id, ex5.ToString());
							throw;
						}
					}
					IList<TableRef> list = DatabaseHelper.SortTable(new DatabaseReader(conn)
					{
						Owner = item
					}.AllTables());
					foreach (TableRef item2 in list)
					{
						string sql4 = "DELETE FROM " + wrapper.Quto(item2.Table.Name);
						try
						{
							StressEventSource.Instance.RestoreDeletingTable(id, PathInfo.RootPath, project.Info.Id, item, item2.Table.Name);
							int affectRows = await conn.ExecuteNonQueryAsync(sql4, null, 60000);
							StressEventSource.Instance.RestoreDeletedTable(id, PathInfo.RootPath, project.Info.Id, item, item2.Table.Name, affectRows);
						}
						catch (Exception ex6)
						{
							StressEventSource.Instance.RestoreDeleteTableError(id, PathInfo.RootPath, project.Info.Id, item, item2.Table.Name, ex6.ToString());
						}
					}
					bool flag2 = File.Exists(dataPath);
					StressEventSource.Instance.RestoreDataState(id, PathInfo.RootPath, project.Info.Id, item, flag2);
					if (flag2)
					{
						using FileStream s = File.OpenRead(dataPath);
						using StreamReader sr = new StreamReader(s);
						await DataStoreHelper.PagingExecuteNonQueryAsync(conn, sr, 300, logger);
					}
					goto IL_0d2e;
					end_IL_07f7:;
				}
				continue;
				IL_0d2e:
				if (KnowsDbCode.IsMysql(dataRuntimeConfig.EngineCode) || KnowsDbCode.IsMariaDB(dataRuntimeConfig.EngineCode))
				{
					using DbConnection conn = dataRuntimeConfig.GetDbConnection(null);
					await conn.ExecuteNonQueryAsync("FLUSH TABLE;", null, 300);
				}
			}
			return new RestoreResultItem
			{
				Id = id,
				Operators = new List<IRestoreResult>
				{
					new RestoreOneOperator
					{
						Succeed = true,
						OperatorName = "Restore full data"
					}
				}
			};
		}
		catch (Exception ex7)
		{
			StressEventSource.Instance.RestoreError(id, PathInfo.RootPath, ex7.ToString());
			return new RestoreResultItem
			{
				Id = id,
				Operators = new List<IRestoreResult>
				{
					new RestoreOneOperator
					{
						Succeed = false,
						OperatorName = "Restore full data"
					}
				}
			};
		}
	}
}
