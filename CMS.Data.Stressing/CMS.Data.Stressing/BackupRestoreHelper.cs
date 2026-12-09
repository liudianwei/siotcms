using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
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

public class BackupRestoreHelper
{
	private readonly IProjectAccessor _projectAccessor;

	private readonly IDataRuntimeConfig _dataRuntimeConfig;

	private readonly IEnumerable<IBackupPackageFactory> dataPackageFactories;

	private readonly IProjectFile _projectFile;

	private readonly ILogger<BackupRestoreHelper> logger;

	public static event OnCleaned? Cleaned;

	public static event OnBackuped? Backuped;

	public static event OnRestored? Restored;

	public BackupRestoreHelper(IProjectAccessor projectAccessor, IDataRuntimeConfig dataRuntimeConfig, IEnumerable<IBackupPackageFactory> dataPackageFactories, IProjectFile projectFile, ILogger<BackupRestoreHelper> logger)
	{
		_projectAccessor = projectAccessor;
		_dataRuntimeConfig = dataRuntimeConfig;
		this.dataPackageFactories = dataPackageFactories;
		_projectFile = projectFile;
		this.logger = logger;
	}

	public async Task<UnpackResult> UnpackAsync(string sourceFilePath, bool overwriteInfo, CMS.Project.Project project, IServiceProvider serviceProvider, UnPackInput input, RestoreMode restoreMode, Predicate<string> filter = null)
	{
		string tempPath = sourceFilePath;
		List<RestoreResultItem> items = new List<RestoreResultItem>();
		if (input == UnPackInput.Zip)
		{
			if (!File.Exists(sourceFilePath))
			{
				throw new FileNotFoundException(sourceFilePath);
			}
			if (Path.GetExtension(sourceFilePath) != ".cmsbak")
			{
				throw new ArgumentException(Path.GetExtension(sourceFilePath) + " is invalid");
			}
			tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(tempPath);
			ZipFile.ExtractToDirectory(sourceFilePath, tempPath);
		}
		string path = Path.Combine(tempPath, "data.design");
		if (!File.Exists(path))
		{
			tempPath = Path.Combine(tempPath, "data");
			path = Path.Combine(tempPath, "data.design");
		}
		Directory.GetDirectories(tempPath, "*", SearchOption.TopDirectoryOnly).ToDictionary(Path.GetFileName);
		string json = File.ReadAllText(path);
		DataBackupModel designModel = JsonSerializer.Deserialize<DataBackupModel>(json);
		if (designModel.BackupVersion != "V1")
		{
			throw new Exception("当前备份数据只能在2.12或更早之前的版本进行还原，请使用新的备份数据");
		}
		string path2 = Directory.GetFiles(Path.GetDirectoryName(tempPath), "*.cmsproj", SearchOption.TopDirectoryOnly).FirstOrDefault();
		string originProjectId = GetOriginProjectId(path2, Path.GetDirectoryName(tempPath));
		if (designModel.IncludePackageIds == null)
		{
			await UnpackFilesAsync(tempPath, serviceProvider);
		}
		else
		{
			List<IBackupPackageFactory> list = dataPackageFactories.Where((IBackupPackageFactory x) => designModel.IncludePackageIds.Contains(x.Id)).DistinctBy((IBackupPackageFactory x) => x.Id).ToList();
			if (filter != null)
			{
				list = list.Where((IBackupPackageFactory x) => filter(x.Id)).ToList();
			}
			foreach (IBackupPackageFactory item2 in list)
			{
				DataPackage dataPackage = item2.CreateDataPackage(new ProjectIdentity(project.Info.Id, project.FilePath), PathInfo.CreateByRoot(tempPath));
				dataPackage.OriginProjectId = originProjectId;
				dataPackage.Project = project;
				items.Add(await dataPackage.RestoreAsync(serviceProvider, restoreMode));
			}
			if (designModel.MigrationInfos != null && designModel.MigrationInfos.Count != 0)
			{
				foreach (IEFDataProvider item in serviceProvider.GetServices<IEFDataProvider>())
				{
					MigrationInfo migrationInfo = designModel.MigrationInfos.FirstOrDefault((MigrationInfo x) => x.ProviderName == item.ProviderName);
					if (migrationInfo != null)
					{
						item.Restore(project.Info, migrationInfo.Items);
					}
				}
			}
		}
		UnpackResult result = new UnpackResult(items);
		Restored?.Invoke(project, sourceFilePath, result);
		return result;
	}

	public async Task ClearAsync(IEnumerable<string> ids, CMS.Project.Project project, IServiceProvider provider, bool all)
	{
		provider.GetRequiredService<IDataRuntimeConfig>();
		foreach (IBackupPackageFactory item in dataPackageFactories.Where((IBackupPackageFactory x) => ids.Contains(x.Id)))
		{
			DataPackage dataPackage = item.CreateDataPackage(new ProjectIdentity(project.Info.Id, project.FilePath), default);
			dataPackage.All = all;
			await dataPackage.ClearAsync(provider);
		}
		Cleaned?.Invoke(project, ids);
	}

