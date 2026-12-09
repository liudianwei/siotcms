using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.DataPersistence;
using CMS.DataPersistence.Data;
using CMS.Framework.Attributes;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Builder;
using CMS.Framework.DataPipline.Const;
using CMS.Framework.DataPipline.DataProcessingUnitImpl;
using CMS.Framework.DataPipline.DataSourceImpl;
using CMS.Framework.DataPipline.Services;
using CMS.Project.Abstractions;
using CMS.Unit.Data.Core.DataPoolImpl;
using CMS.Unit.Data.Core.Models.Metadata;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.Trend.Abstractions;
using CMS.Unit.Trend.Models;
using CMS.Unit.Trend.Repository.Abstractions;
using FastBIRe;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Trend;

public class CurveBusinessLabelTableService : ICurveBusinessLabelTableService
{
	private readonly DataPipelineFactory _dataPipelineFactory;

	private readonly DataPipelineBuilder _dataPipelineBuilder;

	private readonly IDataRuntimeConfig dataRuntimeConfig;

	private readonly IProjectAccessor _projectAccessor;

	private readonly ILogger<CurveBusinessLabelTableService> _logger;

	private readonly ICurveBusinessLabelRepository _curveBusinessLabelRepository;

	private readonly ICurveGroupRepository _curveGroupRepository;

	private readonly DataPipelineService _dataPipelineService;

	private readonly IVariableDataCache _dataCache;

	private readonly ISIOTListeningCurveGroupServiceFactory _SIOTListeningCurveGroupServiceFactory;

	private readonly IProjectServiceRunner _projectServiceRunner;

	private readonly IEnumerable<IDataMigrationProvider> providers;

	public CurveBusinessLabelTableService(ICurveBusinessLabelRepository curveBusinessLabelRepository, ICurveGroupRepository curveGroupRepository, DataPipelineFactory dataPipelineFactory, DataPipelineBuilder dataPipelineBuilder, DataPipelineService dataPipelineService, IProjectAccessor projectAccessor, IDataRuntimeConfig dataRuntimeConfig, ILogger<CurveBusinessLabelTableService> logger, IVariableDataCache dataCache, ISIOTListeningCurveGroupServiceFactory SIOTListeningCurveGroupServiceFactory, IProjectServiceRunner projectServiceRunner, IEnumerable<IDataMigrationProvider> providers)
	{
		_curveBusinessLabelRepository = curveBusinessLabelRepository ?? throw new ArgumentNullException("curveBusinessLabelRepository");
		_curveGroupRepository = curveGroupRepository ?? throw new ArgumentNullException("curveGroupRepository");
		this.dataRuntimeConfig = dataRuntimeConfig ?? throw new ArgumentNullException("dataRuntimeConfig");
		_dataPipelineFactory = dataPipelineFactory ?? throw new ArgumentNullException("dataPipelineFactory");
		_dataPipelineBuilder = dataPipelineBuilder ?? throw new ArgumentNullException("dataPipelineBuilder");
		_dataPipelineService = dataPipelineService ?? throw new ArgumentNullException("dataPipelineService");
		_projectAccessor = projectAccessor ?? throw new ArgumentNullException("projectAccessor");
		_logger = logger ?? throw new ArgumentNullException("logger");
		_dataCache = dataCache ?? throw new ArgumentNullException("dataCache");
		_SIOTListeningCurveGroupServiceFactory = SIOTListeningCurveGroupServiceFactory ?? throw new ArgumentNullException("SIOTListeningCurveGroupServiceFactory");
		_projectServiceRunner = projectServiceRunner ?? throw new ArgumentNullException("projectServiceRunner");
		this.providers = providers;
	}

