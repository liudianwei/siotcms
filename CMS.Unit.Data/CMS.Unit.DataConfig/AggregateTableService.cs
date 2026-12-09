using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.Common;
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
using CMS.Project.Abstractions;
using CMS.Unit.Data.Core.DataPoolImpl;
using CMS.Unit.Data.Core.DataProcessingUnitImpl;
using CMS.Unit.Data.Core.DataSourceImpl;
using CMS.Unit.Data.Core.Models.Metadata;
using CMS.Unit.Data.Services;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Jobs;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.DataConfig.Repository.Abstractions;
using CMS.Unit.Debugs.Abstractions;
using CMS.Unit.Debugs.DataSourceImpl;
using CMS.Unit.Peripheral;
using Dapper;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;

namespace CMS.Unit.DataConfig;

public class AggregateTableService : DataTableServiceBase, IAggregateTableService, IDataTableServiceBase
{
	private const string CleanupBackupJobPrefix = "CleanupBackupJob";

	private static ConcurrentDictionary<string, Timer> _dicTimer = new ConcurrentDictionary<string, Timer>();

	private readonly IAggregateTableRepository _aggregateTableRepository;

	private readonly IFilingTableRepository _filingTableRepository;

	private readonly IDataRuntimeConfig dataRuntimeConfig;

	private readonly IProjectAccessor projectAccessor;

	private readonly IDataConfigService _dataConfigService;

	private readonly DataPipelineFactory _dataPipelineFactory;

	private readonly DataPipelineBuilder _dataPipelineBuilder;

	private readonly DataPipelineService _dataPipelineService;

	private readonly IConfiguration configuration;

	private readonly IDataSourceProvider _dataSourceProvider;

	private readonly ILogger<AggregateTableService> _logger;

	private readonly DataOperatorHelper _dataOperatorHelper;

	private readonly IEnumerable<ITableColumnsFilter> tableColumnsFilters;

	private readonly MigrationBlacklists migrationBlacklists;

	private readonly IEnumerable<IDataMigrationProvider> dataMigrationProviders;

	private readonly DBHelper _dbHelper;

	private readonly ILogger<DemoUnit> _demoLogger;

	private readonly PubSubClient _pubSubClient;

	private readonly IProjectServiceRunner _projectServiceRunner;

	private readonly IMemoryCache _cache;

	private static CancellationTokenSource _fieldsCts = new CancellationTokenSource();

	public AggregateTableService(IAggregateTableRepository aggregateTableRepository, IProjectAccessor projectAccessor, IFilingTableRepository filingTableRepository, IDataConfigService dataConfigService, DataPipelineFactory dataPipelineFactory, DataPipelineBuilder dataPipelineBuilder, DataPipelineService dataPipelineService, IDataRuntimeConfig dataRuntimeConfig, IConfiguration configuration, IDataSourceProvider dataSourceProvider, ILogger<AggregateTableService> logger, DataOperatorHelper dataOperatorHelper, IEnumerable<ITableColumnsFilter> tableColumnsFilters, MigrationBlacklists migrationBlacklists, IEnumerable<IDataMigrationProvider> dataMigrationProviders, DBHelper dbHelper, ILogger<DemoUnit> demoLogger, PubSubClient pubSubClient, IProjectServiceRunner projectServiceRunner, IMemoryCache cache)
		: base(dataRuntimeConfig, projectAccessor, pubSubClient)
	{
		_aggregateTableRepository = aggregateTableRepository;
		this.projectAccessor = projectAccessor;
		_filingTableRepository = filingTableRepository;
		_dataConfigService = dataConfigService;
		_dataPipelineFactory = dataPipelineFactory;
		_dataPipelineBuilder = dataPipelineBuilder;
		_dataPipelineService = dataPipelineService;
		this.dataRuntimeConfig = dataRuntimeConfig;
		this.configuration = configuration;
		_dataSourceProvider = dataSourceProvider;
		_logger = logger;
		_dataOperatorHelper = dataOperatorHelper;
		this.tableColumnsFilters = tableColumnsFilters;
		this.migrationBlacklists = migrationBlacklists;
		this.dataMigrationProviders = dataMigrationProviders;
		_dbHelper = dbHelper;
		_demoLogger = demoLogger;
		_pubSubClient = pubSubClient;
		_projectServiceRunner = projectServiceRunner;
		_cache = cache;
	}

	public async Task<AggregateTable?> GetAggregateTableAsync(Guid id)
	{
		return await _aggregateTableRepository.FindAsync(id);
	}

	public async Task<List<AggregateTable>> GetAggregateTablesAsync(Guid? folderId = null, Guid? relativeTableId = null)
	{
		return await _aggregateTableRepository.GetAggregateTablesAsync(folderId, relativeTableId);
	}

	public async Task<AggregateTable> AddAggregateTableAsync(Guid folderId, Guid relativeTableId, CMS.Unit.DataConfig.Models.Enums.NodeType relativeType, string name, int sort, Action<AggregateTable>? settings = null)
	{
		await _dataConfigService.ReorderAsync(folderId, null, sort);
		AggregateTable aggregateTable = new AggregateTable
		{
			Id = Guid.NewGuid(),
			FolderId = folderId,
			Name = name,
			RelativeTableId = relativeTableId,
			RelativeType = relativeType,
			CreateDateTime = DateTime.Now,
			PreConditionType = PreConditionType.所有,
			Sort = sort,
			Enable = true
		};
		settings?.Invoke(aggregateTable);
		await _aggregateTableRepository.AddAsync(aggregateTable);
		await DataMigratorHelper.RunDefaultMigratorAsync(projectAccessor, dataRuntimeConfig.GetCurrentProvider(), aggregateTable.Id.ToString(), _logger, null);
		return aggregateTable;
	}

	public async Task ResetDataAsync(Guid aggregateTableId)
	{
		if (await _projectServiceRunner.GetServiceState("data") == ProjectServiceState.Started)
		{
			throw new Exception("数据服务已启动，无法进行聚合表数据重置操作。");
		}
		await CleanupAsync(aggregateTableId);
		AggregateTable aggregateTable = await FindAndValidate(aggregateTableId);
		long triggerId = DateTime.Now.Ticks;
		AggregateTableTrigger onlyTrigger = new AggregateTableTrigger
		{
			Id = triggerId,
			AggregateTableId = aggregateTable.Id,
			IsEnable = true,
			TriggerType = TriggerType.实时触发
		};
		await PushToDataPipelineAsync(aggregateTable, onlyTrigger);
		List<AggregateTableField> groupFields = (await _aggregateTableRepository.GetAggregateTableFieldsAsync(aggregateTableId)).Where((AggregateTableField o) => o.GroupType == GroupType.分组).ToList();
		List<SQLMetadataFieldInfo> sourceFields = await GetSourceFields(aggregateTable);
		int delay = 1000;
		using (DbConnection dbc = await _dbHelper.GetDbConnectionAsync())
		{
			string tableName = aggregateTable.RelativeTableId.ToString();
			string sql = "SELECT * FROM " + _dbHelper.Wrapper.Quto(tableName);
			List<DataPoolEffectItem> list = (await dbc.QueryAsync(sql)).Select((dynamic o) => new DataPoolEffectItem
			{
				New = ((IDictionary<string, object>)o).ToDictionary((KeyValuePair<string, object> x) => x.Key, (KeyValuePair<string, object> x) => x.Value)
			}).ToList();
			HashSet<string> hashSet = new HashSet<string>();
			foreach (DataPoolEffectItem item2 in list)
			{
				string item = ResolveGroupValues(groupFields, sourceFields, item2);
				if (hashSet.Add(item))
				{
					DataMessage dataMessage = new DataMessage
					{
						ID = Guid.NewGuid().ToString("N")
					};
					DemoUnit processingUnit = new DemoUnit(new DemoUnitConfig(Guid.NewGuid().ToString("N"), new Dictionary<string, object>()), _demoLogger);
					dataMessage.AddProcessFlowInfo(processingUnit);
					dataMessage.UpdateProcessFlowInfo(processingUnit, new ProcessFlowPayload
					{
						Data = new Dictionary<string, object>
						{
							{ "IsDataAggregationDataKey", true },
							{
								"DataPoolEffectItem",
								new List<DataPoolEffectItem> { item2 }
							}
						}
					});
					List<DataMessage> messages = new List<DataMessage> { dataMessage };
					_pubSubClient.Publish(new DataPipelineEvent(_pubSubClient.GetTableCompleteTopic(tableName), messages));
				}
			}
			delay += CalculateAggregationDelay(list.Count, hashSet.Count);
		}
		await Task.Delay(delay);
		_dataPipelineService.ReleasePipeline("Aggregate", triggerId.ToString());
	}