	public static List<string> GetFillingAggrage(string dbPath)
	{
		using SqliteConnection sqliteConnection = new SqliteConnection(new SqliteConnectionStringBuilder
		{
			DataSource = dbPath,
			Pooling = false
		}.ConnectionString);
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = "SELECT id from filing_tables UNION ALL SELECT id from aggregate_tables";
		List<string> list = new List<string>();
		using (SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader())
		{
			while (sqliteDataReader.Read())
			{
				list.Add(sqliteDataReader.GetString(0));
			}
		}
		return list;
	}

	private static string GetOriginProjectId(string path, string dir)
	{
		try
		{
			using SqliteConnection sqliteConnection = new SqliteConnection(new SqliteConnectionStringBuilder
			{
				DataSource = path,
				Pooling = false
			}.ConnectionString);
			sqliteConnection.Open();
			using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
			sqliteCommand.CommandText = "SELECT value FROM \"project_infos\" WHERE key='Id'";
			return sqliteCommand.ExecuteScalar()?.ToString();
		}
		catch (Exception)
		{
			try
			{
				return File.ReadAllText(Path.Combine(dir, "id"));
			}
			catch (Exception)
			{
			}
			return null;
		}
	}

	public async Task<string> PackAsync(string outputPath, IEnumerable<string> ids, CMS.Project.Project project, IServiceProvider provider, PackMode packMode = PackMode.Zip, bool hasProjectFile = false, bool all = false)
	{
		if (!Directory.Exists(outputPath))
		{
			Directory.CreateDirectory(outputPath);
		}
		string tempPath = Path.Combine(Path.GetTempPath() + Guid.NewGuid().ToString("N"));
		string zipPath = tempPath;
		Directory.CreateDirectory(tempPath);
		if (hasProjectFile)
		{
			File.Copy(project.FilePath, Path.Combine(tempPath, Path.GetFileName(project.FilePath)), overwrite: true);
		}
		tempPath = Path.Combine(tempPath, "data");
		string dataFolder = Path.Combine(tempPath, ".data");
		string structFolder = Path.Combine(tempPath, ".struct");
		if (!Directory.Exists(dataFolder))
		{
			Directory.CreateDirectory(dataFolder);
		}
		if (!Directory.Exists(structFolder))
		{
			Directory.CreateDirectory(structFolder);
		}
		Directory.CreateDirectory(tempPath);
		List<string> includeIds = new List<string>();
		foreach (IBackupPackageFactory unit in dataPackageFactories)
		{
			bool flag = ids.Contains(unit.Id);
			BackupMode mode = BackupMode.Default;
			if (!flag)
			{
				if (unit is InfluxPackageFactory)
				{
					continue;
				}
				mode = BackupMode.OnlyStruct;
			}
			if (all)
			{
				mode = BackupMode.Full;
			}
			DataPackage dataPackage = unit.CreateDataPackage(new ProjectIdentity(project.Info.Id, project.FilePath), new PathInfo(tempPath, dataFolder, structFolder));
			dataPackage.All = all;
			await dataPackage.BackupAsync(provider, mode);
			includeIds.Add(unit.Id);
		}
		IDataRuntimeConfig requiredService = provider.GetRequiredService<IDataRuntimeConfig>();
		string path = Path.Combine(tempPath, "data.design");
		File.WriteAllText(Path.Combine(Path.GetDirectoryName(tempPath), "id"), project.Info.Id);
		List<MigrationInfo> list = new List<MigrationInfo>();
		foreach (IEFDataProvider service in provider.GetServices<IEFDataProvider>())
		{
			MigrationInfo migrationInfo = new MigrationInfo
			{
				ProviderName = service.ProviderName,
				TableName = service.EFMigrationTableName
			};
			try
			{
				migrationInfo.Items = service.GetMigrationItems(project.Info);
			}
			catch (Exception exception)
			{
				logger.LogError(exception, "Fail to get provider {provider} table {table} migrations items", service.ProviderName, service.EFMigrationTableName);
				migrationInfo.HasException = true;
			}
			list.Add(migrationInfo);
		}
		string contents = JsonSerializer.Serialize(new DataBackupModel
		{
			DataSourceProviderName = requiredService.EngineCode,
			IncludePackageIds = includeIds,
			MigrationInfos = list,
			BackupVersion = "V1"
		});
		File.WriteAllText(path, contents);
		switch (packMode)
		{
		case PackMode.Zip:
		{
			string text = Path.Combine(outputPath, $"{project.Name}_{DateTime.Now:yyyyMMddhhmmss}{".cmsbak"}");
			ZipFile.CreateFromDirectory(zipPath, text, CompressionLevel.Fastest, includeBaseDirectory: false);
			Directory.Delete(zipPath, recursive: true);
			Backuped?.Invoke(project, text, ids);
			return text;
		}
		case PackMode.Copy:
			foreach (string item in Directory.EnumerateFileSystemEntries(zipPath))
			{
				if (Directory.Exists(item))
				{
					CopyDirectory(item, Path.Combine(outputPath, Path.GetFileName(item)));
				}
				else if (File.Exists(item))
				{
					File.Copy(item, Path.Combine(outputPath, Path.GetFileName(item)), overwrite: true);
				}
			}
			Backuped?.Invoke(project, outputPath, ids);
			return outputPath;
		default:
			throw new NotSupportedException(packMode.ToString());
		}
	}