	[Transactional]
	private async Task<bool> SyncTableSchemaAsync(int curveGroupId, IEnumerable<CurveBusinessLabel>? oldConfig = null)
	{
		oldConfig = oldConfig ?? new List<CurveBusinessLabel>();
		IEnumerable<CurveBusinessLabel> source = await _curveBusinessLabelRepository.GetByCurveGroupIdAsyc(curveGroupId);
		if (source.Any())
		{
			MigrateFillingField migrateFillingField = DataMigratorHelper.ModelTimeField(providers, ServiceUtils.GetTableName(curveGroupId));
			migrateFillingField.ExpandDateTime = false;
			await DataMigratorHelper.RunMigratorAsync(_projectAccessor, dataRuntimeConfig.GetCurrentProvider(), ServiceUtils.GetTableName(curveGroupId), source.Select((CurveBusinessLabel e) => new MigrateFillingField(e.Id.ToString(), e.Name, ServiceUtils.Convert(e.Type), providers, ServiceUtils.GetTableName(curveGroupId))
			{
				ExpandDateTime = false
			}).Concat(new MigrateFillingField[1] { migrateFillingField }), oldConfig.Select((CurveBusinessLabel e) => new MigrateFillingField(e.Id.ToString(), e.Name, ServiceUtils.Convert(e.Type), providers, ServiceUtils.GetTableName(curveGroupId))
			{
				ExpandDateTime = false
			}).Concat(new MigrateFillingField[1] { migrateFillingField }), _logger);
			return true;
		}
		await DropTableAsync(curveGroupId);
		return false;
	}

	private async Task DropTableAsync(int curveGroupId)
	{
		IDataSourceProvider currentProvider = dataRuntimeConfig.GetCurrentProvider();
		using MigrationService migSer = new MigrationService(currentProvider.GetDbConnection(await _projectAccessor.GetDBNameAsync()));
		string tableName = ServiceUtils.GetTableName(curveGroupId);
		if (migSer.Reader.TableExists(tableName))
		{
			await DataMigratorHelper.RunDropAsync(_projectAccessor, dataRuntimeConfig.GetCurrentProvider(), ServiceUtils.GetTableName(curveGroupId));
		}
	}

	public async Task StartDataPipelinesAsync()
	{
		foreach (CurveGroup item in await _curveGroupRepository.GetAllAsync())
		{
			await SyncDataPipelinesAsync(item.Id);
		}
	}

	[Transactional]
	public async Task SyncDataPipelinesAsync(int curveGroupId, bool keepStatus = false, IEnumerable<CurveBusinessLabel>? oldConfig = null)
	{
		bool hasRunned = await StopDataPipelinesAsync(curveGroupId);
		bool hasTable = await SyncTableSchemaAsync(curveGroupId, oldConfig);
		if (!keepStatus | hasRunned)
		{
			CurveGroup curveGroup = await _curveGroupRepository.FindAsync(curveGroupId);
			if (curveGroup != null)
			{
				await _SIOTListeningCurveGroupServiceFactory.StartAsync(curveGroup);
			}
			if (hasTable)
			{
				await PushToDataPipelineAsync(curveGroupId);
			}
		}
	}

	public async Task<bool> StopDataPipelinesAsync(int? curveGroupId = null)
	{
		bool isRunning = await _projectServiceRunner.GetServiceState("trend") == ProjectServiceState.Started;
		await _SIOTListeningCurveGroupServiceFactory.StopAsync(curveGroupId);
		if (curveGroupId.HasValue)
		{
			_dataPipelineService.ReleasePipeline("TrendBusinessLabelData", curveGroupId.Value.ToString());
		}
		else
		{
			_dataPipelineService.ReleasePipeline("TrendBusinessLabelData");
		}
		return isRunning;
	}