	public async Task UpdateAggregateTableAsync(AggregateTable aggregateTable)
	{
		await _aggregateTableRepository.UpdateAsync(aggregateTable);
	}

	public async Task<bool> SwitchAsync(Guid aggregateTableId)
	{
		AggregateTable aggregateTable = await FindAndValidate(aggregateTableId);
		aggregateTable.Enable = !aggregateTable.Enable;
		await _aggregateTableRepository.UpdateAsync(aggregateTable);
		return aggregateTable.Enable;
	}

	public async Task CleanupAsync(Guid aggregateTableId)
	{
		AggregateTable aggregateTable = await FindAndValidate(aggregateTableId);
		string text = (await projectAccessor.GetProjectAsync()).Info.Id.ToLower();
		string database = text + "_data";
		await _dataOperatorHelper.CleanUpAsync(new CleanInput
		{
			Database = database,
			KeepsFunction = (DateTime _) => _,
			Table = aggregateTable.Id.ToString(),
			ProjectId = text
		});
	}

	public async Task<AggregateTable> RenameAggregateTableAsync(Guid aggregateTableId, string name)
	{
		AggregateTable aggregateTable = await FindAndValidate(aggregateTableId);
		aggregateTable.Name = name;
		await _aggregateTableRepository.UpdateAsync(aggregateTable);
		return aggregateTable;
	}

	public async Task<AggregateTable> EditAggregateTableAsync(Guid aggregateTableId, string name)
	{
		AggregateTable aggregateTable = await FindAndValidate(aggregateTableId);
		aggregateTable.Name = name;
		await _aggregateTableRepository.UpdateAsync(aggregateTable);
		return aggregateTable;
	}