	public static void CopyDirectory(string sourceDirectory, string targetDirectory)
	{
		if (!Directory.Exists(sourceDirectory))
		{
			throw new DirectoryNotFoundException("Source directory does not exist or could not be found: " + sourceDirectory);
		}
		if (!Directory.Exists(targetDirectory))
		{
			Directory.CreateDirectory(targetDirectory);
		}
		string[] files = Directory.GetFiles(sourceDirectory);
		foreach (string text in files)
		{
			string destFileName = Path.Combine(targetDirectory, Path.GetFileName(text));
			File.Copy(text, destFileName, overwrite: true);
		}
		files = Directory.GetDirectories(sourceDirectory);
		foreach (string text2 in files)
		{
			string targetDirectory2 = Path.Combine(targetDirectory, Path.GetFileName(text2));
			CopyDirectory(text2, targetDirectory2);
		}
	}

	[Obsolete]
	public Task PackFilesAsync(string targetPath)
	{
		return PackFilesAsync(targetPath, new List<DataPackage>(1)
		{
			new FullDataStore("full", "full", new PathInfo(targetPath, targetPath, targetPath))
		});
	}

	public async Task PackFilesAsync(string targetPath, List<DataPackage> stores)
	{
		string id = Guid.NewGuid().ToString("N");
		StressEventSource.Instance.BeginBackup(id, targetPath);
		try
		{
			CMS.Project.Project project = await _projectAccessor.GetProjectAsync();
			StressEventSource.Instance.BackupProjectInfo(id, targetPath, project.Name, project.Info.Version, project.Info.Id);
			string[] projectSets = ProjectSetHelper.GetProjectSets(project.Info.Id);
			string dir = Path.Combine(targetPath, "data");
			if (KnowsDbCode.IsSqlite(_dataRuntimeConfig.EngineCode))
			{
				string[] array = projectSets;
				foreach (string text in array)
				{
					string filePath = _dataRuntimeConfig.GetCurrentProvider().GetFilePath(text);
					string text2 = Path.Combine(targetPath, text);
					StressEventSource.Instance.SqliteCoping(id, targetPath, filePath, text2);
					try
					{
						File.Copy(filePath, text2, overwrite: true);
						StressEventSource.Instance.SqliteCopyed(id, targetPath, filePath, text2);
					}
					catch (Exception ex)
					{
						StressEventSource.Instance.SqliteCopyError(id, targetPath, filePath, text2, ex.ToString());
						throw;
					}
				}
			}
			else
			{
				Directory.CreateDirectory(dir);
				StressEventSource.Instance.CreatedTempDirectory(id, targetPath, dir);
				string dataFolder = Path.Combine(dir, ".data");
				string structFolder = Path.Combine(dir, ".struct");
				string[] array2 = projectSets;
				foreach (string text3 in array2)
				{
					using DbConnection conn = _dataRuntimeConfig.GetDbConnection(text3);
					try
					{
						conn.Open();
					}
					catch (Exception ex2)
					{
						StressEventSource.Instance.OpenConnectionFail(id, targetPath, text3, ex2.ToString());
						goto end_IL_0267;
					}
					IList<DatabaseTable> list = new DatabaseReader(conn)
					{
						Owner = text3
					}.AllTables();
					StressEventSource.Instance.FoundTables(id, targetPath, text3, string.Join(", ", list.Select((DatabaseTable x) => x.Name)));
					await DataStoreHelper.BackupAsync(id, new PathInfo(dir, dataFolder, structFolder), list, conn, _dataRuntimeConfig, null, logger);
					end_IL_0267:;
				}
			}
			DataBackupModel dataBackupModel = new DataBackupModel
			{
				DataSourceProviderName = _dataRuntimeConfig.EngineCode
			};
			dataBackupModel.IncludePackageIds = ((stores != null) ? stores.Select((DataPackage x) => x.Id).ToList() : null);
			DataBackupModel value = dataBackupModel;
			File.WriteAllText(Path.Combine(targetPath, "data.design"), JsonSerializer.Serialize(value));
			StressEventSource.Instance.EndBackup(id, targetPath, _dataRuntimeConfig.EngineCode);
		}
		catch (Exception ex3)
		{
			StressEventSource.Instance.BackupError(id, targetPath, ex3.ToString());
			throw;
		}
	}

	[Obsolete]
	public Task UnpackFilesAsync(string sourcePath, IServiceProvider serviceProvider)
	{
		return new FullDataStore("____full____", "full", new PathInfo(sourcePath, sourcePath, sourcePath)).RestoreAsync(serviceProvider);
	}
}
