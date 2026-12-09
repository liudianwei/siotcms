using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.DataPersistence;
using CMS.DataPersistence.Data;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Builder;
using CMS.Framework.DataPipline.Const;
using CMS.Framework.DataPipline.DataProcessingUnitImpl;
using CMS.Framework.DataPipline.DataSourceImpl;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.DataPipline.Models.Metadata;
using CMS.Framework.DataPipline.Services;
using CMS.Framework.Variable;
using CMS.Project.Abstractions;
using CMS.Unit.Alarm.Models;
using CMS.Unit.Data.Core.DataPoolImpl;
using CMS.Unit.Data.Core.DataProcessingUnitImpl;
using CMS.Unit.Data.Core.DataSourceImpl;
using CMS.Unit.Data.Core.Models.Metadata;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Jobs;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.DataConfig.Repository.Abstractions;
using CMS.Unit.Debugs.Abstractions;
using CMS.Unit.Debugs.DataSourceImpl;
using CMS.Unit.Peripheral;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;

namespace CMS.Unit.DataConfig;

public class FilingTableService : DataTableServiceBase, IFilingTableService, IDataTableServiceBase
{
	private const string CleanupBackupJobPrefix = "CleanupBackupJob";

	private static ConcurrentDictionary<string, Timer> _dicTimer = new ConcurrentDictionary<string, Timer>();

	private readonly IFilingTableRepository _filingTableRepository;

	private readonly IAggregateTableService _aggregateTableService;

	private readonly DataPipelineFactory _dataPipelineFactory;

	private readonly DataPipelineBuilder _dataPipelineBuilder;

	private readonly IDataRuntimeConfig dataRuntimeConfig;

	private readonly IProjectAccessor projectAccessor;

	private readonly DataPipelineService _dataPipelineService;

	private readonly IDataConfigService _dataConfigService;

	private readonly IDataSourceProvider _dataSourceProvider;

	private readonly ILogger<FilingTableService> _logger;

	private readonly DataOperatorHelper _dataOperatorHelper;

	private readonly IEnumerable<ITableColumnsFilter> tableColumnsFilters;

	private readonly MigrationBlacklists migrationBlacklists;

	private readonly IEnumerable<IDataMigrationProvider> dataMigrationProviders;

	private readonly IMemoryCache _cache;

	private static CancellationTokenSource _fieldsCts = new CancellationTokenSource();

	public FilingTableService(IFilingTableRepository filingTableRepository, IAggregateTableService aggregateTableService, DataPipelineFactory dataPipelineFactory, DataPipelineBuilder dataPipelineBuilder, IProjectAccessor projectAccessor, DataPipelineService dataPipelineService, IDataConfigService dataConfigService, IDataRuntimeConfig dataRuntimeConfig, IDataSourceProvider dataSourceProvider, ILogger<FilingTableService> logger, DataOperatorHelper dataOperatorHelper, IEnumerable<ITableColumnsFilter> tableColumnsFilters, MigrationBlacklists migrationBlacklists, IEnumerable<IDataMigrationProvider> dataMigrationProviders, PubSubClient pubSubClient, IMemoryCache cache)
		: base(dataRuntimeConfig, projectAccessor, pubSubClient)
	{
		this.projectAccessor = projectAccessor;
		this.dataRuntimeConfig = dataRuntimeConfig;
		_filingTableRepository = filingTableRepository;
		_aggregateTableService = aggregateTableService;
		_dataPipelineFactory = dataPipelineFactory;
		_dataPipelineBuilder = dataPipelineBuilder;
		_dataPipelineService = dataPipelineService;
		_dataConfigService = dataConfigService;
		_dataSourceProvider = dataSourceProvider;
		_logger = logger;
		_dataOperatorHelper = dataOperatorHelper;
		this.tableColumnsFilters = tableColumnsFilters;
		this.migrationBlacklists = migrationBlacklists;
		this.dataMigrationProviders = dataMigrationProviders;
		_cache = cache;
	}

	public async Task<FilingTable?> GetFilingTableAsync(Guid id)
	{
		return await _filingTableRepository.FindAsync(id);
	}

	public async Task<IEnumerable<FilingTable>> GetFilingTablesAsync()
	{
		return await _filingTableRepository.GetAllAsync();
	}

	public async Task<List<FilingTable>> GetFilingTablesAsync(Guid folderId)
	{
		return await _filingTableRepository.GetFilingTablesAsync(folderId);
	}

	public async Task<FilingTable> AddFilingTableAsync(Guid folderId, string name, int sort, Action<FilingTable>? settings = null)
	{
		await _dataConfigService.ReorderAsync(folderId, null, sort);
		FilingTable filingTable = new FilingTable
		{
			Id = Guid.NewGuid(),
			Name = name,
			FolderId = folderId,
			CreateDateTime = DateTime.Now,
			Sort = sort,
			Enable = true
		};
		settings?.Invoke(filingTable);
		await _filingTableRepository.AddAsync(filingTable);
		await DataMigratorHelper.RunDefaultMigratorAsync(projectAccessor, dataRuntimeConfig.GetCurrentProvider(), filingTable.Id.ToString(), _logger, filingTable.TableType);
		return filingTable;
	}

	public async Task<bool> SwitchAsync(Guid filingTableId)
	{
		FilingTable filingTable = await _filingTableRepository.FindAsync(filingTableId);
		if (filingTable == null)
		{
			throw new Exception("Filing table is not found!");
		}
		filingTable.Enable = !filingTable.Enable;
		await _filingTableRepository.UpdateAsync(filingTable);
		return filingTable.Enable;
	}

	public async Task CleanupAsync(Guid filingTableId)
	{
		FilingTable filingTable = await _filingTableRepository.FindAsync(filingTableId);
		if (filingTable == null)
		{
			throw new Exception("Filing table is not found!");
		}
		string text = (await projectAccessor.GetProjectAsync()).Info.Id.ToLower();
		string database = text + "_data";
		await _dataOperatorHelper.CleanUpAsync(new CleanInput
		{
			Database = database,
			KeepsFunction = (DateTime _) => _,
			Table = filingTable.Id.ToString(),
			ProjectId = text,
			CleanAll = true
		});
	}

	public async Task<FilingTable> RenameFilingTableAsync(Guid filingTableId, string name)
	{
		FilingTable filingTable = await _filingTableRepository.FindAsync(filingTableId);
		if (filingTable == null)
		{
			throw new Exception("Filing table is not found!");
		}
		filingTable.Name = name;
		await _filingTableRepository.UpdateAsync(filingTable);
		return filingTable;
	}