	public async Task<List<AggregateTableField>> GetAggregateTableFieldsAsync(Guid aggregateTableId, bool queryHeader)
	{
		string cacheKey = $"aggregateTableFields:{aggregateTableId}:{queryHeader}";
		if (_cache.TryGetValue<List<AggregateTableField>>(cacheKey, out List<AggregateTableField> value))
		{
			return value;
		}
		List<AggregateTableField> fields = await _aggregateTableRepository.GetAggregateTableFieldsAsync(aggregateTableId);
		if (queryHeader)
		{
			AggregateTable aggregateTable = await _aggregateTableRepository.FindAsync(aggregateTableId);
			if (aggregateTable != null && aggregateTable.ExtendedHeaders != null)
			{
				int num = 0;
				foreach (string item in aggregateTable.ExtendedHeaders.Reverse())
				{
					fields.Add(new AggregateTableField
					{
						Id = item,
						Sort = -num,
						FieldName = item,
						FieldType = ("记录时间".Equals(item) ? FieldType.日期 : FieldType.文本)
					});
					num++;
				}
			}
			AggregateTableFieldsSupplement(aggregateTableId, ref fields);
		}
		MemoryCacheEntryOptions options = new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromMinutes(2.0)).AddExpirationToken(new CancellationChangeToken(_fieldsCts.Token));
		_cache.Set(cacheKey, fields, options);
		return fields;
	}

	public void ClearAggregateTableFieldsCache()
	{
		CancellationTokenSource cancellationTokenSource = Interlocked.Exchange(ref _fieldsCts, new CancellationTokenSource());
		cancellationTokenSource.Cancel();
		cancellationTokenSource.Dispose();
	}

	public async Task<List<AggregateTableField>> GetAggregateTableFieldsAsync(string[] aggregateFieldIds)
	{
		return await _aggregateTableRepository.GetAggregateTableFieldsAsync(aggregateFieldIds);
	}

	public async Task<AggregateTableField?> GetAggregateTableFieldAsync(string id)
	{
		return await _aggregateTableRepository.GetAggregateTableFieldAsync(id);
	}

	public async Task<List<AggregateTableFilter>> GetAggregateTableFilterAsync(Guid aggregateTableId)
	{
		return await _aggregateTableRepository.GetAggregateTableFiltersAsync(aggregateTableId);
	}

	public async Task<List<AggregateTableTrigger>> GetAggregateTableTriggersAsync(Guid aggregateTableId)
	{
		return await _aggregateTableRepository.GetAggregateTableTriggersAsync(aggregateTableId);
	}

	private bool NeedCleanTable(IEnumerable<AggregateTableField> news, IEnumerable<AggregateTableField> olds)
	{
		foreach (AggregateTableField item in news.Where((AggregateTableField x) => x.GroupType == GroupType.分组 && x.FieldType == FieldType.日期))
		{
			AggregateTableField aggregateTableField = olds.FirstOrDefault((AggregateTableField x) => x.Id == item.Id);
			if (aggregateTableField != null && aggregateTableField.HandleType != item.HandleType)
			{
				return true;
			}
		}
		return false;
	}

	public async Task SetAggregateTableFieldsAsync(Guid aggregateTableId, List<AggregateTableField> aggregateTableFields)
	{
		await SetAggregateTableFieldsAsync(aggregateTableId, aggregateTableFields, deleteNotExists: true);
	}

	public async Task SetAggregateTableFieldsAsync(Guid aggregateTableId, List<AggregateTableField> aggregateTableFields, bool deleteNotExists)
	{
		AggregateTable aggregateTable = await FindAndValidate(aggregateTableId);
		if (aggregateTableFields == null)
		{
			throw new ArgumentNullException("aggregateTableFields");
		}
		if (aggregateTableFields.Any((AggregateTableField o) => "记录时间".Equals(o.FieldName)))
		{
			throw new Exception("[记录时间]字段已存在");
		}
		string[] relativeFieldIds = (from x in aggregateTableFields
			where x.GroupType == GroupType.分组
			select x.RelativeFieldId).ToArray();
		List<FilingTableField> groupRelatedFields = await _filingTableRepository.GetFilingTableFieldsAsync(relativeFieldIds);
		List<AggregateTableField> prevAggregateTableFields = await _aggregateTableRepository.GetAggregateTableFieldsAsync(aggregateTableId);
		FormulaUpdate(prevAggregateTableFields, aggregateTableFields);
		List<AggregateTableField> olds = prevAggregateTableFields.Select((AggregateTableField x) => x.Clone()).ToList();
		List<AggregateTableField> deleteAggregateTableFields = new List<AggregateTableField>();
		List<AggregateTableField> updateAggregateTableFields = new List<AggregateTableField>();
		List<AggregateTableField> addAggregateTableFields = new List<AggregateTableField>();
		prevAggregateTableFields.ForEach((AggregateTableField item) =>
		{
			AggregateTableField aggregateTableField = aggregateTableFields.FirstOrDefault((AggregateTableField o) => o.Id == item.Id);
			if (aggregateTableField == null)
			{
				deleteAggregateTableFields.Add(item);
			}
			else
			{
				if (item.FieldType != aggregateTableField.FieldType)
				{
					throw new Exception("字段" + item.FieldName + "类型不一致");
				}
				item.HandleType = aggregateTableField.HandleType;
				item.GroupType = aggregateTableField.GroupType;
				item.Formula = aggregateTableField.Formula;
				item.RelativeFieldId = aggregateTableField.RelativeFieldId;
				item.FieldName = aggregateTableField.FieldName;
				item.AggregateTableId = aggregateTableField.AggregateTableId;
				item.FieldType = aggregateTableField.FieldType;
				item.Sort = aggregateTableField.Sort;
				item.Length = aggregateTableField.Length;
				if (aggregateTableField.GroupType == GroupType.分组 && aggregateTableField.HandleType == HandleType.相同值为一组)
				{
					FilingTableField relativeField = GetRelativeField(aggregateTableField.RelativeFieldId, groupRelatedFields);
					item.IsMultipleLanguage = relativeField.IsMultipleLanguage;
				}
				updateAggregateTableFields.Add(item);
			}
		});
		aggregateTableFields.ForEach((AggregateTableField item) =>
		{
			if (!prevAggregateTableFields.Any((AggregateTableField o) => o.Id == item.Id))
			{
				bool isMultipleLanguage = false;
				if (item.GroupType == GroupType.分组 && item.HandleType == HandleType.相同值为一组)
				{
					isMultipleLanguage = GetRelativeField(item.RelativeFieldId, groupRelatedFields).IsMultipleLanguage;
				}
				addAggregateTableFields.Add(new AggregateTableField
				{
					Id = AggregateTableField.GeneId(),
					AggregateTableId = item.AggregateTableId,
					FieldName = item.FieldName,
					RelativeFieldId = item.RelativeFieldId,
					Formula = item.Formula,
					GroupType = item.GroupType,
					HandleType = item.HandleType,
					FieldType = item.FieldType,
					Length = item.Length,
					DefaultValue = item.DefaultValue,
					IsIndex = item.IsIndex,
					Nullable = item.Nullable,
					Order = item.Order,
					Remark = item.Remark,
					Sort = item.Sort,
					IsMultipleLanguage = isMultipleLanguage
				});
			}
		});
		FormulaExchange(updateAggregateTableFields.Concat(addAggregateTableFields).ToList());
		if (deleteNotExists)
		{
			await _aggregateTableRepository.DeleteAggregateTableFieldsAsync(deleteAggregateTableFields);
		}
		await _aggregateTableRepository.AddAggregateTableFieldsAsync(addAggregateTableFields);
		await _aggregateTableRepository.UpdateAggregateTableFieldsAsync(updateAggregateTableFields);
		await SyncTableAsync(aggregateTableId, aggregateTable.RelativeTableId, olds.Select((AggregateTableField x) => DataMigratorHelper.ConvertToMig(x, dataMigrationProviders, aggregateTableId.ToString())), NeedCleanTable(aggregateTableFields, olds));
	}

	public async Task<int> SyncTableDataAsync(Guid aggregateTableId)
	{
		List<AggregateTableTrigger> trigger = await _aggregateTableRepository.GetAggregateTableTriggersAsync(aggregateTableId);
		AggregateTable aggregateTable = (await _aggregateTableRepository.GetAggregateTablesAsync()).FirstOrDefault((AggregateTable x) => x.Id == aggregateTableId);
		if (aggregateTable == null)
		{
			return 0;
		}
		Guid relativeTableId = aggregateTable.RelativeTableId;
		trigger.Any((AggregateTableTrigger x) => x.TriggerType != TriggerType.实时触发 && x.IsEnable);
		List<AggregateTableField> curAggregateTableFields = await _aggregateTableRepository.GetAggregateTableFieldsAsync(aggregateTableId);
		List<MigrateFillingField> migFieldService = new List<MigrateFillingField>();
		List<AggregateTableField> list = await _aggregateTableRepository.GetAggregateTableFieldsAsync(relativeTableId);
		if (list.Count == 0)
		{
			List<FilingTableField> source = await _filingTableRepository.GetFilingTableFieldsAsync(relativeTableId);
			migFieldService.AddRange(source.Select((FilingTableField x) => MigrateFillingField.From(x, dataMigrationProviders, aggregateTableId.ToString())));
		}
		else
		{
			migFieldService.AddRange(list.Select((AggregateTableField x) => MigrateFillingField.From(x, dataMigrationProviders, aggregateTableId.ToString())));
		}
		List<MigrateAggregationField> fields = (from x in curAggregateTableFields
			where !string.IsNullOrEmpty(x.RelativeFieldId) && x.RelativeFieldId != "记录时间"
			orderby x.Sort
			select MigrateAggregationField.From(x, migFieldService.First((MigrateFillingField y) => y.Id == x.RelativeFieldId), dataMigrationProviders, aggregateTableId.ToString())).ToList();
		return await DataMigratorHelper.RunAggerDataAsync(projectAccessor, dataRuntimeConfig.GetCurrentProvider(), relativeTableId.ToString(), aggregateTableId.ToString(), fields, _logger, FilingTableTypes.Normal);
	}

	private async Task SyncTableAsync(Guid aggregateTableId, Guid relativeTableId, IEnumerable<MigrateFillingField>? olds = null, bool cleanTable = false)
	{
		if (Enumerable.Contains(await migrationBlacklists.GetBlacklistIdsAsync(), aggregateTableId.ToString()))
		{
			return;
		}
		bool isDingShi = (await _aggregateTableRepository.GetAggregateTableTriggersAsync(aggregateTableId)).Any((AggregateTableTrigger x) => x.TriggerType != TriggerType.实时触发 && x.IsEnable);
		List<AggregateTableField> curAggregateTableFields = await _aggregateTableRepository.GetAggregateTableFieldsAsync(aggregateTableId);
		if (curAggregateTableFields.Count == 0)
		{
			return;
		}
		DeFormularExchange(curAggregateTableFields, removeBrackets: true);
		List<MigrateFillingField> migFieldService = new List<MigrateFillingField>();
		FilingTable refTable = (from x in _filingTableRepository.AsQueryable()
			where x.Id == relativeTableId
			select x).FirstOrDefault();
		List<AggregateTableField> list = await _aggregateTableRepository.GetAggregateTableFieldsAsync(relativeTableId);
		if (list.Count == 0)
		{
			List<FilingTableField> source = await _filingTableRepository.GetFilingTableFieldsAsync(relativeTableId);
			migFieldService.AddRange(source.Select((FilingTableField x) => MigrateFillingField.From(x, dataMigrationProviders, aggregateTableId.ToString())));
		}
		else
		{
			migFieldService.AddRange(list.Select((AggregateTableField x) => MigrateFillingField.From(x, dataMigrationProviders, aggregateTableId.ToString())));
		}
		List<MigrateAggregationField> fields = (from x in curAggregateTableFields.OrderBy((AggregateTableField o) => o.Sort).Select((AggregateTableField x) =>
			{
				if (x.RelativeFieldId == "记录时间" || x.RelativeFieldId == "更新时间")
				{
					return MigrateAggregationField.From(x, new MigrateFillingField(x.RelativeFieldId, x.RelativeFieldId, FieldType.日期, dataMigrationProviders, aggregateTableId.ToString()), dataMigrationProviders, aggregateTableId.ToString());
				}
				if (x.RelativeFieldId == "数据ID")
				{
					return MigrateAggregationField.From(x, new MigrateFillingField("_id", "_id", FieldType.数值, dataMigrationProviders, aggregateTableId.ToString()), dataMigrationProviders, aggregateTableId.ToString());
				}
				MigrateFillingField fillingField = migFieldService.FirstOrDefault((MigrateFillingField y) => y.Id == x.RelativeFieldId);
				return MigrateAggregationField.From(x, fillingField, dataMigrationProviders, aggregateTableId.ToString());
			})
			where x != null
			select x).ToList();
		if (olds == null)
		{
			olds = (from x in curAggregateTableFields
				orderby x.Sort
				select MigrateFillingField.From(x, dataMigrationProviders, aggregateTableId.ToString())).ToList();
		}
		await DataMigratorHelper.RunMigratorAggerAsync(projectAccessor, dataRuntimeConfig.GetCurrentProvider(), relativeTableId.ToString(), aggregateTableId.ToString(), fields, olds, _logger, refTable?.TableType ?? FilingTableTypes.Normal, isDingShi, cleanTable);
	}

	private string[] GetIndexs()
	{
		return configuration.GetSection("Indexs").Get<string[]>();
	}

	public async Task SetAggregateTableTriggersAsync(Guid aggregateTableId, List<AggregateTableTrigger> aggregateTableTriggers)
	{
		await FindAndValidate(aggregateTableId);
		if (aggregateTableTriggers == null)
		{
			throw new ArgumentNullException("aggregateTableTriggers");
		}
		List<AggregateTableTrigger> aggregateTableTriggers2 = await _aggregateTableRepository.GetAggregateTableTriggersAsync(aggregateTableId);
		await _aggregateTableRepository.DeleteAggregateTableTriggersAsync(aggregateTableTriggers2);
		await _aggregateTableRepository.AddAggregateTableTriggersAsync(aggregateTableTriggers);
	}

	public async Task SetAggregateTableFilterAsync(Guid aggregateTableId, List<AggregateTableFilter> aggregateTableFilters)
	{
		await FindAndValidate(aggregateTableId);
		if (aggregateTableFilters == null)
		{
			throw new ArgumentNullException("aggregateTableFilters");
		}
		List<AggregateTableFilter> aggregateTableFilters2 = await _aggregateTableRepository.GetAggregateTableFiltersAsync(aggregateTableId);
		await _aggregateTableRepository.DeleteAggregateTableFiltersAsync(aggregateTableFilters2);
		await _aggregateTableRepository.AddAggregateTableFiltersAsync(aggregateTableFilters);
	}

	public async Task SetAggregateTableStorageConfigAsync(Guid aggregateTableId, bool enableClear, int retentionValue, TimeUnit retentionUnit, bool backupBeforeClear, string? backupPath)
	{
		AggregateTable aggregateTable = await FindAndValidate(aggregateTableId);
		aggregateTable.StorageConfig_EnableClear = enableClear;
		aggregateTable.StorageConfig_RetentionValue = retentionValue;
		aggregateTable.StorageConfig_RetentionUnit = retentionUnit;
		aggregateTable.StorageConfig_BackupBeforeClear = backupBeforeClear;
		aggregateTable.StorageConfig_BackupPath = backupPath ?? string.Empty;
		await _aggregateTableRepository.UpdateAsync(aggregateTable);
		if (aggregateTable.Enable)
		{
			await PushToStorageSettingsAsync(aggregateTable);
		}
	}

	public async Task<List<Guid>> DeleteAggregateTableAsync(Guid aggregateTableId)
	{
		List<Guid> deleted = new List<Guid>();
		AggregateTable aggregateTable = await _aggregateTableRepository.FindAsync(aggregateTableId);
		if (aggregateTable != null)
		{
			IAggregateTableRepository aggregateTableRepository = _aggregateTableRepository;
			Guid? relativeTableId = aggregateTable.Id;
			foreach (AggregateTable item in await aggregateTableRepository.GetAggregateTablesAsync(null, relativeTableId))
			{
				IEnumerable<Guid> first = deleted;
				deleted = first.Concat(await DeleteAggregateTableAsync(item)).ToList();
			}
			List<AggregateTableField> aggregateTableFields = await _aggregateTableRepository.GetAggregateTableFieldsAsync(aggregateTableId);
			await _aggregateTableRepository.DeleteAggregateTableFieldsAsync(aggregateTableFields);
			List<AggregateTableFilter> aggregateTableFilters = await _aggregateTableRepository.GetAggregateTableFiltersAsync(aggregateTableId);
			await _aggregateTableRepository.DeleteAggregateTableFiltersAsync(aggregateTableFilters);
			List<AggregateTableTrigger> list = await _aggregateTableRepository.GetAggregateTableTriggersAsync(aggregateTableId);
			list.ForEach((AggregateTableTrigger p) =>
			{
				_dataPipelineService.ReleasePipeline("Aggregate", p.Id.ToString());
			});
			await _aggregateTableRepository.DeleteAggregateTableTriggersAsync(list);
			deleted.Add(aggregateTable.Id);
			await _aggregateTableRepository.DeleteAsync(aggregateTable);
			await DataMigratorHelper.RunDropAsync(projectAccessor, dataRuntimeConfig.GetCurrentProvider(), aggregateTableId.ToString());
			_ = (await projectAccessor.GetProjectAsync()).Info.Id.ToLower() + "_data";
			if (_dicTimer.ContainsKey("CleanupBackupJob" + aggregateTable.Id))
			{
				_dicTimer.Remove("CleanupBackupJob" + aggregateTable.Id, out var value);
				value?.Dispose();
			}
		}
		return deleted;
	}

	public async Task<List<Guid>> DeleteAggregateTableAsync(AggregateTable aggregateTable)
	{
		List<Guid> deleted = new List<Guid>();
		IAggregateTableRepository aggregateTableRepository = _aggregateTableRepository;
		Guid? relativeTableId = aggregateTable.Id;
		foreach (AggregateTable item in await aggregateTableRepository.GetAggregateTablesAsync(null, relativeTableId))
		{
			IEnumerable<Guid> first = deleted;
			deleted = first.Concat(await DeleteAggregateTableAsync(item)).ToList();
		}
		List<AggregateTableField> aggregateTableFields = await _aggregateTableRepository.GetAggregateTableFieldsAsync(aggregateTable.Id);
		await _aggregateTableRepository.DeleteAggregateTableFieldsAsync(aggregateTableFields);
		List<AggregateTableFilter> list = await _aggregateTableRepository.GetAggregateTableFiltersAsync(aggregateTable.Id);
		list.ForEach((AggregateTableFilter p) =>
		{
			_dataPipelineService.ReleasePipeline("Aggregate", p.Id.ToString());
		});
		await _aggregateTableRepository.DeleteAggregateTableFiltersAsync(list);
		deleted.Add(aggregateTable.Id);
		await _aggregateTableRepository.DeleteAsync(aggregateTable);
		await DataMigratorHelper.RunDropAsync(projectAccessor, dataRuntimeConfig.GetCurrentProvider(), aggregateTable.Id.ToString());
		_ = (await projectAccessor.GetProjectAsync()).Info.Id.ToLower() + "_data";
		if (_dicTimer.ContainsKey("CleanupBackupJob" + aggregateTable.Id))
		{
			_dicTimer.Remove("CleanupBackupJob" + aggregateTable.Id, out var value);
			value?.Dispose();
		}
		return deleted;
	}

	public Task<bool> ExistRelativeFieldsAsync(string[] fieldIds)
	{
		return _aggregateTableRepository.ExistRelativeFieldsAsync(fieldIds);
	}

	public async Task<AggregateTable> CreateReplicasAsync(Guid aggregateTableId, Guid? folderId = null)
	{
		AggregateTable aggregateTable = await FindAndValidate(aggregateTableId);
		if ((await _aggregateTableRepository.GetAggregateTableFieldsAsync(aggregateTableId)).Count == 0)
		{
			throw new Exception("该数据表字段配置为空，请先进行字段配置");
		}
		List<AggregateTableField> aggregateTableFields = await _aggregateTableRepository.GetAggregateTableFieldsAsync(aggregateTableId);
		List<AggregateTableField> olds = aggregateTableFields.Select((AggregateTableField x) => x.Clone()).ToList();
		List<AggregateTableFilter> aggregateTableFilters = await _aggregateTableRepository.GetAggregateTableFiltersAsync(aggregateTableId);
		List<AggregateTableTrigger> aggregateTableTriggers = await _aggregateTableRepository.GetAggregateTableTriggersAsync(aggregateTableId);
		await _dataConfigService.ReorderAsync(aggregateTable.FolderId, null, aggregateTable.Sort + 1);
		AggregateTable aggregateTable2 = new AggregateTable
		{
			Id = Guid.NewGuid(),
			CreateDateTime = DateTime.Now,
			RelativeType = aggregateTable.RelativeType,
			RelativeTableId = aggregateTable.RelativeTableId,
			FolderId = (folderId ?? aggregateTable.FolderId)
		};
		AggregateTable aggregateTable3 = aggregateTable2;
		aggregateTable3.Name = await GeneReplicasNameAsync(aggregateTable.Name);
		aggregateTable2.PreConditionType = aggregateTable.PreConditionType;
		aggregateTable2.Sort = aggregateTable.Sort + 1;
		aggregateTable2.StorageConfig_EnableClear = aggregateTable.StorageConfig_EnableClear;
		aggregateTable2.StorageConfig_RetentionValue = aggregateTable.StorageConfig_RetentionValue;
		aggregateTable2.StorageConfig_RetentionUnit = aggregateTable.StorageConfig_RetentionUnit;
		aggregateTable2.StorageConfig_BackupBeforeClear = aggregateTable.StorageConfig_BackupBeforeClear;
		aggregateTable2.StorageConfig_BackupPath = aggregateTable.StorageConfig_BackupPath;
		aggregateTable2.OperationMode = aggregateTable.OperationMode;
		aggregateTable2.OperationTypes = aggregateTable.OperationTypes;
		aggregateTable2.FunctionMode = aggregateTable.FunctionMode;
		aggregateTable2.FunctionTypes = aggregateTable.FunctionTypes;
		aggregateTable2.ExtendedHeaders = aggregateTable.ExtendedHeaders;
		aggregateTable2.Enable = false;
		AggregateTable replicasTable = aggregateTable2;
		await _aggregateTableRepository.AddAsync(replicasTable);
		List<AggregateTableField> replicasFields = new List<AggregateTableField>();
		DeFormularExchange(olds, removeBrackets: false);
		olds.ForEach((AggregateTableField item) =>
		{
			replicasFields.Add(new AggregateTableField
			{
				Id = AggregateTableField.GeneId(),
				FieldName = item.FieldName,
				RelativeFieldId = item.RelativeFieldId,
				Formula = item.Formula,
				GroupType = item.GroupType,
				HandleType = item.HandleType,
				AggregateTableId = replicasTable.Id,
				FieldType = item.FieldType,
				Sort = item.Sort
			});
		});
		FormulaExchange(replicasFields);
		if (replicasFields.Any())
		{
			await _aggregateTableRepository.AddAggregateTableFieldsAsync(replicasFields);
		}
		List<AggregateTableFilter> replicasFilters = new List<AggregateTableFilter>();
		aggregateTableFilters.ForEach((AggregateTableFilter item) =>
		{
			AggregateTableField prevField = aggregateTableFields.FirstOrDefault((AggregateTableField o) => o.Id == item.AggregateTableFieldId);
			replicasFilters.Add(new AggregateTableFilter
			{
				ConditionType = item.ConditionType,
				Content = item.Content,
				CustomUnit = item.CustomUnit,
				CustomValue = item.CustomValue,
				AggregateTableId = replicasTable.Id,
				AggregateTableFieldId = (replicasFields.FirstOrDefault((AggregateTableField o) => o.FieldName.Equals(prevField?.FieldName))?.Id ?? string.Empty),
				FieldType = item.FieldType
			});
		});
		if (replicasFilters.Any())
		{
			await _aggregateTableRepository.AddAggregateTableFiltersAsync(replicasFilters);
		}
		List<AggregateTableTrigger> replicasTriggers = new List<AggregateTableTrigger>();
		aggregateTableTriggers.ForEach((AggregateTableTrigger item) =>
		{
			replicasTriggers.Add(new AggregateTableTrigger
			{
				Condition = item.Condition,
				ConditionDetail = item.ConditionDetail,
				EffectiveDateTime = item.EffectiveDateTime,
				FrequencyCheck = item.FrequencyCheck,
				FrequencyUnit = item.FrequencyUnit,
				FrequencyValue = item.FrequencyValue,
				MatchAll = item.MatchAll,
				TriggerType = item.TriggerType,
				AggregateTableId = replicasTable.Id,
				IsEnable = item.IsEnable
			});
		});
		if (replicasTriggers.Any())
		{
			await _aggregateTableRepository.AddAggregateTableTriggersAsync(replicasTriggers);
		}
		await SyncTableAsync(replicasTable.Id, aggregateTable.RelativeTableId);
		await SyncTableAsync(aggregateTableId, aggregateTable.RelativeTableId, olds.Select((AggregateTableField x) => DataMigratorHelper.ConvertToMig(x, dataMigrationProviders, aggregateTableId.ToString())));
		return replicasTable;
	}

	private Task PushToDataPipelineAsync(AggregateTable replicasTable, AggregateTableTrigger? onlyTrigger = null)
	{
		if (KnowsDbCode.IsMysql(dataRuntimeConfig.EngineCode))
		{
			return PushToDataPipelineAsync<MySQLMetadataInfo, MySQLMetadataFieldInfo>(replicasTable, "MySQL", (MySQLMetadataInfo x, List<DataAggregationConfigItem> y) => new MySQLDataPoolConfig(Guid.NewGuid().ToString(), x, y), onlyTrigger);
		}
		if (KnowsDbCode.IsSqlServer(dataRuntimeConfig.EngineCode))
		{
			return PushToDataPipelineAsync<SqlServerMetadataInfo, SqlServerMetadataFieldInfo>(replicasTable, "SqlServer", (SqlServerMetadataInfo x, List<DataAggregationConfigItem> y) => new SqlServerDataPoolConfig(Guid.NewGuid().ToString(), x, y), onlyTrigger);
		}
		if (KnowsDbCode.IsMariaDB(dataRuntimeConfig.EngineCode))
		{
			return PushToDataPipelineAsync<MariaDbMetadataInfo, MariaDbMetadataFieldInfo>(replicasTable, "MariaDb", (MariaDbMetadataInfo x, List<DataAggregationConfigItem> y) => new MariaDbDataPoolConfig(Guid.NewGuid().ToString(), x, y), onlyTrigger);
		}
		if (KnowsDbCode.IsSqlite(dataRuntimeConfig.EngineCode))
		{
			return PushToDataPipelineAsync<SqliteMetadataInfo, SqliteMetadataFieldInfo>(replicasTable, "Sqlite", (SqliteMetadataInfo x, List<DataAggregationConfigItem> y) => new SqliteDataPoolConfig(Guid.NewGuid().ToString(), x, y), onlyTrigger);
		}
		if (KnowsDbCode.IsPostgreSql(dataRuntimeConfig.EngineCode))
		{
			return PushToDataPipelineAsync<PostgresMetadataInfo, PostgresMetadataFieldInfo>(replicasTable, "Postgres", (PostgresMetadataInfo x, List<DataAggregationConfigItem> y) => new PostgresDataPoolConfig(Guid.NewGuid().ToString(), x, y), onlyTrigger);
		}
		if (KnowsDbCode.IsOracle(dataRuntimeConfig.EngineCode))
		{
			return PushToDataPipelineAsync<OracleMetadataInfo, OracleMetadataFieldInfo>(replicasTable, "Oracle", (OracleMetadataInfo x, List<DataAggregationConfigItem> y) => new OracleDataPoolConfig(Guid.NewGuid().ToString(), x, y), onlyTrigger);
		}
		throw new NotSupportedException(dataRuntimeConfig.EngineCode);
	}

	private async Task PushToStorageSettingsAsync(AggregateTable aggregateTable)
	{
		string text = (await projectAccessor.GetProjectAsync()).Info.Id.ToLower();
		string database = text + "_data";
		if (_dicTimer.ContainsKey("CleanupBackupJob" + aggregateTable.Id))
		{
			_dicTimer.Remove("CleanupBackupJob" + aggregateTable.Id, out var value);
			value?.Dispose();
		}
		if (!aggregateTable.StorageConfig_EnableClear)
		{
			return;
		}
		BackupJob item = (aggregateTable.StorageConfig_BackupBeforeClear ? new BackupJob(_dataSourceProvider, _dataOperatorHelper)
		{
			Input = new BackupInput
			{
				Database = database,
				Table = aggregateTable.Id.ToString(),
				KeepsFunction = (DateTime _) => _,
				ProjectId = text,
				BasePath = aggregateTable.StorageConfig_BackupPath
			}
		} : null);
		CleanJob item2 = new CleanJob(_dataSourceProvider, _dataOperatorHelper)
		{
			Input = new CleanInput
			{
				Database = database,
				Table = aggregateTable.Id.ToString(),
				KeepsFunction = (DateTime dt) => aggregateTable.GetRetainDateTime(dt),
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
			if (_dicTimer.TryGetValue("CleanupBackupJob" + aggregateTable.Id, out Timer value3))
			{
				TimeSpan dueTime2 = TimeSpan.FromDays(1.0);
				TimeSpan period2 = TimeSpan.MaxValue;
				SIOTPollingDataSource.TimerTimeSpanAdjustment(ref dueTime2, ref period2);
				value3.Change(dueTime2, period2);
				_dicTimer["CleanupBackupJob" + aggregateTable.Id] = value3;
			}
		}, new Tuple<BackupJob, CleanJob>(item, item2), dueTime, period);
		_dicTimer.TryAdd("CleanupBackupJob" + aggregateTable.Id, value2);
	}

	private static void FormulaUpdate(List<AggregateTableField> prevAggregateTableFields, List<AggregateTableField> curAggregateTableFields)
	{
		if (prevAggregateTableFields == null || curAggregateTableFields == null || !prevAggregateTableFields.Any() || !curAggregateTableFields.Any())
		{
			return;
		}
		IEnumerable<AggregateTableField> enumerable = from prevItem in prevAggregateTableFields
			join curItem in curAggregateTableFields on prevItem.Id equals curItem.Id
			where prevItem.FieldName != curItem.FieldName
			select prevItem;
		if (!enumerable.Any())
		{
			return;
		}
		foreach (AggregateTableField curAggregateTableField in curAggregateTableFields)
		{
			if (string.IsNullOrWhiteSpace(curAggregateTableField.Formula))
			{
				continue;
			}
			foreach (AggregateTableField item in enumerable)
			{
				curAggregateTableField.Formula = curAggregateTableField.Formula.Replace("[" + item.FieldName + "]", "[" + curAggregateTableFields.FirstOrDefault((AggregateTableField o) => o.Id == item.Id)?.FieldName + "]");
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
		IEnumerable<string> source = (await _aggregateTableRepository.GetAggregateTablesFuzzyAsync(tableName)).Select((AggregateTable o) => o.Name);
		int num2 = 1;
		string text3 = tableName + "-" + num2.ToString().PadLeft(4, '0');
		while (num2 < 10000 && source.Contains(text3))
		{
			num2++;
			text3 = tableName + "-" + num2.ToString().PadLeft(4, '0');
		}
		return text3;
	}

	public void FormulaExchange(List<AggregateTableField> aggregateTableFields)
	{
		if (aggregateTableFields == null || !aggregateTableFields.Any())
		{
			return;
		}
		Dictionary<string, string> dictionary = aggregateTableFields.ToDictionary((AggregateTableField k) => k.FieldName, (AggregateTableField v) => v.Id ?? string.Empty);
		foreach (AggregateTableField aggregateTableField in aggregateTableFields)
		{
			if (string.IsNullOrWhiteSpace(aggregateTableField.Formula))
			{
				continue;
			}
			foreach (string key in dictionary.Keys)
			{
				aggregateTableField.Formula = aggregateTableField.Formula.Replace("[" + key + "]", "[" + dictionary[key] + "]");
			}
		}
	}

	public void DeFormularExchange(List<AggregateTableField> aggregateTableFields, bool removeBrackets)
	{
		if (aggregateTableFields == null || !aggregateTableFields.Any())
		{
			return;
		}
		Dictionary<string, string> dictionary = aggregateTableFields.ToDictionary((AggregateTableField k) => k.Id ?? string.Empty, (AggregateTableField v) => v.FieldName ?? string.Empty);
		foreach (AggregateTableField aggregateTableField in aggregateTableFields)
		{
			if (string.IsNullOrWhiteSpace(aggregateTableField.Formula))
			{
				continue;
			}
			foreach (string key in dictionary.Keys)
			{
				aggregateTableField.Formula = (removeBrackets ? aggregateTableField.Formula.Replace("[" + key + "]", dictionary[key] ?? "") : aggregateTableField.Formula.Replace("[" + key + "]", "[" + dictionary[key] + "]"));
			}
		}
	}

	public async Task InitAggregateTableDataPipelines()
	{
		await InitAggregateTableStruct();
		List<AggregateTable> list = (await _aggregateTableRepository.GetAllAsync()).ToList();
		foreach (AggregateTable aggregateTable in list)
		{
			if (aggregateTable.Enable)
			{
				await PushToDataPipelineAsync(aggregateTable);
				await PushToStorageSettingsAsync(aggregateTable);
			}
		}
	}

	public Task ReleaseAggregateTableDataPipelines()
	{
		_dataPipelineService.ReleasePipeline("Aggregate");
		return Task.CompletedTask;
	}

	public async Task InitAggregateTableStruct()
	{
		_ = 2;
		try
		{
			List<AggregateTable> list = (await _aggregateTableRepository.GetAllAsync()).ToList();
			foreach (AggregateTable aggregateTable in list)
			{
				(await _aggregateTableRepository.GetAggregateTableFieldsAsync(aggregateTable.Id)).Select((AggregateTableField x) => x.Clone()).ToList();
				await SyncTableAsync(aggregateTable.Id, aggregateTable.RelativeTableId);
			}
		}
		catch (Exception ex)
		{
			_logger.LogError(ex.ToString());
		}
	}

	public async Task InitMultipleLanguageFieldsAsync()
	{
		if (_aggregateTableRepository.GetAllAggregateTableFieldCount() == 0L || _aggregateTableRepository.GetMultipleLanguageAggregateTableFieldCount() > 0)
		{
			return;
		}
		List<AggregateTableField> groupedFields = await _aggregateTableRepository.GetGroupedAggregateTableFieldsAsync();
		string[] relativeFieldIds = groupedFields.Select((AggregateTableField aggregateTableField) => aggregateTableField.RelativeFieldId).Distinct().ToArray();
		List<FilingTableField> source = await _filingTableRepository.GetFilingTableFieldsAsync(relativeFieldIds);
		List<AggregateTableField> list = new List<AggregateTableField>();
		foreach (AggregateTableField groupedField in groupedFields)
		{
			FilingTableField filingTableField = source.FirstOrDefault((FilingTableField filingTableField2) => filingTableField2.Id == groupedField.RelativeFieldId);
			if (filingTableField != null && filingTableField.IsMultipleLanguage)
			{
				groupedField.IsMultipleLanguage = true;
				list.Add(groupedField);
			}
		}
		if (list.Count > 0)
		{
			await _aggregateTableRepository.UpdateAggregateTableFieldsAsync(list);
		}
	}

	internal static string? GetSupplementTime(HandleType type)
	{
		return type switch
		{
			HandleType.按年 => "-01-01 00:00:00", 
			HandleType.按月 => "-01 00:00:00", 
			HandleType.按日 => "00:00:00", 
			HandleType.按时 => "00:00", 
			HandleType.按分 => ":00", 
			_ => null, 
		};
	}

	public async Task PushToDataPipelineAsync<TMetadataInfo, TMetadataFieldInfo>(AggregateTable aggregateTable, string metadataType, Func<TMetadataInfo, List<DataAggregationConfigItem>, IDataPoolConfig> dataPoolConfigBuilder, AggregateTableTrigger? onlyTrigger = null) where TMetadataInfo : SQLMetadataInfo<TMetadataFieldInfo>, new() where TMetadataFieldInfo : SQLMetadataFieldInfo, new()
	{
		if (aggregateTable == null)
		{
			return;
		}
		string text = (await projectAccessor.GetProjectAsync())?.Info.Id.ToLower();
		if (text == null)
		{
			return;
		}
		string database = text + "_data";
		List<TMetadataFieldInfo> sourceTableFieldsInfo = new List<TMetadataFieldInfo>();
		Dictionary<string, string> sourceTableFieldsIdNameMap = new Dictionary<string, string>
		{
			["数据ID"] = "_id",
			["_id"] = "_id",
			["更新时间"] = "更新时间",
			["记录时间"] = "记录时间"
		};
		switch (aggregateTable.RelativeType)
		{
		case CMS.Unit.DataConfig.Models.Enums.NodeType.FilingTable:
		case CMS.Unit.DataConfig.Models.Enums.NodeType.Business:
			(await _filingTableRepository.GetFilingTableFieldsAsync(aggregateTable.RelativeTableId)).ForEach((FilingTableField item) =>
			{
				sourceTableFieldsInfo.Add(new TMetadataFieldInfo
				{
					TableName = aggregateTable.RelativeTableId.ToString(),
					Name = item.FieldName,
					ColumnName = item.FieldName,
					Type = ToFieldDataType(item.FieldType)
				});
				sourceTableFieldsIdNameMap.Add(item.Id ?? string.Empty, item.FieldName);
			});
			sourceTableFieldsInfo.Add(new TMetadataFieldInfo
			{
				TableName = aggregateTable.RelativeTableId.ToString(),
				Name = "记录时间",
				ColumnName = "记录时间",
				Type = FieldDataType.DateTime
			});
			break;
		case CMS.Unit.DataConfig.Models.Enums.NodeType.AggregateTable:
			(await _aggregateTableRepository.GetAggregateTableFieldsAsync(aggregateTable.RelativeTableId)).ForEach((AggregateTableField item) =>
			{
				sourceTableFieldsInfo.Add(new TMetadataFieldInfo
				{
					TableName = aggregateTable.RelativeTableId.ToString(),
					Name = item.FieldName,
					ColumnName = item.FieldName,
					Type = ToFieldDataType(item.FieldType),
					SupplementTime = GetSupplementTime(item.HandleType)
				});
				sourceTableFieldsInfo.Add(new TMetadataFieldInfo
				{
					TableName = aggregateTable.RelativeTableId.ToString(),
					Name = "记录时间",
					ColumnName = "记录时间",
					Type = FieldDataType.DateTime
				});
				sourceTableFieldsIdNameMap.Add(item.Id ?? string.Empty, item.FieldName);
			});
			break;
		default:
			throw new NotSupportedException("RelativeType");
		}
		TMetadataInfo sourceTableMySQLMetadataInfo = new TMetadataInfo
		{
			ID = aggregateTable.RelativeTableId.ToString(),
			ConnectionString = dataRuntimeConfig.CreateConnectionString(database),
			Type = metadataType,
			MetadataFieldInfos = sourceTableFieldsInfo
		};
		await _aggregateTableRepository.GetAggregateTableFiltersAsync(aggregateTable.Id);
		List<AggregateTableField> aggregateTableFields = await _aggregateTableRepository.GetAggregateTableFieldsAsync(aggregateTable.Id);
		DeFormularExchange(aggregateTableFields, removeBrackets: true);
		List<TMetadataFieldInfo> aggregateTableFieldsInfo = new List<TMetadataFieldInfo>();
		aggregateTableFields.Sort((AggregateTableField x, AggregateTableField y) => x.Sort - y.Sort);
		aggregateTableFields.ForEach((AggregateTableField item) =>
		{
			aggregateTableFieldsInfo.Add(new TMetadataFieldInfo
			{
				TableName = aggregateTable.Id.ToString(),
				Name = item.FieldName,
				ColumnName = item.FieldName,
				Type = ((item.FieldType == FieldType.数值) ? FieldDataType.Numeric : ((item.FieldType == FieldType.文本) ? FieldDataType.Text : ((item.FieldType == FieldType.日期) ? FieldDataType.DateTime : FieldDataType.Text))),
				SupplementTime = GetSupplementTime(item.HandleType)
			});
		});
		TMetadataInfo aggregateTableMySQLMetadataInfo = new TMetadataInfo
		{
			ID = aggregateTable.Id.ToString(),
			ConnectionString = (dataRuntimeConfig.CreateConnectionString(database) ?? string.Empty),
			Type = metadataType,
			MetadataFieldInfos = aggregateTableFieldsInfo
		};
		List<DataAggregationConfigItem> dataAggregationConfigItems = new List<DataAggregationConfigItem>();
		aggregateTableFields.ForEach((AggregateTableField item) =>
		{
			dataAggregationConfigItems.Add(new DataAggregationConfigItem(item.FieldName, AggregateTableConditionType.今天, sourceTableFieldsIdNameMap.TryGetValue(item.RelativeFieldId ?? string.Empty, out string value) ? value : string.Empty, item.GroupType, item.HandleType, item.FieldType, item.Formula));
		});
		List<FormulaCalculationUnitConfig> formulaConfigs = new List<FormulaCalculationUnitConfig>();
		aggregateTableFields.OrderBy((AggregateTableField p) => p.Sort).ToList().ForEach((AggregateTableField item) =>
		{
			if (!string.IsNullOrWhiteSpace(item.Formula))
			{
				formulaConfigs.Add(new FormulaCalculationUnitConfig(Guid.NewGuid().ToString(), item.Formula, item.FieldName, $"{item.AggregateTableId}_{item.Id}"));
			}
		});
		MultipleDataAggregationUnitConfig multipleDataAggregationUnitConfig = new MultipleDataAggregationUnitConfig(Guid.NewGuid().ToString(), sourceTableMySQLMetadataInfo, dataAggregationConfigItems, aggregateTable.Id.ToString(), database);
		List<AggregateTableTrigger> list = ((onlyTrigger == null) ? (await _aggregateTableRepository.GetAggregateTableTriggersAsync(aggregateTable.Id)).Where((AggregateTableTrigger p) => p.IsEnable).ToList() : new List<AggregateTableTrigger> { onlyTrigger });
		list.ForEach((AggregateTableTrigger trigger) =>
		{
			DataSourceBuilder sourceBuilder = CreateDataSource(trigger, aggregateTableFields, aggregateTable);
			DataProcessingUnitBuilder dataProcessingUnitBuilder = AppendProcessingUnit(aggregateTable, sourceBuilder, formulaConfigs, multipleDataAggregationUnitConfig);
			IDataPoolConfig dataPoolConfig = dataPoolConfigBuilder(aggregateTableMySQLMetadataInfo, dataAggregationConfigItems);
			if (dataPoolConfig is IDataDebugConfig dataDebugConfig)
			{
				dataDebugConfig.EnableDataDebug(aggregateTable.Id, aggregateTable.Name);
			}
			DataPoolBuilder builder = dataProcessingUnitBuilder.ToPool().WithConfig(dataPoolConfig);
			DataPipeline dataPipelines = _dataPipelineBuilder.BuildDataPipeline(builder);
			_dataPipelineService.ReleasePipeline("Aggregate", trigger.Id.ToString());
			_dataPipelineService.InitPipeline("Aggregate", trigger.Id.ToString(), dataPipelines);
		});
	}

	private DataSourceBuilder CreateDataSource(AggregateTableTrigger trigger, List<AggregateTableField> aggregateTableFields, AggregateTable aggregateTable)
	{
		DataSourceBuilder result = null;
		switch (trigger.TriggerType)
		{
		case TriggerType.定时触发:
			result = CreatePollingDataSource(trigger, aggregateTableFields);
			break;
		case TriggerType.变量触发:
			result = CreateListeningDataSource(trigger, aggregateTableFields);
			break;
		case TriggerType.实时触发:
			result = CreateTableCompleteDataSource(aggregateTable);
			break;
		case TriggerType.外设触发:
			result = CreatePeripheralDataSource(trigger, aggregateTableFields);
			break;
		}
		return result;
	}

	private DataSourceBuilder CreateTableCompleteDataSource(AggregateTable aggregateTable)
	{
		return new DataSourceBuilder(_dataPipelineFactory).WithConfig(new TableCompleteDataSourceConfig(Guid.NewGuid().ToString(), aggregateTable.RelativeTableId.ToString()));
	}

	private DataSourceBuilder CreatePeripheralDataSource(AggregateTableTrigger trigger, List<AggregateTableField> aggregateTableField)
	{
		return new DataSourceBuilder(_dataPipelineFactory).WithConfig(new PeripheralDataSourceConfig(Guid.NewGuid().ToString(), trigger.FrequencyCheck ? new int?(trigger.FrequencyValue) : ((int?)null), trigger.FrequencyUnit)
		{
			Peripherals = trigger.DeviceData,
			MetadataFieldInfos = aggregateTableField.Select((AggregateTableField item) => new SIOTMetadataFieldInfo
			{
				Name = item.FieldName,
				Type = ((item.FieldType == FieldType.数值) ? FieldDataType.Numeric : ((item.FieldType == FieldType.文本) ? FieldDataType.Text : ((item.FieldType == FieldType.日期) ? FieldDataType.DateTime : FieldDataType.Text)))
			}).ToList()
		});
	}

	private DataSourceBuilder CreateListeningDataSource(AggregateTableTrigger trigger, List<AggregateTableField> aggregateTableField)
	{
		return new DataSourceBuilder(_dataPipelineFactory).WithConfig(new SIOTListeningDataSourceConfig(Guid.NewGuid().ToString(), new SIOTMetadataInfo
		{
			ID = Guid.NewGuid().ToString(),
			Type = "SIOT",
			MetadataFieldInfos = aggregateTableField.Select((AggregateTableField item) => new SIOTMetadataFieldInfo
			{
				Name = item.FieldName,
				Type = ((item.FieldType == FieldType.数值) ? FieldDataType.Numeric : ((item.FieldType == FieldType.文本) ? FieldDataType.Text : ((item.FieldType == FieldType.日期) ? FieldDataType.DateTime : FieldDataType.Text)))
			}).ToList()
		}, trigger.Condition, trigger.ConditionDetail, trigger.FrequencyCheck ? new int?(trigger.FrequencyValue) : ((int?)null), trigger.FrequencyUnit, isFillMetadataVariableValue: true, isListenToTableVariable: false));
	}

	private DataSourceBuilder CreatePollingDataSource(AggregateTableTrigger trigger, List<AggregateTableField> aggregateTableField)
	{
		return new DataSourceBuilder(_dataPipelineFactory).WithConfig(new SIOTPollingDataSourceConfig(Guid.NewGuid().ToString(), trigger.FrequencyUnit, trigger.FrequencyValue, new SIOTMetadataInfo
		{
			ID = Guid.NewGuid().ToString(),
			Type = "SIOT",
			MetadataFieldInfos = aggregateTableField.Select((AggregateTableField item) => new SIOTMetadataFieldInfo
			{
				Name = item.FieldName,
				Type = ((item.FieldType == FieldType.数值) ? FieldDataType.Numeric : ((item.FieldType == FieldType.文本) ? FieldDataType.Text : ((item.FieldType == FieldType.日期) ? FieldDataType.DateTime : FieldDataType.Text)))
			}).ToList()
		}, trigger.EffectiveDateTime ?? DateTime.MaxValue, isAggregateTable: true, trigger.MatchAll ? trigger.Condition : null));
	}

	private static DataProcessingUnitBuilder AppendProcessingUnit(AggregateTable aggregateTable, DataSourceBuilder sourceBuilder, List<FormulaCalculationUnitConfig> formulaConfigs, MultipleDataAggregationUnitConfig multipleDataAggregationUnitConfig)
	{
		DataProcessingUnitBuilder dataProcessingUnitBuilder = sourceBuilder.AddProcessingUnit().WithConfig(new EnvironmentUnitConfig(Guid.NewGuid().ToString()));
		dataProcessingUnitBuilder = dataProcessingUnitBuilder.AddProcessingUnit().WithConfig(multipleDataAggregationUnitConfig);
		if (formulaConfigs.Count != 0)
		{
			for (int k = 0; k < formulaConfigs.Count; k++)
			{
				FormulaCalculationUnitConfig config = formulaConfigs[k];
				dataProcessingUnitBuilder = dataProcessingUnitBuilder.AddProcessingUnit().WithConfig(config);
			}
		}
		return dataProcessingUnitBuilder.AddProcessingUnit().WithConfig(new DataDebugDataProcessingUnitConfig(Guid.NewGuid().ToString(), aggregateTable.Id, aggregateTable.Name, sourceBuilder.Config.ID));
	}

	private void AggregateTableFieldsSupplement(Guid aggregateTableId, ref List<AggregateTableField>? aggregateTableFields)
	{
		foreach (ITableColumnsFilter tableColumnsFilter in tableColumnsFilters)
		{
			aggregateTableFields = tableColumnsFilter.FilteredAggregateTable(aggregateTableId, aggregateTableFields);
		}
	}

	private async Task<AggregateTable> FindAndValidate(Guid aggregateTableId)
	{
		return (await _aggregateTableRepository.FindAsync(aggregateTableId)) ?? throw new Exception("Aggregate table is not found!");
	}

	private static FieldDataType ToFieldDataType(FieldType fieldType)
	{
		return fieldType switch
		{
			FieldType.数值 => FieldDataType.Numeric, 
			FieldType.日期 => FieldDataType.DateTime, 
			_ => FieldDataType.Text, 
		};
	}

	private async Task<List<SQLMetadataFieldInfo>> GetSourceFields(AggregateTable aggregateTable)
	{
		List<SQLMetadataFieldInfo> list = new List<SQLMetadataFieldInfo>();
		if (aggregateTable.RelativeType == CMS.Unit.DataConfig.Models.Enums.NodeType.AggregateTable)
		{
			foreach (AggregateTableField item in await _aggregateTableRepository.GetAggregateTableFieldsAsync(aggregateTable.RelativeTableId))
			{
				list.Add(new SQLMetadataFieldInfo
				{
					ColumnName = item.FieldName,
					Name = item.Id,
					Type = ToFieldDataType(item.FieldType)
				});
			}
		}
		else
		{
			list.Add(new SQLMetadataFieldInfo
			{
				ColumnName = "记录时间",
				Name = "记录时间",
				Type = FieldDataType.DateTime
			});
			foreach (FilingTableField item2 in await _filingTableRepository.GetFilingTableFieldsAsync(aggregateTable.RelativeTableId))
			{
				list.Add(new SQLMetadataFieldInfo
				{
					ColumnName = item2.FieldName,
					Name = item2.Id,
					Type = ToFieldDataType(item2.FieldType)
				});
			}
		}
		return list;
	}

	private string ResolveGroupValue(AggregateTableField groupField, object? value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		if (groupField.FieldType != FieldType.日期)
		{
			return value.ToString();
		}
		DateTime dateTime = ((!(value is DateTime dateTime2)) ? Convert.ToDateTime(value) : dateTime2);
		return groupField.HandleType switch
		{
			HandleType.按年 => dateTime.ToString("yyyy"), 
			HandleType.按月 => dateTime.ToString("yyyy-MM"), 
			HandleType.按日 => dateTime.ToString("yyyy-MM-dd"), 
			HandleType.按时 => dateTime.ToString("yyyy-MM-dd HH"), 
			HandleType.按分 => dateTime.ToString("yyyy-MM-dd HH:mm"), 
			_ => dateTime.ToString("yyyy-MM-dd HH:mm:ss"), 
		};
	}

	private string ResolveGroupValues(List<AggregateTableField> groupFields, List<SQLMetadataFieldInfo> sourceFields, DataPoolEffectItem item)
	{
		List<string> list = new List<string>();
		foreach (AggregateTableField groupField in groupFields)
		{
			SQLMetadataFieldInfo sQLMetadataFieldInfo = sourceFields.FirstOrDefault((SQLMetadataFieldInfo sQLMetadataFieldInfo2) => sQLMetadataFieldInfo2.Name == groupField.RelativeFieldId);
			if (sQLMetadataFieldInfo != null)
			{
				object value = (item.New.ContainsKey(sQLMetadataFieldInfo.ColumnName) ? item.New[sQLMetadataFieldInfo.ColumnName] : null);
				list.Add(ResolveGroupValue(groupField, value));
			}
		}
		return string.Join("_", list);
	}

	private static int CalculateAggregationDelay(int records, int groups)
	{
		if (records <= 0 || groups <= 0)
		{
			return 0;
		}
		double num = Math.Sqrt(records) * 0.2;
		double num2 = (double)groups * 50.0;
		int num3 = (int)Math.Round(100.0 + num + num2);
		if (num3 < 50)
		{
			num3 = 50;
		}
		if (num3 > 600000)
		{
			num3 = 600000;
		}
		return num3;
	}

	private FilingTableField GetRelativeField(string id, List<FilingTableField> fields)
	{
		return fields.FirstOrDefault((FilingTableField x) => x.Id == id || x.FieldName == id) ?? throw new Exception("关联字段不存在，id:" + id);
	}

	public async Task<List<MigratorFieldInfo>> GetFieldsById(Guid id)
	{
		string cacheKey = $"aggregateFieldsById:{id}";
		if (_cache.TryGetValue<List<MigratorFieldInfo>>(cacheKey, out List<MigratorFieldInfo> value))
		{
			return value;
		}
		List<MigratorFieldInfo> list = await _aggregateTableRepository.GetFieldsById(id);
		MemoryCacheEntryOptions options = new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromMinutes(2.0)).AddExpirationToken(new CancellationChangeToken(_fieldsCts.Token));
		_cache.Set(cacheKey, list, options);
		return list;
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