	private Task PushToDataPipelineAsync(int curveGroupId)
	{
		if (KnowsDbCode.IsMysql(dataRuntimeConfig.EngineCode))
		{
			return PushToDataPipelineAsync<MySQLMetadataInfo, MySQLMetadataFieldInfo>(curveGroupId, "MySQL", (MySQLMetadataInfo x) => new MySQLDataPoolConfig(Guid.NewGuid().ToString(), x));
		}
		if (KnowsDbCode.IsSqlServer(dataRuntimeConfig.EngineCode))
		{
			return PushToDataPipelineAsync<SqlServerMetadataInfo, SqlServerMetadataFieldInfo>(curveGroupId, "SqlServer", (SqlServerMetadataInfo x) => new SqlServerDataPoolConfig(Guid.NewGuid().ToString(), x));
		}
		if (KnowsDbCode.IsMariaDB(dataRuntimeConfig.EngineCode))
		{
			return PushToDataPipelineAsync<MariaDbMetadataInfo, MariaDbMetadataFieldInfo>(curveGroupId, "MariaDb", (MariaDbMetadataInfo x) => new MariaDbDataPoolConfig(Guid.NewGuid().ToString(), x));
		}
		if (KnowsDbCode.IsSqlite(dataRuntimeConfig.EngineCode))
		{
			return PushToDataPipelineAsync<SqliteMetadataInfo, SqliteMetadataFieldInfo>(curveGroupId, "Sqlite", (SqliteMetadataInfo x) => new SqliteDataPoolConfig(Guid.NewGuid().ToString(), x));
		}
		if (KnowsDbCode.IsPostgreSql(dataRuntimeConfig.EngineCode))
		{
			return PushToDataPipelineAsync<PostgresMetadataInfo, PostgresMetadataFieldInfo>(curveGroupId, "Postgres", (PostgresMetadataInfo x) => new PostgresDataPoolConfig(Guid.NewGuid().ToString(), x));
		}
		if (KnowsDbCode.IsOracle(dataRuntimeConfig.EngineCode))
		{
			return PushToDataPipelineAsync<OracleMetadataInfo, OracleMetadataFieldInfo>(curveGroupId, "Oracle", (OracleMetadataInfo x) => new OracleDataPoolConfig(Guid.NewGuid().ToString(), x));
		}
		throw new NotSupportedException(dataRuntimeConfig.EngineCode);
	}

	[Transactional]
	private async Task PushToDataPipelineAsync<TMetadataInfo, TMetadataFieldInfo>(int curveGroupId, string metadataType, Func<TMetadataInfo, IDataPoolConfig> dataPoolConfigBuilder) where TMetadataInfo : SQLMetadataInfo<TMetadataFieldInfo>, new() where TMetadataFieldInfo : SQLMetadataFieldInfo, new()
	{
		string tableName = ServiceUtils.GetTableName(curveGroupId);
		IEnumerable<CurveBusinessLabel> labels = await _curveBusinessLabelRepository.GetByCurveGroupIdAsyc(curveGroupId);
		TMetadataInfo val = new TMetadataInfo
		{
			ID = tableName
		};
		TMetadataInfo val2 = val;
		IDataRuntimeConfig dataRuntimeConfig = this.dataRuntimeConfig;
		val2.ConnectionString = dataRuntimeConfig.CreateConnectionString(await _projectAccessor.GetDBNameAsync());
		val.Type = metadataType;
		val.MetadataFieldInfos = labels.Select((CurveBusinessLabel e) => new TMetadataFieldInfo
		{
			TableName = tableName,
			Name = e.TagName,
			ColumnName = e.Name,
			Type = ((e.Type == EBusinessLabelType.Value) ? FieldDataType.Numeric : ((e.Type == EBusinessLabelType.Text) ? FieldDataType.Text : ((e.Type == EBusinessLabelType.Time) ? FieldDataType.DateTime : FieldDataType.Text)))
		}).ToList();
		IDataPoolConfig config = dataPoolConfigBuilder(val);
		DataPoolBuilder builder = new DataSourceBuilder(_dataPipelineFactory).WithConfig(new SIOTListeningLiteDataSourceConfig(Guid.NewGuid().ToString(), labels.Select((CurveBusinessLabel e) => e.TagName).Distinct().ToArray())).AddProcessingUnit().WithConfig(new SIOTExtractionDataProcessingUnitConfig(Guid.NewGuid().ToString(), labels.Select((CurveBusinessLabel e) => e.TagName).Distinct().ToArray(), isCheckDataQuality: false))
			.AddProcessingUnit()
			.WithConfig(new EnvironmentUnitConfig(Guid.NewGuid().ToString()))
			.ToPool()
			.WithConfig(config);
		DataPipeline dataPipelines = _dataPipelineBuilder.BuildDataPipeline(builder);
		_dataPipelineService.ReleasePipeline("TrendBusinessLabelData", curveGroupId.ToString());
		_dataPipelineService.InitPipeline("TrendBusinessLabelData", curveGroupId.ToString(), dataPipelines);
	}
}