	public Task<List<FilingTableField>> GetFilingTableFieldsAsync(Guid filingTableId, bool queryHeader)
	{
		return GetFilingTableFieldsAsync(filingTableId, queryHeader, throwEx: true);
	}

	public async Task<List<FilingTableField>?> GetFilingTableFieldsAsync(Guid filingTableId, bool queryHeader, bool throwEx)
	{
		string cacheKey = $"filingTableFields:{filingTableId}:{queryHeader}";
		if (!_cache.TryGetValue<List<FilingTableField>>(cacheKey, out List<FilingTableField> fields))
		{
			FilingTable filingTable = await _filingTableRepository.FindAsync(filingTableId);
			if (filingTable != null)
			{
				fields = await _filingTableRepository.GetFilingTableFieldsAsync(filingTableId);
				if (queryHeader)
				{
					if (filingTable.ExtendedHeaders != null && filingTable.TableType != FilingTableTypes.Business)
					{
						int num = 0;
						foreach (string item in filingTable.ExtendedHeaders.Reverse())
						{
							fields.Add(new FilingTableField
							{
								Id = item,
								Sort = -num,
								IsSystemField = true,
								FieldName = item,
								FieldType = ("记录时间".Equals(item) ? FieldType.日期 : FieldType.文本)
							});
							num++;
						}
					}
					FilingTableFieldsSupplement(filingTableId, filingTable, ref fields);
				}
			}
			MemoryCacheEntryOptions options = new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromMinutes(2.0)).AddExpirationToken(new CancellationChangeToken(_fieldsCts.Token));
			_cache.Set(cacheKey, fields, options);
		}
		if (throwEx && fields == null)
		{
			throw new Exception("Filing table is not found!");
		}
		return fields;
	}

	public void ClearFilingTableFieldsCache()
	{
		CancellationTokenSource cancellationTokenSource = Interlocked.Exchange(ref _fieldsCts, new CancellationTokenSource());
		cancellationTokenSource.Cancel();
		cancellationTokenSource.Dispose();
	}

	public async Task<List<FilingTableField>> GetFilingTableFieldsAsync(string[] relativeFieldIds)
	{
		return await _filingTableRepository.GetFilingTableFieldsAsync(relativeFieldIds);
	}

	public async Task<FilingTableField?> GetFilingTableFieldAsync(string id)
	{
		return await _filingTableRepository.GetFilingTableFieldAsync(id);
	}

	public async Task<List<FilingTableTrigger>> GetFilingTableTriggersAsync(Guid filingTableId)
	{
		return await _filingTableRepository.GetFilingTableTriggersAsync(filingTableId);
	}

	public async Task SetFilingTableFieldsAsync(Guid filingTableId, List<FilingTableField> filingTableFields)
	{
		await SetFilingTableFieldsAsync(filingTableId, filingTableFields, deleteNotExists: true);
	}

	public async Task SetFilingTableFieldsAsync(Guid filingTableId, List<FilingTableField> filingTableFields, bool deleteNotExists)
	{
		FilingTable filingTable = await _filingTableRepository.FindAsync(filingTableId);
		if (filingTable == null)
		{
			throw new Exception("Filing table is not found!");
		}
		if (filingTableFields == null)
		{
			throw new ArgumentNullException("filingTableFields");
		}
		if (filingTableFields.Any((FilingTableField o) => "记录时间".Equals(o.FieldName)))
		{
			throw new Exception("[记录时间]字段已存在");
		}
		List<FilingTableField> prevFilingTableFields = await _filingTableRepository.GetFilingTableFieldsAsync(filingTableId);
		FormulaUpdate(prevFilingTableFields, filingTableFields);
		List<FilingTableField> olds = prevFilingTableFields.Select((FilingTableField x) => x.Clone()).ToList();
		List<FilingTableField> deleteFilingTableFields = new List<FilingTableField>();
		List<FilingTableField> updateFilingTableFields = new List<FilingTableField>();
		List<FilingTableField> addFilingTableFields = new List<FilingTableField>();
		prevFilingTableFields.ForEach((FilingTableField item) =>
		{
			FilingTableField filingTableField = filingTableFields.FirstOrDefault((FilingTableField o) => o.Id == item.Id);
			if (filingTableField == null)
			{
				deleteFilingTableFields.Add(item);
			}
			else
			{
				if (item.FieldType != filingTableField.FieldType)
				{
					throw new Exception("字段" + item.FieldName + "类型不一致");
				}
				item.Formula = filingTableField.Formula;
				item.AssociatedVariable = filingTableField.AssociatedVariable;
				item.FieldName = filingTableField.FieldName;
				item.FieldType = filingTableField.FieldType;
				item.FilingTableId = filingTableField.FilingTableId;
				item.Sort = filingTableField.Sort;
				item.Remark = filingTableField.Remark;
				item.Length = filingTableField.Length;
				item.Order = filingTableField.Order;
				item.DefaultValue = filingTableField.DefaultValue;
				item.IsIndex = filingTableField.IsIndex;
				item.Nullable = filingTableField.Nullable;
				updateFilingTableFields.Add(item);
			}
		});
		filingTableFields.ForEach((FilingTableField item) =>
		{
			if (string.IsNullOrWhiteSpace(item.Id) || !prevFilingTableFields.Any((FilingTableField o) => o.Id == item.Id))
			{
				addFilingTableFields.Add(new FilingTableField
				{
					Id = FilingTableField.GeneId(),
					Formula = item.Formula,
					AssociatedVariable = item.AssociatedVariable,
					FieldName = item.FieldName,
					FilingTableId = item.FilingTableId,
					FieldType = item.FieldType,
					Sort = item.Sort,
					Remark = item.Remark,
					DefaultValue = item.DefaultValue,
					Nullable = item.Nullable,
					IsIndex = item.IsIndex,
					Length = item.Length,
					Order = item.Order
				});
			}
		});
		FormulaExchange(updateFilingTableFields.Concat(addFilingTableFields).ToList());
		if (deleteNotExists)
		{
			await _filingTableRepository.DeleleFilingTableFieldsAsync(deleteFilingTableFields);
		}
		await _filingTableRepository.AddFilingTableFieldsAsync(addFilingTableFields);
		await _filingTableRepository.UpdateFilingTableFieldsAsync(updateFilingTableFields);
		if (deleteNotExists && !string.IsNullOrWhiteSpace(filingTable.UniqueColumnId) && deleteFilingTableFields.Any((FilingTableField o) => o.FieldName == filingTable.UniqueColumnId))
		{
			filingTable.UniqueColumnId = null;
			await _filingTableRepository.UpdateAsync(filingTable);
		}
		await _filingTableRepository.GetFilingTableFieldsAsync(filingTableId);
		await SyncTableAsync(filingTableId, olds.Select((FilingTableField x) => DataMigratorHelper.ConvertToMig(x, dataMigrationProviders, filingTableId.ToString())));
	}

	private async Task SyncTableAsync(Guid aggregateTableId, IEnumerable<MigrateFillingField>? olds = null)
	{
		if (!Enumerable.Contains(await migrationBlacklists.GetBlacklistIdsAsync(), aggregateTableId.ToString()))
		{
			FilingTable table = await _filingTableRepository.FindAsync(aggregateTableId);
			List<MigrateFillingField> additionFields = new List<MigrateFillingField> { DataMigratorHelper.ModelTimeField(dataMigrationProviders, aggregateTableId.ToString()) };
			if (table.TableType == FilingTableTypes.Business)
			{
				additionFields.Clear();
				additionFields.AddRange(DataMigratorHelper.BusinessModelTimeField(dataMigrationProviders, aggregateTableId.ToString()));
			}
			if (olds == null)
			{
				olds = Enumerable.Empty<MigrateFillingField>();
			}
			List<FilingTableField> source = await _filingTableRepository.GetFilingTableFieldsAsync(aggregateTableId);
			await DataMigratorHelper.RunMigratorAsync(projectAccessor, dataRuntimeConfig.GetCurrentProvider(), aggregateTableId.ToString(), (from x in source
				orderby x.Sort
				select DataMigratorHelper.ConvertToMig(x, dataMigrationProviders, aggregateTableId.ToString())).Concat(additionFields), olds.Concat(additionFields), _logger, table.TableType, table.TableType == FilingTableTypes.Business);
		}
	}

	public async Task SetFilingTableTriggersAsync(Guid filingTableId, List<FilingTableTrigger> filingTableTriggers)
	{
		if (await _filingTableRepository.FindAsync(filingTableId) == null)
		{
			throw new Exception("Filing table is not found!");
		}
		if (filingTableTriggers == null)
		{
			throw new ArgumentNullException("filingTableTriggers");
		}
		List<FilingTableTrigger> filingTableTriggers2 = await _filingTableRepository.GetFilingTableTriggersAsync(filingTableId);
		await _filingTableRepository.DeleteFilingTableTriggersAsync(filingTableTriggers2);
		await _filingTableRepository.AddFilingTableTriggersAsync(filingTableTriggers);
	}

	public async Task SetFilingTableCacheConfigAsync(Guid filingTableId, bool enableCache, int quantityLimit, int timeSpanLimit, TimeUnit timeSpanLimitUnit, string clearCache)
	{
		FilingTable filingTable = await _filingTableRepository.FindAsync(filingTableId);
		if (filingTable == null)
		{
			throw new Exception("Filing table is not found!");
		}
		filingTable.CacheConfig_EnableCache = enableCache;
		filingTable.CacheConfig_QuantityLimit = quantityLimit;
		filingTable.CacheConfig_TimeSpanLimit = timeSpanLimit;
		filingTable.CacheConfig_TimeSpanLimitUnit = timeSpanLimitUnit;
		filingTable.CacheConfig_ClearCache = clearCache;
		await _filingTableRepository.UpdateAsync(filingTable);
	}

	public async Task SetFilingTableStorageConfigAsync(Guid filingTableId, bool enableClear, int retentionValue, TimeUnit retentionUnit, bool backupBeforeClear, string? backupPath)
	{
		FilingTable filingTable = await _filingTableRepository.FindAsync(filingTableId);
		if (filingTable == null)
		{
			throw new Exception("Filing table is not found!");
		}
		filingTable.StorageConfig_EnableClear = enableClear;
		filingTable.StorageConfig_RetentionValue = retentionValue;
		filingTable.StorageConfig_RetentionUnit = retentionUnit;
		filingTable.StorageConfig_BackupBeforeClear = backupBeforeClear;
		filingTable.StorageConfig_BackupPath = backupPath ?? string.Empty;
		await _filingTableRepository.UpdateAsync(filingTable);
		if (filingTable.Enable)
		{
			await PushToStorageSettingsAsync(filingTable);
		}
	}

	private Task PushToDataPipelineAsync(FilingTable replicasTable)
	{
		if (KnowsDbCode.IsMysql(dataRuntimeConfig.EngineCode))
		{
			return PushToDataPipelineAsync<MySQLMetadataInfo, MySQLMetadataFieldInfo>(replicasTable, "MySQL", (MySQLMetadataInfo x) => new MySQLDataPoolConfig(Guid.NewGuid().ToString(), x));
		}
		if (KnowsDbCode.IsSqlServer(dataRuntimeConfig.EngineCode))
		{
			return PushToDataPipelineAsync<SqlServerMetadataInfo, SqlServerMetadataFieldInfo>(replicasTable, "SqlServer", (SqlServerMetadataInfo x) => new SqlServerDataPoolConfig(Guid.NewGuid().ToString(), x));
		}
		if (KnowsDbCode.IsMariaDB(dataRuntimeConfig.EngineCode))
		{
			return PushToDataPipelineAsync<MariaDbMetadataInfo, MariaDbMetadataFieldInfo>(replicasTable, "MariaDb", (MariaDbMetadataInfo x) => new MariaDbDataPoolConfig(Guid.NewGuid().ToString(), x));
		}
		if (KnowsDbCode.IsSqlite(dataRuntimeConfig.EngineCode))
		{
			return PushToDataPipelineAsync<SqliteMetadataInfo, SqliteMetadataFieldInfo>(replicasTable, "Sqlite", (SqliteMetadataInfo x) => new SqliteDataPoolConfig(Guid.NewGuid().ToString(), x));
		}
		if (KnowsDbCode.IsPostgreSql(dataRuntimeConfig.EngineCode))
		{
			return PushToDataPipelineAsync<PostgresMetadataInfo, PostgresMetadataFieldInfo>(replicasTable, "Postgres", (PostgresMetadataInfo x) => new PostgresDataPoolConfig(Guid.NewGuid().ToString(), x));
		}
		if (KnowsDbCode.IsOracle(dataRuntimeConfig.EngineCode))
		{
			return PushToDataPipelineAsync<OracleMetadataInfo, OracleMetadataFieldInfo>(replicasTable, "Oracle", (OracleMetadataInfo x) => new OracleDataPoolConfig(Guid.NewGuid().ToString(), x));
		}
		throw new NotSupportedException(dataRuntimeConfig.EngineCode);
	}

	private async Task PushToStorageSettingsAsync(FilingTable filingTable)
	{
		string text = (await projectAccessor.GetProjectAsync()).Info.Id.ToLower();
		string database = text + "_data";
		if (_dicTimer.ContainsKey("CleanupBackupJob" + filingTable.Id))
		{
			_dicTimer.Remove("CleanupBackupJob" + filingTable.Id, out var value);
			value?.Dispose();
		}
		if (!filingTable.StorageConfig_EnableClear)
		{
			return;
		}
		BackupJob item = (filingTable.StorageConfig_BackupBeforeClear ? new BackupJob(_dataSourceProvider, _dataOperatorHelper)
		{
			Input = new BackupInput
			{
				Database = database,
				Table = filingTable.Id.ToString(),
				KeepsFunction = (DateTime _) => _,
				ProjectId = text,
				BasePath = filingTable.StorageConfig_BackupPath
			}
		} : null);
		CleanJob item2 = new CleanJob(_dataSourceProvider, _dataOperatorHelper)
		{
			Input = new CleanInput
			{
				Database = database,
				Table = filingTable.Id.ToString(),
				KeepsFunction = (DateTime dt) => filingTable.GetRetainDateTime(dt),
				ProjectId = text
			}
		};
		TimeSpan dueTime = TimeSpan.FromMinutes(5.0);
		TimeSpan period = TimeSpan.MaxValue;
		SIOTPollingDataSource.TimerTimeSpanAdjustment(ref dueTime, ref period);
		Timer value2 = new Timer((object? state) =>
		{
			_ = DateTime.Now;
			Tuple<BackupJob, CleanJob> tuple = (Tuple<BackupJob, CleanJob>)state;
			tuple?.Item1?.Execute();
			tuple?.Item2?.Execute();
			if (_dicTimer.TryGetValue("CleanupBackupJob" + filingTable.Id, out Timer value3))
			{
				TimeSpan dueTime2 = TimeSpan.FromDays(1.0);
				TimeSpan period2 = TimeSpan.MaxValue;
				SIOTPollingDataSource.TimerTimeSpanAdjustment(ref dueTime2, ref period2);
				value3.Change(dueTime2, period2);
				_dicTimer["CleanupBackupJob" + filingTable.Id] = value3;
			}
		}, new Tuple<BackupJob, CleanJob>(item, item2), dueTime, period);
		_dicTimer.TryAdd("CleanupBackupJob" + filingTable.Id, value2);
	}

	public async Task<List<Guid>> DeleteFilingTableAsync(Guid filingTableId)
	{
		FilingTable filingTable = await _filingTableRepository.FindAsync(filingTableId);
		if (filingTable == null)
		{
			throw new Exception("Filing table is not found!");
		}
		List<Guid> deleted = new List<Guid>();
		IAggregateTableService aggregateTableService = _aggregateTableService;
		Guid? relativeTableId = filingTableId;
		foreach (AggregateTable item in await aggregateTableService.GetAggregateTablesAsync(null, relativeTableId))
		{
			IEnumerable<Guid> first = deleted;
			deleted = first.Concat(await _aggregateTableService.DeleteAggregateTableAsync(item)).ToList();
		}
		List<FilingTableField> filingTableFields = await _filingTableRepository.GetFilingTableFieldsAsync(filingTableId);
		await _filingTableRepository.DeleleFilingTableFieldsAsync(filingTableFields);
		List<FilingTableTrigger> list = await _filingTableRepository.GetFilingTableTriggersAsync(filingTableId);
		list.ForEach((FilingTableTrigger p) =>
		{
			_dataPipelineService.ReleasePipeline("Filing", p.Id.ToString());
		});
		await _filingTableRepository.DeleteFilingTableTriggersAsync(list);
		deleted.Add(filingTable.Id);
		await _filingTableRepository.DeleteAsync(filingTable);
		await DataMigratorHelper.RunDropAsync(projectAccessor, dataRuntimeConfig.GetCurrentProvider(), filingTableId.ToString());
		_ = (await projectAccessor.GetProjectAsync()).Info.Id.ToLower() + "_data";
		if (_dicTimer.ContainsKey("CleanupBackupJob" + filingTable.Id))
		{
			_dicTimer.Remove("CleanupBackupJob" + filingTable.Id, out var value);
			value?.Dispose();
		}
		return deleted;
	}

	public async Task<List<Guid>> DeleteFilingTableAsync(FilingTable filingTable)
	{
		List<Guid> deleted = new List<Guid>();
		IAggregateTableService aggregateTableService = _aggregateTableService;
		Guid? relativeTableId = filingTable.Id;
		foreach (AggregateTable item in await aggregateTableService.GetAggregateTablesAsync(null, relativeTableId))
		{
			IEnumerable<Guid> first = deleted;
			deleted = first.Concat(await _aggregateTableService.DeleteAggregateTableAsync(item)).ToList();
		}
		List<FilingTableField> filingTableFields = await _filingTableRepository.GetFilingTableFieldsAsync(filingTable.Id);
		await _filingTableRepository.DeleleFilingTableFieldsAsync(filingTableFields);
		List<FilingTableTrigger> list = await _filingTableRepository.GetFilingTableTriggersAsync(filingTable.Id);
		list.ForEach((FilingTableTrigger p) =>
		{
			_dataPipelineService.ReleasePipeline("Filing", p.Id.ToString());
		});
		await _filingTableRepository.DeleteFilingTableTriggersAsync(list);
		deleted.Add(filingTable.Id);
		await _filingTableRepository.DeleteAsync(filingTable);
		await DataMigratorHelper.RunDropAsync(projectAccessor, dataRuntimeConfig.GetCurrentProvider(), filingTable.Id.ToString());
		_ = (await projectAccessor.GetProjectAsync()).Info.Id.ToLower() + "_data";
		if (_dicTimer.ContainsKey("CleanupBackupJob" + filingTable.Id))
		{
			_dicTimer.Remove("CleanupBackupJob" + filingTable.Id, out var value);
			value?.Dispose();
		}
		return deleted;
	}

	public async Task<FilingTable> CreateReplicasAsync(Guid filingTableId, Guid? folderId = null)
	{
		FilingTable filingTable = await _filingTableRepository.FindAsync(filingTableId);
		if (filingTable == null)
		{
			throw new Exception("Aggregate table is not found!");
		}
		if ((await _filingTableRepository.GetFilingTableFieldsAsync(filingTableId)).Count == 0)
		{
			throw new Exception("该数据表字段配置为空，请先进行字段配置");
		}
		List<FilingTableField> filingTableFields = await _filingTableRepository.GetFilingTableFieldsAsync(filingTableId);
		List<FilingTableField> olds = filingTableFields.Select((FilingTableField x) => x.Clone()).ToList();
		List<FilingTableTrigger> filingTableTriggers = await _filingTableRepository.GetFilingTableTriggersAsync(filingTableId);
		string uniqueFieldName = string.Empty;
		if (!string.IsNullOrWhiteSpace(filingTable.UniqueColumnId))
		{
			FilingTableField filingTableField = filingTableFields.FirstOrDefault((FilingTableField o) => o.Id == filingTable.UniqueColumnId);
			if (filingTableField != null)
			{
				uniqueFieldName = filingTableField.FieldName;
			}
		}
		await _dataConfigService.ReorderAsync(folderId ?? filingTable.FolderId, null, filingTable.Sort + 1);
		FilingTable filingTable2 = new FilingTable
		{
			Id = Guid.NewGuid(),
			CreateDateTime = DateTime.Now,
			FolderId = (folderId ?? filingTable.FolderId)
		};
		FilingTable filingTable3 = filingTable2;
		filingTable3.Name = await GeneReplicasNameAsync(filingTable.Name);
		filingTable2.Sort = filingTable.Sort + 1;
		filingTable2.CacheConfig_EnableCache = filingTable.CacheConfig_EnableCache;
		filingTable2.CacheConfig_QuantityLimit = filingTable.CacheConfig_QuantityLimit;
		filingTable2.CacheConfig_TimeSpanLimit = filingTable.CacheConfig_TimeSpanLimit;
		filingTable2.CacheConfig_TimeSpanLimitUnit = filingTable.CacheConfig_TimeSpanLimitUnit;
		filingTable2.CacheConfig_ClearCache = filingTable.CacheConfig_ClearCache;
		filingTable2.StorageConfig_EnableClear = filingTable.StorageConfig_EnableClear;
		filingTable2.StorageConfig_RetentionValue = filingTable.StorageConfig_RetentionValue;
		filingTable2.StorageConfig_RetentionUnit = filingTable.StorageConfig_RetentionUnit;
		filingTable2.StorageConfig_BackupBeforeClear = filingTable.StorageConfig_BackupBeforeClear;
		filingTable2.StorageConfig_BackupPath = filingTable.StorageConfig_BackupPath;
		filingTable2.OperationMode = filingTable.OperationMode;
		filingTable2.OperationTypes = filingTable.OperationTypes;
		filingTable2.FunctionMode = filingTable.FunctionMode;
		filingTable2.FunctionTypes = filingTable.FunctionTypes;
		filingTable2.ExtendedHeaders = filingTable.ExtendedHeaders;
		filingTable2.Enable = false;
		filingTable2.TableType = filingTable.TableType;
		FilingTable replicasTable = filingTable2;
		await _filingTableRepository.AddAsync(replicasTable);
		List<FilingTableField> replicasFields = new List<FilingTableField>();
		DeFormularExchange(olds, removeBrackets: false);
		olds.ForEach((FilingTableField item) =>
		{
			replicasFields.Add(new FilingTableField
			{
				Id = FilingTableField.GeneId(),
				Formula = item.Formula,
				AssociatedVariable = item.AssociatedVariable,
				FieldName = item.FieldName,
				FieldType = item.FieldType,
				FilingTableId = replicasTable.Id,
				Sort = item.Sort,
				DefaultValue = item.DefaultValue,
				IsIndex = item.IsIndex,
				IsSystemField = item.IsSystemField,
				Length = item.Length,
				Nullable = item.Nullable,
				Order = item.Order,
				Remark = item.Remark
			});
		});
		FormulaExchange(replicasFields);
		if (replicasFields.Any())
		{
			await _filingTableRepository.AddFilingTableFieldsAsync(replicasFields);
		}
		FilingTableField filingTableField2 = null;
		if (!string.IsNullOrWhiteSpace(uniqueFieldName))
		{
			filingTableField2 = replicasFields.FirstOrDefault((FilingTableField o) => o.FieldName == uniqueFieldName);
		}
		if (filingTableField2 != null)
		{
			await UpdateUniqueColumnAsync(replicasTable.Id, filingTableField2.Id);
		}
		List<FilingTableTrigger> replicasTriggers = new List<FilingTableTrigger>();
		filingTableTriggers.ForEach((FilingTableTrigger item) =>
		{
			replicasTriggers.Add(new FilingTableTrigger
			{
				Condition = item.Condition,
				ConditionDetail = item.ConditionDetail,
				EffectiveDateTime = item.EffectiveDateTime,
				FrequencyCheck = item.FrequencyCheck,
				FrequencyUnit = item.FrequencyUnit,
				FrequencyValue = item.FrequencyValue,
				MatchAll = item.MatchAll,
				TriggerType = item.TriggerType,
				FilingTableId = replicasTable.Id,
				AlarmPointIds = item.AlarmPointIds,
				Variables = item.Variables
			});
		});
		if (replicasTriggers.Any())
		{
			await _filingTableRepository.AddFilingTableTriggersAsync(replicasTriggers);
		}
		await SyncTableAsync(replicasTable.Id);
		return replicasTable;
	}

	public void FormulaExchange(List<FilingTableField> filingTableFields)
	{
		if (filingTableFields == null || !filingTableFields.Any())
		{
			return;
		}
		Dictionary<string, string> dictionary = filingTableFields.ToDictionary((FilingTableField k) => k.FieldName, (FilingTableField v) => v.Id ?? string.Empty);
		foreach (FilingTableField filingTableField in filingTableFields)
		{
			if (string.IsNullOrWhiteSpace(filingTableField.Formula))
			{
				continue;
			}
			foreach (string key in dictionary.Keys)
			{
				filingTableField.Formula = filingTableField.Formula.Replace("[" + key + "]", "[" + dictionary[key] + "]");
			}
		}
	}

	public void DeFormularExchange(List<FilingTableField> filingTableFields, bool removeBrackets)
	{
		if (filingTableFields == null || !filingTableFields.Any())
		{
			return;
		}
		Dictionary<string, string> dictionary = filingTableFields.ToDictionary((FilingTableField k) => k.Id ?? string.Empty, (FilingTableField v) => v.FieldName);
		foreach (FilingTableField filingTableField in filingTableFields)
		{
			if (string.IsNullOrWhiteSpace(filingTableField.Formula))
			{
				continue;
			}
			foreach (string key in dictionary.Keys)
			{
				filingTableField.Formula = (removeBrackets ? filingTableField.Formula.Replace("[" + key + "]", dictionary[key] ?? "") : filingTableField.Formula.Replace("[" + key + "]", "[" + dictionary[key] + "]"));
			}
		}
	}

	public async Task UpdateUniqueColumnAsync(Guid filingTableId, string? uniqueColumnId)
	{
		FilingTable filingTable = await _filingTableRepository.FindAsync(filingTableId);
		if (filingTable == null)
		{
			throw new Exception("Filing table is not found!");
		}
		if (filingTable.TableType != FilingTableTypes.Business)
		{
			throw new Exception("仅支持基础数据表设置唯一标识字段");
		}
		if (string.IsNullOrWhiteSpace(uniqueColumnId))
		{
			filingTable.UniqueColumnId = null;
		}
		else
		{
			FilingTableField filingTableField = await _filingTableRepository.GetFilingTableFieldAsync(uniqueColumnId);
			if (filingTableField == null)
			{
				throw new Exception("Field is not found!");
			}
			if (!filingTableField.IsIndex)
			{
				throw new Exception("字段 " + filingTableField.FieldName + " 不具备唯一性");
			}
			filingTable.UniqueColumnId = uniqueColumnId;
		}
		await _filingTableRepository.UpdateAsync(filingTable);
	}

	private static void FormulaUpdate(List<FilingTableField> prevFilingTableFields, List<FilingTableField> curFilingTableFields)
	{
		if (prevFilingTableFields == null || curFilingTableFields == null || !prevFilingTableFields.Any() || !curFilingTableFields.Any())
		{
			return;
		}
		IEnumerable<FilingTableField> enumerable = from prevItem in prevFilingTableFields
			join curItem in curFilingTableFields on prevItem.Id equals curItem.Id
			where prevItem.FieldName != curItem.FieldName
			select prevItem;
		if (!enumerable.Any())
		{
			return;
		}
		foreach (FilingTableField curFilingTableField in curFilingTableFields)
		{
			if (string.IsNullOrWhiteSpace(curFilingTableField.Formula))
			{
				continue;
			}
			foreach (FilingTableField item in enumerable)
			{
				curFilingTableField.Formula = curFilingTableField.Formula.Replace("[" + item.FieldName + "]", "[" + curFilingTableFields.FirstOrDefault((FilingTableField o) => o.Id == item.Id)?.FieldName + "]");
			}
		}
	}

	private async Task<string> GeneReplicasNameAsync(string tableName)
	{
		int num = tableName.LastIndexOf('-');
		string text = tableName;
		int result = num + 1;
		string text2 = text.Substring(result, tableName.Length - result);
		if (num > 0 && text2.Length == 4 && int.TryParse(text2, out result))
		{
			tableName = tableName.Substring(0, num);
		}
		IEnumerable<string> source = (await _filingTableRepository.GetFilingTablesFuzzyAsync(tableName)).Select((FilingTable o) => o.Name);
		int num2 = 1;
		string text3 = tableName + "-" + num2.ToString().PadLeft(4, '0');
		while (num2 < 10000 && source.Contains(text3))
		{
			num2++;
			text3 = tableName + "-" + num2.ToString().PadLeft(4, '0');
		}
		return text3;
	}

	public async Task InitFilingTableDataPipelines()
	{
		await InitFilingTableStruct();
		List<FilingTable> list = (await _filingTableRepository.GetAllAsync()).ToList();
		foreach (FilingTable filingTable in list)
		{
			if (filingTable.Enable)
			{
				await PushToDataPipelineAsync(filingTable);
				await PushToStorageSettingsAsync(filingTable);
			}
		}
	}

	public Task ReleaseFilingTableDataPipelines()
	{
		_dataPipelineService.ReleasePipeline("Filing");
		return Task.CompletedTask;
	}

	public async Task InitFilingTableStruct()
	{
		List<FilingTable> list = (await _filingTableRepository.GetAllAsync()).ToList();
		foreach (FilingTable item in list)
		{
			await SyncTableAsync(item.Id);
		}
	}

	public async Task InitSeedFilingTableStruct()
	{
		List<FilingTable> alarmTables = (await _filingTableRepository.GetFilingTablesAsync(AlarmTableConst.AlarmFolderID)).Where((FilingTable p) => p.Id == AlarmTableConst.AlarmRealtimeTableID || p.Id == AlarmTableConst.AlarmHistoryTableID).ToList();
		foreach (FilingTable alarmTable in alarmTables)
		{
			alarmTable.OperationMode = SelectMode.Include;
			alarmTable.OperationTypes = new List<OperationType>
			{
				OperationType.数据备份,
				OperationType.数据清除
			};
			alarmTable.Enable = true;
			await _filingTableRepository.GetFilingTableFieldsAsync(alarmTable.Id);
			await SyncTableAsync(alarmTable.Id);
		}
		await _filingTableRepository.UpdateRangeAsync(alarmTables);
	}

	private async Task PushToDataPipelineAsync<TMetadataInfo, TMetadataFieldInfo>(FilingTable filingTable, string metadataType, Func<TMetadataInfo, IDataPoolConfig> dataPoolConfigBuilder) where TMetadataInfo : SQLMetadataInfo<TMetadataFieldInfo>, new() where TMetadataFieldInfo : SQLMetadataFieldInfo, new()
	{
		if (filingTable == null)
		{
			return;
		}
		string text = (await projectAccessor.GetProjectAsync()).Info.Id.ToLower();
		string database = text + "_data";
		List<FilingTableField> filingTableFields = await _filingTableRepository.GetFilingTableFieldsAsync(filingTable.Id);
		DeFormularExchange(filingTableFields, removeBrackets: true);
		List<TMetadataFieldInfo> mySqlFields = new List<TMetadataFieldInfo>();
		List<CacheMetadataFieldInfo> cacheFields = new List<CacheMetadataFieldInfo>();
		List<FormulaCalculationUnitConfig> formulaConfigs = new List<FormulaCalculationUnitConfig>();
		filingTableFields.ForEach((FilingTableField item) =>
		{
			mySqlFields.Add(new TMetadataFieldInfo
			{
				TableName = filingTable.Id.ToString(),
				Name = item.FieldName,
				ColumnName = item.FieldName,
				Type = ((item.FieldType == FieldType.数值) ? FieldDataType.Numeric : ((item.FieldType == FieldType.文本) ? FieldDataType.Text : ((item.FieldType == FieldType.日期) ? FieldDataType.DateTime : FieldDataType.Text)))
			});
			cacheFields.Add(new CacheMetadataFieldInfo
			{
				Name = item.FieldName,
				ColumnName = item.FieldName
			});
		});
		filingTableFields.OrderBy((FilingTableField p) => p.Sort).ToList().ForEach((FilingTableField item) =>
		{
			if (!string.IsNullOrWhiteSpace(item.Formula))
			{
				formulaConfigs.Add(new FormulaCalculationUnitConfig(Guid.NewGuid().ToString(), item.Formula, item.FieldName, $"{item.FilingTableId}_{item.Id}"));
			}
		});
		TMetadataInfo arg = new TMetadataInfo
		{
			ID = filingTable.Id.ToString(),
			ConnectionString = dataRuntimeConfig.CreateConnectionString(database),
			Type = metadataType,
			MetadataFieldInfos = mySqlFields
		};
		CacheMetadataInfo cacheMetadataInfo = new CacheMetadataInfo
		{
			ID = filingTable.Id.ToString(),
			Type = "Cache",
			MetadataFieldInfos = cacheFields
		};
		IDataPoolConfig poolConfig = dataPoolConfigBuilder(arg);
		if (poolConfig is IDataDebugConfig dataDebugConfig)
		{
			dataDebugConfig.EnableDataDebug(filingTable.Id, filingTable.Name);
		}
		(await _filingTableRepository.GetFilingTableTriggersAsync(filingTable.Id)).Where((FilingTableTrigger p) => p.IsEnable).ToList().ForEach((FilingTableTrigger trigger) =>
		{
			DataSourceBuilder dataSourceBuilder = CreateDataSource(trigger, filingTableFields);
			if (dataSourceBuilder != null)
			{
				DataProcessingUnitBuilder dataProcessingUnitBuilder = AppendProcessingUnit(filingTable, dataSourceBuilder, formulaConfigs);
				if (filingTable.CacheConfig_EnableCache)
				{
					dataProcessingUnitBuilder = dataProcessingUnitBuilder.AddProcessingUnit().WithConfig(new CacheUnitConfig(filingTable.Id.ToString(), cacheMetadataInfo, filingTable.CacheConfig_ClearCache, filingTable.CacheConfig_QuantityLimit, filingTable.CacheConfig_TimeSpanLimitUnit.ToSeconds(filingTable.CacheConfig_TimeSpanLimit)));
				}
				DataPoolBuilder builder = dataProcessingUnitBuilder.ToPool().WithConfig(poolConfig);
				DataPipeline dataPipelines = _dataPipelineBuilder.BuildDataPipeline(builder);
				_dataPipelineService.ReleasePipeline("Filing", trigger.Id.ToString());
				_dataPipelineService.InitPipeline("Filing", trigger.Id.ToString(), dataPipelines);
			}
		});
	}

	private DataSourceBuilder CreateDataSource(FilingTableTrigger trigger, List<FilingTableField> filingTableFields)
	{
		DataSourceBuilder result = null;
		switch (trigger.TriggerType)
		{
		case TriggerType.定时触发:
			result = CreateSIOTPollingDataSource(trigger, filingTableFields);
			break;
		case TriggerType.变量触发:
			result = CreateSIOTListeningDataSource(trigger, filingTableFields, isListenToTableVariable: false);
			break;
		case TriggerType.字段触发:
			result = CreateSIOTListeningDataSource(trigger, filingTableFields, isListenToTableVariable: true);
			break;
		case TriggerType.报警触发:
			result = CreateVariableAlarmListeningDataSource(trigger, filingTableFields);
			break;
		case TriggerType.变化触发:
			result = CreateSIOTListeningDataSource(trigger, filingTableFields, isListenToTableVariable: true);
			break;
		case TriggerType.外设触发:
			result = CreatePeripheralDataSourceWithExpression(trigger, filingTableFields);
			break;
		}
		return result;
	}

	public FieldType GetVariableFieldType(VariableDataType type)
	{
		if (VariableDataType.DecimalTypes.HasFlag(type))
		{
			return FieldType.数值;
		}
		if (VariableDataType.DateTimeTypes.HasFlag(type))
		{
			return FieldType.日期;
		}
		if (VariableDataType.StringTypes.HasFlag(type))
		{
			return FieldType.文本;
		}
		throw new NotSupportedException(type.ToString());
	}

	private DataSourceBuilder CreateSIOTListeningDataSource(FilingTableTrigger trigger, List<FilingTableField> filingTableFields, bool isListenToTableVariable)
	{
		if (trigger.TriggerType == TriggerType.变化触发)
		{
			return CreateSIOTListeningDataSourceWithoutExpression(trigger, filingTableFields, isListenToTableVariable, trigger.Variables);
		}
		return CreateSIOTListeningDataSourceWithExpression(trigger, filingTableFields, isListenToTableVariable);
	}

	private DataSourceBuilder CreatePeripheralDataSourceWithExpression(FilingTableTrigger trigger, List<FilingTableField> filingTableFields)
	{
		return new DataSourceBuilder(_dataPipelineFactory).WithConfig(new PeripheralDataSourceConfig(Guid.NewGuid().ToString(), trigger.FrequencyCheck ? new int?(trigger.FrequencyValue) : ((int?)null), trigger.FrequencyUnit)
		{
			Peripherals = trigger.DeviceData,
			MetadataInfo = new SIOTMetadataInfo
			{
				ID = Guid.NewGuid().ToString(),
				Type = "SIOT",
				MetadataFieldInfos = (from item in filingTableFields
					where !string.IsNullOrWhiteSpace(item.AssociatedVariable)
					select new SIOTMetadataFieldInfo
					{
						Name = item.FieldName,
						VariableName = item.AssociatedVariable,
						Type = ((item.FieldType == FieldType.数值) ? FieldDataType.Numeric : ((item.FieldType == FieldType.文本) ? FieldDataType.Text : ((item.FieldType == FieldType.日期) ? FieldDataType.DateTime : FieldDataType.Text)))
					}).ToList()
			}
		});
	}

	private DataSourceBuilder CreateSIOTListeningDataSourceWithExpression(FilingTableTrigger trigger, List<FilingTableField> filingTableFields, bool isListenToTableVariable)
	{
		string text = null;
		if (!string.IsNullOrWhiteSpace(trigger.Condition) && ((isListenToTableVariable && trigger.MatchAll) || !isListenToTableVariable))
		{
			text = trigger.Condition;
		}
		return new DataSourceBuilder(_dataPipelineFactory).WithConfig(new SIOTListeningDataSourceConfig(Guid.NewGuid().ToString(), new SIOTMetadataInfo
		{
			ID = Guid.NewGuid().ToString(),
			Type = "SIOT",
			MetadataFieldInfos = (from item in filingTableFields
				where !string.IsNullOrWhiteSpace(item.AssociatedVariable)
				select new SIOTMetadataFieldInfo
				{
					Name = item.FieldName,
					VariableName = item.AssociatedVariable,
					Type = ((item.FieldType == FieldType.数值) ? FieldDataType.Numeric : ((item.FieldType == FieldType.文本) ? FieldDataType.Text : ((item.FieldType == FieldType.日期) ? FieldDataType.DateTime : FieldDataType.Text)))
				}).ToList()
		}, text ?? string.Empty, trigger.ConditionDetail, trigger.FrequencyCheck ? new int?(trigger.FrequencyValue) : ((int?)null), trigger.FrequencyUnit, isFillMetadataVariableValue: false, isListenToTableVariable)
		{
			CreateTime = trigger.EffectiveDateTime
		});
	}

	private DataSourceBuilder CreateSIOTListeningDataSourceWithoutExpression(FilingTableTrigger trigger, List<FilingTableField> filingTableFields, bool isListenToTableVariable, IEnumerable<string>? listenTags)
	{
		return new DataSourceBuilder(_dataPipelineFactory).WithConfig(new SIOTListeningDataSourceConfig(Guid.NewGuid().ToString(), new SIOTMetadataInfo
		{
			ID = Guid.NewGuid().ToString(),
			Type = "SIOT",
			MetadataFieldInfos = (from item in filingTableFields
				where !string.IsNullOrWhiteSpace(item.AssociatedVariable)
				select new SIOTMetadataFieldInfo
				{
					Name = item.FieldName,
					VariableName = item.AssociatedVariable,
					Type = ((item.FieldType == FieldType.数值) ? FieldDataType.Numeric : ((item.FieldType == FieldType.文本) ? FieldDataType.Text : ((item.FieldType == FieldType.日期) ? FieldDataType.DateTime : FieldDataType.Text)))
				}).ToList()
		}, string.Empty, ConditionDetail.Unknow, null, TimeUnit.Unknow, isFillMetadataVariableValue: false, isListenToTableVariable)
		{
			ListenTags = listenTags
		});
	}

	private DataSourceBuilder CreateSIOTPollingDataSource(FilingTableTrigger trigger, List<FilingTableField> filingTableFields)
	{
		return new DataSourceBuilder(_dataPipelineFactory).WithConfig(new SIOTPollingDataSourceConfig(Guid.NewGuid().ToString(), trigger.FrequencyUnit, trigger.FrequencyValue, new SIOTMetadataInfo
		{
			ID = Guid.NewGuid().ToString(),
			Type = "SIOT",
			MetadataFieldInfos = (from item in filingTableFields
				where !string.IsNullOrWhiteSpace(item.AssociatedVariable)
				select new SIOTMetadataFieldInfo
				{
					Name = item.FieldName,
					VariableName = item.AssociatedVariable,
					Type = ((item.FieldType == FieldType.数值) ? FieldDataType.Numeric : ((item.FieldType == FieldType.文本) ? FieldDataType.Text : ((item.FieldType == FieldType.日期) ? FieldDataType.DateTime : FieldDataType.Text)))
				}).ToList()
		}, trigger.EffectiveDateTime, isAggregateTable: false, trigger.MatchAll ? trigger.Condition : null));
	}

	private DataSourceBuilder CreateVariableAlarmListeningDataSource(FilingTableTrigger trigger, List<FilingTableField> filingTableFields)
	{
		return new DataSourceBuilder(_dataPipelineFactory).WithConfig(new VariableAlarmListeningDataSourceConfig(Guid.NewGuid().ToString(), trigger.AlarmPointIds.Select((Guid p) => p.ToString()).ToArray(), trigger.FrequencyCheck ? new int?(trigger.FrequencyValue) : ((int?)null), trigger.FrequencyUnit, new SIOTMetadataInfo
		{
			ID = Guid.NewGuid().ToString(),
			Type = "SIOT",
			MetadataFieldInfos = (from item in filingTableFields
				where !string.IsNullOrWhiteSpace(item.AssociatedVariable)
				select new SIOTMetadataFieldInfo
				{
					Name = item.FieldName,
					VariableName = item.AssociatedVariable,
					Type = ((item.FieldType == FieldType.数值) ? FieldDataType.Numeric : ((item.FieldType == FieldType.文本) ? FieldDataType.Text : ((item.FieldType == FieldType.日期) ? FieldDataType.DateTime : FieldDataType.Text)))
				}).ToList()
		}));
	}

	private static DataProcessingUnitBuilder AppendProcessingUnit(FilingTable filingTable, DataSourceBuilder sourceBuilder, List<FormulaCalculationUnitConfig> formulaConfigs)
	{
		DataProcessingUnitBuilder dataProcessingUnitBuilder = sourceBuilder.AddProcessingUnit().WithConfig(new EnvironmentUnitConfig(Guid.NewGuid().ToString()));
		if (formulaConfigs.Count != 0)
		{
			for (int k = 0; k < formulaConfigs.Count; k++)
			{
				FormulaCalculationUnitConfig config = formulaConfigs[k];
				dataProcessingUnitBuilder = dataProcessingUnitBuilder.AddProcessingUnit().WithConfig(config);
			}
		}
		return dataProcessingUnitBuilder.AddProcessingUnit().WithConfig(new DataDebugDataProcessingUnitConfig(Guid.NewGuid().ToString(), filingTable.Id, filingTable.Name, sourceBuilder.Config.ID));
	}

	private void FilingTableFieldsSupplement(Guid filingTableId, FilingTable table, ref List<FilingTableField> filingTableFields)
	{
		if (table.TableType == FilingTableTypes.Business)
		{
			List<FilingTableField> list = new List<FilingTableField>();
			list.Add(new FilingTableField
			{
				Id = "_id",
				FieldName = "_id",
				FieldType = FieldType.数值,
				IsSystemField = true,
				Sort = -3
			});
			list.Add(new FilingTableField
			{
				Id = "记录时间",
				FieldName = "记录时间",
				FieldType = FieldType.日期,
				IsSystemField = true,
				Sort = -2
			});
			list.Add(new FilingTableField
			{
				Id = "更新时间",
				FieldName = "更新时间",
				FieldType = FieldType.日期,
				IsSystemField = true,
				Sort = -1
			});
			list.AddRange(filingTableFields);
			filingTableFields = list;
		}
		foreach (ITableColumnsFilter tableColumnsFilter in tableColumnsFilters)
		{
			filingTableFields = tableColumnsFilter.FilteredFillingTable(filingTableId, filingTableFields);
		}
	}

	public new async Task<int> DataInsertAsync(Guid tableId, List<string> columns, List<List<object>> dataList)
	{
		return await base.DataInsertAsync(tableId, columns, dataList);
	}

	public new async Task<int> DataUpdateAsync(Guid tableId, List<(string FieldName, string Operator, object Value)> conditions, IDictionary<string, object?> dataList)
	{
		return await base.DataUpdateAsync(tableId, conditions, dataList);
	}
}
