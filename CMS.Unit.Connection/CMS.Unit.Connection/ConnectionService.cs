using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.DataPersistence.Data;
using CMS.Environment;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Builder;
using CMS.Framework.DataPipline.DataPoolImpl;
using CMS.Framework.DataPipline.DataSourceImpl;
using CMS.Framework.DataPipline.Models.Metadata;
using CMS.Framework.DataPipline.Services;
using CMS.Framework.Variable;
using CMS.Project.Abstractions;
using CMS.Unit.Connection.Abstractions;
using CMS.Unit.Connection.DataProcessingUnitImpl;
using CMS.Unit.Connection.Models;
using CMS.Unit.Connection.Models.Dtos.OpcUa;
using CMS.Unit.Connection.Models.Enums;
using CMS.Unit.Connection.Repository.Abstractions;
using CMS.Unit.Connection.Services;
using CMS.Unit.Connection.Utils;
using CMS.Unit.Data.Core.DataSourceImpl;
using CMS.Unit.Peripheral;
using CMS.Unit.RuntimeValue;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Models.Filter;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Npgsql;
using SqlKata;
using SqlKata.Compilers;
using SqlKata.Execution;

namespace CMS.Unit.Connection;

public class ConnectionService : IConnectionService
{
	private static string SELECT = "select";

	private static string FROM = "from";

	private static string ASTERISK = "*";

	private static string[] AS = new string[6] { "as", "As", "aS", "AS", " ", "\t" };

	private static string CHAR = "Char";

	private static string NULL = "null";

	private readonly ILogger _logger;

	private readonly IConnectionItemRepository _connectionItemRepository;

	private readonly ITableItemRepository _tableItemRepository;

	private readonly IVariableQueryService _queryVariableService;

	private readonly ILanguageRoot _languageRoot;

	private readonly DataPipelineFactory _dataPipelineFactory;

	private readonly DataPipelineBuilder _dataPipelineBuilder;

	private readonly DataPipelineService _dataPipelineService;

	private readonly IHubContext<ConnectionHub> _connectionHubContext;

	private readonly IVariableTypeDeterminer _typeDeterminer;

	private readonly IVariableDataCache _variableDataCache;

	private readonly ICloudVariableItemRepository _cloudVariableItemRepository;

	private readonly ExecuteCacheManager _executeCacheManager;

	private readonly IServiceScopeFactory _serviceScopeFactory;

	private readonly AppEnvironment _appEnvironment;

	private readonly IProjectConnectionStringProvider _projectConnectionStringProvider;

	private readonly IDataRuntimeConfig _dataRuntimeConfig;

	public ConnectionService(IConnectionItemRepository connectionItemRepository, ITableItemRepository tableItemRepository, IVariableQueryService queryVariableService, ILanguageRoot languageRoot, DataPipelineFactory dataPipelineFactory, DataPipelineBuilder dataPipelineBuilder, DataPipelineService dataPipelineService, IHubContext<ConnectionHub> connectionHubContext, IVariableTypeDeterminer typeDeterminer, IVariableDataCache variableDataCache, ICloudVariableItemRepository cloudVariableItemRepository, ExecuteCacheManager executeCacheManager, IServiceScopeFactory serviceScopeFactory, AppEnvironment appEnvironment, ILogger<ConnectionService> logger, IProjectConnectionStringProvider projectConnectionStringProvider, IDataRuntimeConfig dataRuntimeConfig)
	{
		_logger = logger;
		_projectConnectionStringProvider = projectConnectionStringProvider;
		_dataRuntimeConfig = dataRuntimeConfig;
		_connectionItemRepository = connectionItemRepository;
		_tableItemRepository = tableItemRepository;
		_queryVariableService = queryVariableService;
		_languageRoot = languageRoot;
		_dataPipelineFactory = dataPipelineFactory;
		_dataPipelineBuilder = dataPipelineBuilder;
		_dataPipelineService = dataPipelineService;
		_connectionHubContext = connectionHubContext;
		_typeDeterminer = typeDeterminer;
		_variableDataCache = variableDataCache;
		_cloudVariableItemRepository = cloudVariableItemRepository;
		_executeCacheManager = executeCacheManager;
		_serviceScopeFactory = serviceScopeFactory;
		_appEnvironment = appEnvironment;
	}

	public Task<ConnectionItem> AddConnectionItemAsync(string name, ConnectionType connectionType, DatabaseType databaseType, AuthenticationType? authenticationType, string? server, int? port, string? database, string? databasePath, string? userName, string? password, string? configParams)
	{
		return _connectionItemRepository.AddAsync(new ConnectionItem
		{
			Name = name,
			ConnectionType = connectionType,
			DatabaseType = databaseType,
			AuthenticationType = authenticationType.GetValueOrDefault(),
			Server = server,
			Port = port,
			Database = database,
			DatabasePath = databasePath,
			UserName = userName,
			Password = password,
			Status = StatusType.Active,
			ConfigParams = configParams
		});
	}

	public Task<bool> AnyConnectionItemAsync(Expression<Func<ConnectionItem, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
	{
		return _connectionItemRepository.AnyAsync(predicate, cancellationToken);
	}

	public async Task<ConnectionItem?> GetConnectionItemAsync(long connectionItemId)
	{
		ConnectionItem connectionItem = await _connectionItemRepository.FindAsync(connectionItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (connectionItem.ConnectionType == ConnectionType.DBConnection)
		{
			ServiceHelper.FixDatabaseType(connectionItem, _projectConnectionStringProvider, _dataRuntimeConfig);
		}
		return connectionItem;
	}

	public Task<IEnumerable<ConnectionItem>> GetConnectionItemsAsync()
	{
		return _connectionItemRepository.GetAllAsync();
	}

	public async Task UpdateConnectionItemAsync(long connectionItemId, Func<ConnectionItem, Task<bool>> updatePredict)
	{
		ConnectionItem connectionItem = await _connectionItemRepository.FindAsync(connectionItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (connectionItem == null)
		{
			throw new Exception($"互联项ID:{connectionItemId}不存在, 请刷新重试");
		}
		if (await updatePredict(connectionItem).ConfigureAwait(continueOnCapturedContext: false))
		{
			await _connectionItemRepository.UpdateAsync(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public async Task DeleteConnectionItemAsync(long connectionItemId)
	{
		ConnectionItem connectionItem = await _connectionItemRepository.FindAsync(connectionItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (connectionItem == null)
		{
			throw new Exception($"互联项ID:{connectionItemId}不存在, 请刷新重试");
		}
		switch (connectionItem.ConnectionType)
		{
		case ConnectionType.Database:
		{
			List<TableItem> tableItems = await _tableItemRepository.GetTableItemsByConnectionItemIdsAsync(new long[1] { connectionItemId }).ConfigureAwait(continueOnCapturedContext: false);
			await _tableItemRepository.DeleteTableItemTriggersAsync(tableItems.Select((TableItem o) => o.Id).ToArray()).ConfigureAwait(continueOnCapturedContext: false);
			await _tableItemRepository.DeleteRangeAsync(tableItems).ConfigureAwait(continueOnCapturedContext: false);
			break;
		}
		case ConnectionType.Mqtt:
		{
			List<CloudVariableItem> entities = await _cloudVariableItemRepository.GetItemsByConnectionItemIdsAsync(new long[1] { connectionItemId }).ConfigureAwait(continueOnCapturedContext: false);
			await _cloudVariableItemRepository.DeleteRangeAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
			break;
		}
		}
		await _connectionItemRepository.DeleteAsync(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<(bool, string?)> ConnectionTestAsync(DatabaseType databaseType, AuthenticationType? authenticationType, string? server, int? port, string? database, string? databasePath, string? userName, string? password)
	{
		try
		{
			using DbConnection dbConnection = BuildDbConnection(databaseType, authenticationType, server, port, database, databasePath, userName, password);
			await dbConnection.OpenAsync().ConfigureAwait(continueOnCapturedContext: false);
			return (true, null);
		}
		catch (Exception ex)
		{
			return (false, ex.Message);
		}
	}

	public Task<List<string>> GetDatabaseTableNamesAsync(long connectionItemId)
	{
		return ExecuteAsync(connectionItemId, async (QueryFactory db, ConnectionItem connectionItem) =>
		{
			IEnumerable<object> enumerable = await (ConfiguredTaskAwaitable<IEnumerable<object>>)db.SelectAsync(connectionItem.DatabaseType switch
			{
				DatabaseType.MySQL => "show tables;", 
				DatabaseType.Sqlite => "select name from sqlite_master where type = 'table';", 
				DatabaseType.SqlServer => "select name from sysobjects where xtype='U';", 
				DatabaseType.PostgreSql => "select tablename from pg_tables WHERE schemaname='public';", 
				_ => throw new Exception($"Database type: {connectionItem.DatabaseType} is illegal!"), 
			}).ConfigureAwait(continueOnCapturedContext: false);
			List<string> list = new List<string>();
			foreach (dynamic item in enumerable)
			{
				string text = ((IDictionary<string, object>)item).Values.FirstOrDefault()?.ToString();
				if (!string.IsNullOrWhiteSpace(text))
				{
					list.Add(text);
				}
			}
			return list;
		});
	}

	public Task<List<string>> GetDatabaseTableFieldNamesAsync(long connectionItemId, string databaseTableName)
	{
		return ExecuteAsync(connectionItemId, async (QueryFactory db, ConnectionItem connectionItem) =>
		{
			string text;
			switch (connectionItem.DatabaseType)
			{
			case DatabaseType.MySQL:
			case DatabaseType.PostgreSql:
				text = "select COLUMN_NAME from information_schema.columns where table_schema=@table_schema and table_name = @database_table_name;";
				break;
			case DatabaseType.Sqlite:
				text = "pragma table_info(" + databaseTableName + ");";
				break;
			case DatabaseType.SqlServer:
				text = "sp_columns @database_table_name;";
				break;
			default:
				throw new Exception($"Database type: {connectionItem.DatabaseType} is illegal!");
			}
			string sql = text;
			IEnumerable<object> source = await (ConfiguredTaskAwaitable<IEnumerable<object>>)db.SelectAsync(sql, new
			{
				table_schema = connectionItem.Database,
				database_table_name = databaseTableName
			}).ConfigureAwait(continueOnCapturedContext: false);
			List<string> result;
			switch (connectionItem.DatabaseType)
			{
			case DatabaseType.MySQL:
			case DatabaseType.SqlServer:
				result = source.Select((dynamic o) => (string)o.COLUMN_NAME).ToList();
				break;
			case DatabaseType.Sqlite:
				result = source.Select((dynamic o) => (string)o.name).ToList();
				break;
			case DatabaseType.PostgreSql:
				result = source.Select((dynamic o) => (string)o.column_name).ToList();
				break;
			default:
				throw new Exception($"Database type: {connectionItem.DatabaseType} is illegal!");
			}
			return result;
		});
	}

	public Task<(List<string>?, List<dynamic>?)> PreviewAsync(string databaseTableName, long connectionItemId, int limited)
	{
		return ExecuteAsync(connectionItemId, async (QueryFactory db, ConnectionItem connectionItem) =>
		{
			Query query = db.Query(databaseTableName);
			string sql = db.Compiler.Compile(query).Sql;
			List<DbColumn> columns = await GetQuerySqlColumnsAsync(connectionItem, sql).ConfigureAwait(continueOnCapturedContext: false);
			List<object> list = (await (ConfiguredTaskAwaitable<IEnumerable<object>>)query.Limit(limited).GetAsync().ConfigureAwait(continueOnCapturedContext: false))?.ToList();
			FormatQueryResult(list, columns);
			return ((List<string>, List<dynamic> rows))(columns?.Select((DbColumn o) => o.ColumnName).ToList(), rows: list);
		});
	}

	public Task<(bool, string?, List<string>?, List<dynamic>?)> PreviewAsync(long connectionItemId, string querySql, int limited)
	{
		return ExecuteAsync(connectionItemId, async (QueryFactory db, ConnectionItem connectionItem) =>
		{
			(bool, string?) checkResult = await CheckQuerySqlAsync(db, querySql).ConfigureAwait(continueOnCapturedContext: false);
			if (!checkResult.Item1)
			{
				return ((bool, string, List<string>, List<dynamic>))(checkResult.Item1, checkResult.Item2, null, null);
			}
			List<DbColumn> columns = await GetQuerySqlColumnsAsync(connectionItem, querySql).ConfigureAwait(continueOnCapturedContext: false);
			IEnumerable<string> displayNames = columns.Select((DbColumn o) => o.ColumnName);
			if (displayNames.Count() != displayNames.Distinct(StringComparer.CurrentCultureIgnoreCase).Count())
			{
				return ((bool, string, List<string>, List<dynamic>))(false, "查询结果列名有重复(忽略大小写), 请使用别名区分", null, null);
			}
			querySql = WrapLimited(querySql, connectionItem.DatabaseType, limited);
			List<object> list = (await (ConfiguredTaskAwaitable<IEnumerable<object>>)db.SelectAsync(querySql).ConfigureAwait(continueOnCapturedContext: false))?.ToList();
			FormatQueryResult(list, columns);
			return ((bool, string, List<string>, List<dynamic>))(checkResult.Item1, null, displayNames.ToList(), list);
		});
	}

	public Task<(bool, string?)> CheckSqlAsync(long connectionItemId, string querySql)
	{
		if (string.IsNullOrWhiteSpace(querySql))
		{
			return Task.FromResult((false, "请填写查询sql语句"));
		}
		return ExecuteAsync(connectionItemId, async (QueryFactory db, ConnectionItem connectionItem) =>
		{
			(bool, string) result = await CheckQuerySqlAsync(db, querySql).ConfigureAwait(continueOnCapturedContext: false);
			if (!result.Item1)
			{
				return result;
			}
			IEnumerable<string> source = (await GetQuerySqlColumnsAsync(connectionItem, querySql).ConfigureAwait(continueOnCapturedContext: false)).Select((DbColumn o) => o.ColumnName);
			return (source.Count() != source.Distinct(StringComparer.CurrentCultureIgnoreCase).Count()) ? (false, "查询结果列名有重复(忽略大小写), 请使用别名区分") : (true, null);
		});
	}

	public Task<bool> AnyTableItemAsync(Expression<Func<TableItem, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
	{
		return _tableItemRepository.AnyAsync(predicate, cancellationToken);
	}

	public async Task<(bool, string?, TableItem?)> AddTableItemAsync(long connectionItemId, string name, string databaseTableName)
	{
		ConnectionItem connectionItem = await _connectionItemRepository.FindAsync(connectionItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (connectionItem == null)
		{
			throw new Exception($"互联项ID:{connectionItemId}不存在");
		}
		Compiler compiler = BuildComplier(connectionItem.DatabaseType);
		TableItem tableItem = new TableItem
		{
			Name = name,
			ConnectionItemId = connectionItemId,
			IsBasic = true,
			BasicDatabaseTableName = databaseTableName,
			QuerySql = "select * from " + compiler.WrapValue(databaseTableName),
			Status = StatusType.Active
		};
		(bool, string) tuple = await UpdateAndCheckTableItemAsync(tableItem).ConfigureAwait(continueOnCapturedContext: false);
		if (!tuple.Item1)
		{
			return (tuple.Item1, tuple.Item2, null);
		}
		await _tableItemRepository.AddAsync(tableItem).ConfigureAwait(continueOnCapturedContext: false);
		return (true, null, tableItem);
	}

	public async Task<(bool, string?, TableItem?)> AddTableItemAsync(string name, long connectionItemId, string querySql)
	{
		TableItem tableItem = new TableItem
		{
			Name = name,
			ConnectionItemId = connectionItemId,
			IsBasic = false,
			QuerySql = querySql,
			Status = StatusType.Active
		};
		(bool, string) tuple = await UpdateAndCheckTableItemAsync(tableItem).ConfigureAwait(continueOnCapturedContext: false);
		if (!tuple.Item1)
		{
			return (tuple.Item1, tuple.Item2, null);
		}
		await _tableItemRepository.AddAsync(tableItem).ConfigureAwait(continueOnCapturedContext: false);
		return (true, null, tableItem);
	}

	public Task<TableItem?> GetTableItemAsync(long tableItemId)
	{
		return _tableItemRepository.FindAsync(tableItemId);
	}

	public Task<List<TableItem>> GetTableItemsAsync(long[] connectionItemIds)
	{
		return _tableItemRepository.GetTableItemsByConnectionItemIdsAsync(connectionItemIds);
	}

	public async Task<(bool, string?, TableItem?)> SaveAndCheckTableItemAsync(long tableItemId)
	{
		TableItem tableItem = await _tableItemRepository.FindAsync(tableItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (tableItem == null)
		{
			return (false, $"数据表ID:{tableItemId}不存在, 请刷新页面重试", null);
		}
		(bool, string) tuple = await UpdateAndCheckTableItemAsync(tableItem).ConfigureAwait(continueOnCapturedContext: false);
		if (!tuple.Item1)
		{
			return (tuple.Item1, tuple.Item2, tableItem);
		}
		await _tableItemRepository.UpdateAsync(tableItem).ConfigureAwait(continueOnCapturedContext: false);
		return (true, null, tableItem);
	}

	public async Task<(bool, string?, TableItem?)> SetTableItemAsync(long tableItemId, TableItemDetail detail)
	{
		TableItem tableItem = await _tableItemRepository.FindAsync(tableItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (tableItem == null)
		{
			return (false, $"数据表ID:{tableItemId}不存在, 请刷新页面重试", null);
		}
		tableItem.Detail = detail;
		(bool, string) tuple = await UpdateAndCheckTableItemAsync(tableItem).ConfigureAwait(continueOnCapturedContext: false);
		if (!tuple.Item1)
		{
			return (tuple.Item1, tuple.Item2, null);
		}
		await _tableItemRepository.UpdateAsync(tableItem).ConfigureAwait(continueOnCapturedContext: false);
		return (true, null, tableItem);
	}

	public async Task SetTableItemTriggersAsync(long tableItemId, List<TableItemTrigger> triggers)
	{
		if (await _tableItemRepository.FindAsync(tableItemId).ConfigureAwait(continueOnCapturedContext: false) == null)
		{
			throw new Exception($"数据表ID:{tableItemId}不存在, 请刷新页面重试");
		}
		await _tableItemRepository.DeleteTableItemTriggersAsync(tableItemId).ConfigureAwait(continueOnCapturedContext: false);
		await _tableItemRepository.AddTableItemTriggersAsync(triggers).ConfigureAwait(continueOnCapturedContext: false);
	}

	public Task<List<TableItemTrigger>> GetTableItemTriggersAsync(long tableItemId)
	{
		return _tableItemRepository.GetTableItemTriggersAsync(tableItemId);
	}

	public Task<List<TableItemTrigger>> GetTableItemTriggersAsync(long[] tableItemIds)
	{
		return _tableItemRepository.GetTableItemTriggersAsync(tableItemIds);
	}

	public async Task RenameTableItemAsync(long tableItemId, string name)
	{
		TableItem tableItem = await _tableItemRepository.FindAsync(tableItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (tableItem == null)
		{
			throw new Exception($"数据表ID:{tableItemId}不存在, 请刷新页面重试");
		}
		tableItem.Name = name;
		await _tableItemRepository.UpdateAsync(tableItem).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<TableItem> CreateReplicasAsync(long tableItemId, string name)
	{
		TableItem tableItem = await _tableItemRepository.FindAsync(tableItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (tableItem == null)
		{
			throw new Exception($"数据表ID:{tableItemId}不存在, 请刷新页面重试");
		}
		List<TableItemTrigger> tableItemTriggers = await _tableItemRepository.GetTableItemTriggersAsync(tableItem.Id).ConfigureAwait(continueOnCapturedContext: false);
		TableItem newTableItem = new TableItem
		{
			ConnectionItemId = tableItem.ConnectionItemId,
			IsBasic = tableItem.IsBasic,
			Fields = tableItem.Fields,
			Detail = tableItem.Detail,
			Status = tableItem.Status,
			QuerySql = tableItem.QuerySql,
			Name = name,
			BasicDatabaseTableName = tableItem.BasicDatabaseTableName,
			Action = tableItem.Action
		};
		await _tableItemRepository.AddAsync(newTableItem).ConfigureAwait(continueOnCapturedContext: false);
		List<TableItemTrigger> triggers = tableItemTriggers.Select((TableItemTrigger o) => new TableItemTrigger
		{
			TableItemId = newTableItem.Id,
			Condition = o.Condition,
			ConditionDetail = o.ConditionDetail,
			EffectiveDateTime = o.EffectiveDateTime,
			AlarmPointIds = o.AlarmPointIds,
			FrequencyCheck = o.FrequencyCheck,
			FrequencyUnit = o.FrequencyUnit,
			FrequencyValue = o.FrequencyValue,
			MatchAll = o.MatchAll,
			TriggerType = o.TriggerType
		}).ToList();
		await _tableItemRepository.AddTableItemTriggersAsync(triggers).ConfigureAwait(continueOnCapturedContext: false);
		return newTableItem;
	}

	public async Task<List<TableItem>> ChangeStatusTableItemsAsync(bool isBackground, bool isTest, long[] tableItemIds, StatusType statusType, string? errorMsg = null, DateTime? errorDateTime = null, List<TableItem>? tableItems = null, bool updateUseNewScope = false)
	{
		if (_appEnvironment.RunMode == AppMode.Vision)
		{
			return new List<TableItem>();
		}
		if (tableItemIds == null || !tableItemIds.Any())
		{
			return new List<TableItem>();
		}
		if (tableItems == null)
		{
			tableItems = await _tableItemRepository.GetTableItemsAsync(tableItemIds).ConfigureAwait(continueOnCapturedContext: false);
			if (!tableItems.Any())
			{
				return new List<TableItem>();
			}
		}
		bool flag = false;
		foreach (TableItem tableItem in tableItems)
		{
			if (statusType == StatusType.Error)
			{
				tableItem.LastErrorMsg = errorMsg;
				tableItem.LastErrorDateTime = errorDateTime;
			}
			StatusType status = tableItem.Status;
			if (tableItem.Status != statusType && (isBackground || isTest || tableItem.Status != StatusType.Error || statusType != StatusType.Active))
			{
				if (!isBackground && !isTest && tableItem.Status == StatusType.Disabled && tableItem.PrevStatus == StatusType.Error)
				{
					tableItem.Status = StatusType.Error;
				}
				else
				{
					tableItem.Status = statusType;
				}
				tableItem.PrevStatus = status;
				if (!flag && status != tableItem.Status)
				{
					flag = true;
				}
			}
		}
		if (flag || statusType == StatusType.Error)
		{
			if (!updateUseNewScope)
			{
				await _tableItemRepository.UpdateRangeAsync(tableItems).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				using IServiceScope scope = _serviceScopeFactory.CreateScope();
				await scope.ServiceProvider.GetRequiredService<ITableItemRepository>().UpdateRangeAsync(tableItems).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (!string.IsNullOrWhiteSpace(ConnectionHub.ON_RECEIVE_STATUS_CHANGED))
			{
				await _connectionHubContext.Clients.All.SendAsync(ConnectionHub.ON_RECEIVE_STATUS_CHANGED, tableItems.Select((TableItem o) => new
				{
					Type = 2,
					Id = o.Id,
					Status = o.Status,
					LastErrorMsg = o.LastErrorMsg
				})).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		return tableItems;
	}

	public async Task DeleteTableItemAsync(long tableItemId)
	{
		TableItem tableItem = await _tableItemRepository.FindAsync(tableItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (tableItem == null)
		{
			throw new Exception($"数据表ID:{tableItemId}不存在, 请刷新页面重试");
		}
		await _tableItemRepository.DeleteTableItemTriggersAsync(tableItemId).ConfigureAwait(continueOnCapturedContext: false);
		await _tableItemRepository.DeleteAsync(tableItem).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task DeleteTableItemMappingsAsync(long tableItemId, string[] displayName)
	{
		TableItem tableItem = await _tableItemRepository.FindAsync(tableItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (tableItem == null)
		{
			throw new Exception($"数据表ID:{tableItemId}不存在, 请刷新页面重试");
		}
		if (tableItem.Detail?.Mapping != null)
		{
			List<TableItemDetailIOMapping> ioMappings = tableItem.Detail.Mapping.IoMappings?.Where((TableItemDetailIOMapping o) => !displayName.Contains(o.DisplayName, StringComparer.CurrentCultureIgnoreCase)).ToList();
			List<TableItemDetailInnerMapping> innerMappings = tableItem.Detail.Mapping.InnerMappings?.Where((TableItemDetailInnerMapping o) => !displayName.Contains(o.DisplayName, StringComparer.CurrentCultureIgnoreCase)).ToList();
			List<TableItemDetailSystemMapping> systemMappings = tableItem.Detail.Mapping.SystemMappings?.Where((TableItemDetailSystemMapping o) => !displayName.Contains(o.DisplayName, StringComparer.CurrentCultureIgnoreCase)).ToList();
			tableItem.Detail.Mapping = new TableItemDetailMapping
			{
				IoMappings = ioMappings,
				InnerMappings = innerMappings,
				SystemMappings = systemMappings
			};
			await _tableItemRepository.UpdateAsync(tableItem).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public async Task<(long, List<string>?, List<dynamic>?, TableItem)> TableItemPreviewAsync(long tableItemId, int limited)
	{
		TableItem tableItem = await _tableItemRepository.FindAsync(tableItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (tableItem == null)
		{
			throw new Exception($"数据表ID:{tableItemId}不存在, 请刷新页面重试");
		}
		if (string.IsNullOrWhiteSpace(tableItem.QuerySql))
		{
			throw new Exception("SQL查询语句为空");
		}
		string sql = tableItem.QuerySql;
		string countSql = TransformToCountSql(tableItem.QuerySql);
		if (tableItem.Action != null)
		{
			List<string> list = null;
			if (tableItem.Action.FilterSqlParams != null && tableItem.Action.FilterSqlParams.Any())
			{
				list = new List<string>();
				foreach (KeyValuePair<string, bool> filterSqlParam in tableItem.Action.FilterSqlParams)
				{
					_variableDataCache.Raws.TryGetValue(filterSqlParam.Key, out IVariableValue value);
					if (filterSqlParam.Value)
					{
						list.Add($"{value?.Value ?? NULL}");
						continue;
					}
					list.Add((value == null) ? NULL : $"'{value.Value}'");
				}
			}
			string text;
			if (!string.IsNullOrWhiteSpace(tableItem.Action.FilterSql))
			{
				if (list == null)
				{
					text = tableItem.Action.FilterSql;
				}
				else
				{
					string? filterSql = tableItem.Action.FilterSql;
					object[] args = list.ToArray();
					text = string.Format(filterSql, args);
				}
			}
			else
			{
				text = string.Empty;
			}
			string filterSql2 = text;
			string mainSql = JoinWhereSql(tableItem.QuerySql, filterSql2);
			countSql = TransformToCountSql(mainSql);
			sql = JoinOrderBySql(mainSql, tableItem.Action.SortSql);
		}
		return await (ConfiguredTaskAwaitable<(long, List<string>, List<object>, TableItem)>)ExecuteAsync(tableItem.ConnectionItemId, async (QueryFactory db, ConnectionItem connectionItem) =>
		{
			List<DbColumn> columns = await GetQuerySqlColumnsAsync(connectionItem, sql).ConfigureAwait(continueOnCapturedContext: false);
			sql = WrapLimited(sql, connectionItem.DatabaseType, limited);
			long count = Convert.ToInt64(((IDictionary<string, object>)(dynamic)(await (ConfiguredTaskAwaitable<IEnumerable<object>>)db.SelectAsync(countSql).ConfigureAwait(continueOnCapturedContext: false)).First()).FirstOrDefault().Value);
			List<object> list2 = (await (ConfiguredTaskAwaitable<IEnumerable<object>>)db.SelectAsync(sql).ConfigureAwait(continueOnCapturedContext: false)).ToList();
			FormatQueryResult(list2, columns);
			return ((long count, List<string>, List<dynamic> rows, TableItem tableItem))(count: count, columns?.Select((DbColumn o) => o.ColumnName).ToList(), rows: list2, tableItem: tableItem);
		}).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<(bool, string?)> ActionAsync(long tableItemId, bool isBackground, bool isTest)
	{
		TableItem tableItem = await _tableItemRepository.FindAsync(tableItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (tableItem == null)
		{
			return (false, $"数据表ID:{tableItemId}不存在");
		}
		if (tableItem.Status == StatusType.Disabled)
		{
			return (false, $"数据表ID:{tableItemId}禁用状态不允许执行操作");
		}
		if (tableItem.Action == null)
		{
			return (false, $"数据表ID:{tableItemId}触发动作未配置完整或解析失败");
		}
		return await ActionAsync(tableItem.ConnectionItemId, tableItem.Id, tableItem.Action, isBackground, isTest).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<(bool, string?)> ActionAsync(long connectionItemId, long tableItemId, TableItemAction tableItemAction, bool isBackground, bool isTest)
	{
		(bool, string?, string?) result = default;
		try
		{
			result = await ExecuteRawAsync(connectionItemId, (ConnectionItem db, ConnectionItem connectionItem) => tableItemAction.ActionType switch
			{
				ActionType.Query => QueryActionAsync(db, tableItemAction), 
				ActionType.Modify => ModifyActionAsync(tableItemId, db, tableItemAction, isBackground), 
				ActionType.Insert => InsertActionAsync(tableItemId, db, tableItemAction, isBackground), 
				ActionType.Delete => DeleteActionAsync(tableItemId, db, tableItemAction, isBackground), 
				_ => throw new Exception($"数据表ID:{tableItemId},触发动作未支持"), 
			}).ConfigureAwait(continueOnCapturedContext: false);
			if (!result.Item1)
			{
				throw new Exception(result.Item2);
			}
			if (!isBackground)
			{
				await ChangeStatusTableItemsAsync(isBackground, isTest, new long[1] { tableItemId }, StatusType.Active).ConfigureAwait(continueOnCapturedContext: false);
			}
			return (true, result.Item3);
		}
		catch (Exception ex)
		{
			if (isBackground)
			{
				_logger.LogError($"互联模块数据表ID:{tableItemId}执行失败,{ex.Message}");
				await ChangeStatusTableItemsAsync(isBackground, isTest, new long[1] { tableItemId }, StatusType.Error, ex.Message, DateTime.Now).ConfigureAwait(continueOnCapturedContext: false);
			}
			return (false, result.Item3 ?? ex.Message);
		}
	}

	public async Task<ConnectionItem> GetSlmConnectionItem()
	{
		return (await _connectionItemRepository.GetAllAsync().ConfigureAwait(continueOnCapturedContext: false)).FirstOrDefault((ConnectionItem p) => p.ConnectionType == ConnectionType.Mqtt && JObject.Parse(p.ConfigParams ?? "")["MqttType"]?.ToString() == 1.ToString());
	}

	public async Task<OpcUaNodeTree> GetOpcUaNodeTreeAsync(long connectionItemId)
	{
		ConnectionItem connectionItem = await _connectionItemRepository.FindAsync(connectionItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (connectionItem == null)
		{
			throw new Exception($"互联项ID:{connectionItemId}不存在, 请刷新重试");
		}
		if (connectionItem.ConnectionType != ConnectionType.OpcUa)
		{
			throw new Exception($"互联项:{connectionItemId}不是OPCUA");
		}
		OpcUaNodeTree result = new OpcUaNodeTree();
		ConvertToOpcUaTree((await _queryVariableService.GetTunnelTreeAsync(new VarFilterTreeQuery
		{
			TreeMode = VarFilterTreeMode.OnlyIO
		}).ConfigureAwait(continueOnCapturedContext: false)).Concat(await _queryVariableService.GetTunnelTreeAsync(new VarFilterTreeQuery
		{
			TreeMode = VarFilterTreeMode.OnlyInner
		}).ConfigureAwait(continueOnCapturedContext: false)).ToArray(), result.Items);
		if (string.IsNullOrEmpty(connectionItem.ExtendParams))
		{
			AddAllOpcUaNodeToCheckedIds(result.CheckedIds, result.Items);
		}
		else
		{
			result.CheckedIds = JsonConvert.DeserializeObject<List<string>>(connectionItem.ExtendParams);
		}
		return result;
	}

	public async Task UpdateOpcUaNodeTreeAsync(long connectionItemId, IEnumerable<string> checkedIds)
	{
		ConnectionItem connectionItem = await _connectionItemRepository.FindAsync(connectionItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (connectionItem == null)
		{
			throw new Exception($"互联项ID:{connectionItemId}不存在, 请刷新重试");
		}
		if (connectionItem.ConnectionType != ConnectionType.OpcUa)
		{
			throw new Exception($"互联项:{connectionItemId}不是OPCUA");
		}
		connectionItem.ExtendParams = JsonConvert.SerializeObject(checkedIds);
		await _connectionItemRepository.UpdateAsync(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
	}

	private void ConvertToOpcUaTree(object[] varNodes, List<OpcUaTreeItem> opcuaItems, VariableType? parentType = null)
	{
		foreach (object obj in varNodes)
		{
			if (obj is VarTunnelRootTreeItem varTunnelRootTreeItem)
			{
				OpcUaTreeItem opcUaTreeItem = new OpcUaTreeItem
				{
					Id = $"{OpcUaNodeType.Tunnel.ToString()}-{varTunnelRootTreeItem.TunnelId}",
					Name = varTunnelRootTreeItem.Name,
					Type = varTunnelRootTreeItem.Type
				};
				opcuaItems.Add(opcUaTreeItem);
				object[] childs = varTunnelRootTreeItem.Childs;
				ConvertToOpcUaTree(childs, opcUaTreeItem.Children, varTunnelRootTreeItem.Type);
			}
			else if (obj is VarTunnelTreeItem varTunnelTreeItem)
			{
				OpcUaTreeItem opcUaTreeItem2 = new OpcUaTreeItem
				{
					Id = $"{OpcUaNodeType.Tunnel.ToString()}-{varTunnelTreeItem.TunnelId}",
					Name = varTunnelTreeItem.Name,
					Type = varTunnelTreeItem.Type
				};
				opcuaItems.Add(opcUaTreeItem2);
				object[] childs = varTunnelTreeItem.Childs;
				ConvertToOpcUaTree(childs, opcUaTreeItem2.Children, varTunnelTreeItem.Type);
			}
			else if (obj is VarGroupTreeItem varGroupTreeItem)
			{
				OpcUaTreeItem item = new OpcUaTreeItem
				{
					Id = $"{OpcUaNodeType.Group.ToString()}-{varGroupTreeItem.GroupId}",
					Name = varGroupTreeItem.Name,
					Type = parentType.Value
				};
				opcuaItems.Add(item);
			}
		}
	}

	private void AddAllOpcUaNodeToCheckedIds(List<string> checkedIds, List<OpcUaTreeItem> opcuaItems)
	{
		foreach (OpcUaTreeItem opcuaItem in opcuaItems)
		{
			checkedIds.Add(opcuaItem.Id);
			AddAllOpcUaNodeToCheckedIds(checkedIds, opcuaItem.Children);
		}
	}

	private async Task<(bool, string?)> UpdateAndCheckTableItemAsync(TableItem? tableItem)
	{
		string subject = ((tableItem == null || tableItem.Id == 0L) ? "数据表" : $"数据表ID:{tableItem.Id}, ");
		if (tableItem == null)
		{
			throw new Exception(subject + "不存在, 请刷新页面重试");
		}
		ConnectionItem connectionItem = await _connectionItemRepository.FindAsync(tableItem.ConnectionItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (connectionItem == null)
		{
			return (false, $"互联项ID:{tableItem.ConnectionItemId}不存在,请刷新重试");
		}
		(bool, string) tuple = await ConnectionTestAsync(connectionItem.DatabaseType, connectionItem.AuthenticationType, connectionItem.Server, connectionItem.Port, connectionItem.Database, connectionItem.DatabasePath, connectionItem.UserName, connectionItem.Password).ConfigureAwait(continueOnCapturedContext: false);
		if (!tuple.Item1)
		{
			return (tuple.Item1, subject + "连接出错," + tuple.Item2);
		}
		if (string.IsNullOrWhiteSpace(tableItem.QuerySql))
		{
			return (false, subject + "未配置原始表关联关系");
		}
		(bool, string) tuple2 = await ExecuteAsync(connectionItem.Id, async (QueryFactory db, ConnectionItem connectionItem2) =>
		{
			(bool, string) tuple3 = await CheckQuerySqlAsync(db, tableItem.QuerySql).ConfigureAwait(continueOnCapturedContext: false);
			return (!tuple3.Item1) ? (tuple3.Item1, tuple3.Item2) : (true, null);
		}).ConfigureAwait(continueOnCapturedContext: false);
		if (!tuple2.Item1)
		{
			return (tuple2.Item1, subject + tuple2.Item2);
		}
		List<DbColumn> list = await GetQuerySqlColumnsAsync(connectionItem, tableItem.QuerySql).ConfigureAwait(continueOnCapturedContext: false);
		IEnumerable<string> source = list.Select((DbColumn o) => o.ColumnName);
		if (source.Count() != source.Distinct(StringComparer.CurrentCultureIgnoreCase).Count())
		{
			return (false, subject + "查询结果列名有重复(忽略大小写),请使用别名区分");
		}
		List<TableItemField> list2 = GeneTableItemFields(tableItem.QuerySql, list);
		tableItem.Fields = list2;
		IEnumerable<string> displayNames = list2.Select((TableItemField o) => o.DisplayName);
		if (tableItem.Detail != null)
		{
			if (!tableItem.IsBasic && tableItem.Detail.ActionType != ActionType.Query)
			{
				return (false, subject + "高级模式下只允许查询动作");
			}
			if (tableItem.Detail.Filters != null)
			{
				foreach (ICollection<TableItemDetailFilter> filter in tableItem.Detail.Filters)
				{
					foreach (TableItemDetailFilter item in filter)
					{
						if (string.IsNullOrWhiteSpace(item.DisplayName))
						{
							return (false, subject + "筛选字段名不能为空");
						}
						if (!displayNames.Contains(item.DisplayName))
						{
							return (false, subject + "筛选字段【" + item.DisplayName + "】不存在");
						}
						if (item.LogicalOperatorType == LogicalOperatorType.None)
						{
							return (false, subject + "筛选配置操作不合法");
						}
					}
				}
			}
			if (tableItem.Detail.Sorts != null)
			{
				foreach (TableItemDetailSort sort in tableItem.Detail.Sorts)
				{
					if (string.IsNullOrWhiteSpace(sort.DisplayName))
					{
						return (false, subject + "排序关键列名不能为空");
					}
					if (!displayNames.Contains(sort.DisplayName))
					{
						return (false, subject + "排序关键列【" + sort.DisplayName + "】不存在");
					}
					if (sort.SortType == SortType.None)
					{
						return (false, subject + "排序方式不合法");
					}
				}
			}
			if (tableItem.Detail.Mapping != null)
			{
				VarTag[] source2 = await _queryVariableService.FindTagListAsync().ConfigureAwait(continueOnCapturedContext: false);
				IEnumerable<VarTag> enumerable = source2.Where((VarTag x) => x.Type == VariableType.IO);
				IEnumerable<VarTag> enumerable2 = source2.Where((VarTag x) => x.Type == VariableType.Inner || x.Type == VariableType.Expression || x.Type == VariableType.Mapping);
				IEnumerable<VarTag> enumerable3 = source2.Where((VarTag x) => x.Type == VariableType.System);
				Dictionary<string, (VariableInfo, VariableDataType)> dictionary = new Dictionary<string, (VariableInfo, VariableDataType)>();
				foreach (VarTag item2 in enumerable)
				{
					dictionary[item2.Name] = (item2.ToInfo(), item2.DataType);
				}
				foreach (VarTag item3 in enumerable2)
				{
					dictionary[item3.Name] = (item3.ToInfo(), item3.DataType);
				}
				foreach (VarTag item4 in enumerable3)
				{
					dictionary[item4.Name] = (item4.ToInfo(), item4.DataType);
				}
				if (tableItem.Detail.Mapping.PendingDisplayNameRelativeVariable != null && tableItem.Detail.Mapping.PendingDisplayNameRelativeVariable.Any())
				{
					List<TableItemDetailIOMapping> list3 = new List<TableItemDetailIOMapping>();
					List<TableItemDetailInnerMapping> list4 = new List<TableItemDetailInnerMapping>();
					List<TableItemDetailSystemMapping> list5 = new List<TableItemDetailSystemMapping>();
					int num = 1;
					foreach (var item5 in tableItem.Detail.Mapping.PendingDisplayNameRelativeVariable)
					{
						if (string.IsNullOrWhiteSpace(item5.Item1))
						{
							return (false, subject + "数据库字段不能为空");
						}
						if (!dictionary.ContainsKey(item5.Item2))
						{
							return (false, subject + "关联变量【" + item5.Item2 + "】不存在");
						}
						switch (dictionary[item5.Item2].Item1.Type)
						{
						case VariableType.IO:
							list3.Add(new TableItemDetailIOMapping
							{
								DisplayName = item5.Item1,
								RelativeVariable = item5.Item2,
								DataType = dictionary[item5.Item2].Item2,
								Order = num++
							});
							break;
						case VariableType.Inner:
						case VariableType.Expression:
						case VariableType.Mapping:
							list4.Add(new TableItemDetailInnerMapping
							{
								DisplayName = item5.Item1,
								RelativeVariable = item5.Item2,
								DataType = dictionary[item5.Item2].Item2,
								Order = num++
							});
							break;
						case VariableType.System:
							list5.Add(new TableItemDetailSystemMapping
							{
								DisplayName = item5.Item1,
								RelativeVariable = item5.Item2,
								DataType = dictionary[item5.Item2].Item2,
								Order = num++
							});
							break;
						default:
							return (false, subject + "关联变量【" + item5.Item2 + "】数据类型不支持");
						}
					}
					tableItem.Detail.Mapping.IoMappings = list3;
					tableItem.Detail.Mapping.InnerMappings = list4;
					tableItem.Detail.Mapping.SystemMappings = list5;
					tableItem.Detail.Mapping.PendingDisplayNameRelativeVariable = null;
				}
				else
				{
					if (tableItem.Detail.Mapping.IoMappings != null)
					{
						foreach (TableItemDetailIOMapping ioMapping in tableItem.Detail.Mapping.IoMappings)
						{
							if (string.IsNullOrWhiteSpace(ioMapping.DisplayName))
							{
								return (false, subject + "数据库字段不能为空");
							}
							if (!displayNames.Contains(ioMapping.DisplayName))
							{
								return (false, subject + "数据库字段【" + ioMapping.DisplayName + "】不存在");
							}
							if (string.IsNullOrWhiteSpace(ioMapping.RelativeVariable))
							{
								return (false, subject + "请选择关联变量");
							}
							if (!dictionary.ContainsKey(ioMapping.RelativeVariable))
							{
								return (false, subject + "关联变量【" + ioMapping.RelativeVariable + "】不存在");
							}
						}
					}
					if (tableItem.Detail.Mapping.InnerMappings != null)
					{
						foreach (TableItemDetailInnerMapping innerMapping in tableItem.Detail.Mapping.InnerMappings)
						{
							if (string.IsNullOrWhiteSpace(innerMapping.DisplayName))
							{
								return (false, subject + "数据库字段不能为空");
							}
							if (!displayNames.Contains(innerMapping.DisplayName))
							{
								return (false, subject + "数据库字段【" + innerMapping.DisplayName + "】不存在");
							}
							if (string.IsNullOrWhiteSpace(innerMapping.RelativeVariable))
							{
								return (false, subject + "请选择关联变量");
							}
							if (!dictionary.ContainsKey(innerMapping.RelativeVariable))
							{
								return (false, subject + "关联变量【" + innerMapping.RelativeVariable + "】不存在");
							}
						}
					}
					if (tableItem.Detail.Mapping.SystemMappings != null)
					{
						foreach (TableItemDetailSystemMapping systemMapping in tableItem.Detail.Mapping.SystemMappings)
						{
							if (string.IsNullOrWhiteSpace(systemMapping.DisplayName))
							{
								return (false, subject + "数据库字段不能为空");
							}
							if (!displayNames.Contains(systemMapping.DisplayName))
							{
								return (false, subject + "数据库字段【" + systemMapping.DisplayName + "】不存在");
							}
							if (string.IsNullOrWhiteSpace(systemMapping.RelativeVariable))
							{
								return (false, subject + "请选择关联变量");
							}
							if (!dictionary.ContainsKey(systemMapping.RelativeVariable))
							{
								return (false, subject + "关联变量【" + systemMapping.RelativeVariable + "】不存在");
							}
						}
					}
				}
			}
		}
		TableItemAction action = GeneTableItemAction(tableItem, connectionItem.DatabaseType);
		tableItem.Action = action;
		return (true, null);
	}

	private async Task<T> ExecuteRawAsync<T>(long connectionItemId, Func<ConnectionItem, ConnectionItem, Task<T>> execution)
	{
		ConnectionItem connectionItem = await _connectionItemRepository.FindAsync(connectionItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (connectionItem == null)
		{
			throw new Exception($"互联项ID:{connectionItemId}不存在");
		}
		return await execution(connectionItem, connectionItem).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<T> ExecuteAsync<T>(long connectionItemId, Func<QueryFactory, ConnectionItem, Task<T>> execution)
	{
		ConnectionItem connectionItem = await _connectionItemRepository.FindAsync(connectionItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (connectionItem == null)
		{
			throw new Exception($"互联项ID:{connectionItemId}不存在");
		}
		Compiler compiler = BuildComplier(connectionItem.DatabaseType);
		using DbConnection dbConnection = BuildDbConnection(connectionItem.DatabaseType, connectionItem.AuthenticationType, connectionItem.Server, connectionItem.Port, connectionItem.Database, connectionItem.DatabasePath, connectionItem.UserName, connectionItem.Password);
		await dbConnection.OpenAsync().ConfigureAwait(continueOnCapturedContext: false);
		using QueryFactory db = new QueryFactory(dbConnection, compiler);
		return await execution(db, connectionItem).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task ExecuteAsync(long connectionItemId, Func<QueryFactory, ConnectionItem, Task> execution)
	{
		ConnectionItem connectionItem = await _connectionItemRepository.FindAsync(connectionItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (connectionItem == null)
		{
			throw new Exception($"互联项ID:{connectionItemId}不存在");
		}
		Compiler compiler = BuildComplier(connectionItem.DatabaseType);
		using DbConnection dbConnection = BuildDbConnection(connectionItem.DatabaseType, connectionItem.AuthenticationType, connectionItem.Server, connectionItem.Port, connectionItem.Database, connectionItem.DatabasePath, connectionItem.UserName, connectionItem.Password);
		await dbConnection.OpenAsync().ConfigureAwait(continueOnCapturedContext: false);
		using QueryFactory db = new QueryFactory(dbConnection, compiler);
		await execution(db, connectionItem).ConfigureAwait(continueOnCapturedContext: false);
	}

	private T Execute<T>(long connectionItemId, Func<QueryFactory, ConnectionItem, T> execution)
	{
		ConnectionItem connectionItem = _connectionItemRepository.Find(connectionItemId);
		if (connectionItem == null)
		{
			throw new Exception($"互联项ID:{connectionItemId}不存在");
		}
		Compiler compiler = BuildComplier(connectionItem.DatabaseType);
		using DbConnection dbConnection = BuildDbConnection(connectionItem.DatabaseType, connectionItem.AuthenticationType, connectionItem.Server, connectionItem.Port, connectionItem.Database, connectionItem.DatabasePath, connectionItem.UserName, connectionItem.Password);
		dbConnection.Open();
		using QueryFactory arg = new QueryFactory(dbConnection, compiler);
		return execution(arg, connectionItem);
	}

	private void Execute(long connectionItemId, Action<QueryFactory, ConnectionItem> execution)
	{
		ConnectionItem connectionItem = _connectionItemRepository.Find(connectionItemId);
		if (connectionItem == null)
		{
			throw new Exception($"互联项ID:{connectionItemId}不存在");
		}
		Compiler compiler = BuildComplier(connectionItem.DatabaseType);
		using DbConnection dbConnection = BuildDbConnection(connectionItem.DatabaseType, connectionItem.AuthenticationType, connectionItem.Server, connectionItem.Port, connectionItem.Database, connectionItem.DatabasePath, connectionItem.UserName, connectionItem.Password);
		dbConnection.Open();
		using QueryFactory arg = new QueryFactory(dbConnection, compiler);
		execution(arg, connectionItem);
	}

	private async Task<(bool, string?)> CheckQuerySqlAsync(QueryFactory db, string querySql)
	{
		_ = 5;
		try
		{
			if (string.IsNullOrWhiteSpace(querySql))
			{
				throw new Exception("请输入SQL查询语句");
			}
			string sql = "explain " + querySql;
			string sql2 = "set showplan_all on";
			string showPlanOff = "set showplan_all off";
			switch (db.Compiler.EngineCode)
			{
			case "mysql":
				if ((await (ConfiguredTaskAwaitable<IEnumerable<object>>)db.SelectAsync(sql).ConfigureAwait(continueOnCapturedContext: false)).Select((dynamic o) => (string)o.select_type).ToList().Any((string o) => !"SIMPLE".Equals(o, StringComparison.CurrentCultureIgnoreCase)))
				{
					throw new Exception("仅支持查询语句");
				}
				break;
			case "sqlite":
				if ((await (ConfiguredTaskAwaitable<IEnumerable<object>>)db.SelectAsync(sql).ConfigureAwait(continueOnCapturedContext: false)).Select((dynamic o) => (string)o.opcode).ToList().Any((string o) => new string[4] { "OpenWrite", "Delete", "Insert", "DropTable" }.Contains(o, StringComparer.CurrentCultureIgnoreCase)))
				{
					throw new Exception("仅支持查询语句");
				}
				break;
			case "sqlsrv":
			{
				await (ConfiguredTaskAwaitable<IEnumerable<object>>)db.SelectAsync(sql2).ConfigureAwait(continueOnCapturedContext: false);
				List<string> types = (await (ConfiguredTaskAwaitable<IEnumerable<object>>)db.SelectAsync(querySql).ConfigureAwait(continueOnCapturedContext: false)).Select((dynamic o) => (string)o.Type).ToList();
				await (ConfiguredTaskAwaitable<IEnumerable<object>>)db.SelectAsync(showPlanOff).ConfigureAwait(continueOnCapturedContext: false);
				if (types.Any((string o) => !new string[2] { "SELECT", "PLAN_ROW" }.Contains(o, StringComparer.CurrentCultureIgnoreCase)))
				{
					throw new Exception("仅支持查询语句");
				}
				break;
			}
			case "postgres":
			{
				((IDictionary<string, object>)(dynamic)(await (ConfiguredTaskAwaitable<IEnumerable<object>>)db.SelectAsync(sql).ConfigureAwait(continueOnCapturedContext: false)).First()).TryGetValue("QUERY PLAN", out var value);
				string text = value?.ToString() ?? string.Empty;
				if (text.Contains("insert", StringComparison.CurrentCultureIgnoreCase) || text.Contains("update", StringComparison.CurrentCultureIgnoreCase) || text.Contains("delete", StringComparison.CurrentCultureIgnoreCase))
				{
					throw new Exception("仅支持查询语句");
				}
				break;
			}
			default:
				throw new Exception("Engine code: " + db.Compiler.EngineCode + " is illegal!");
			}
			return (true, null);
		}
		catch (Exception ex)
		{
			return (false, ex.Message);
		}
	}

	private async Task<List<DbColumn>> GetQuerySqlColumnsAsync(ConnectionItem connectionItem, string querySql)
	{
		querySql = WrapLimited(querySql, connectionItem.DatabaseType, 1);
		switch (connectionItem.DatabaseType)
		{
		case DatabaseType.MySQL:
		{
			using MySqlConnection mysqlConnection = BuildMySqlConnection(connectionItem.Server, connectionItem.Port, connectionItem.Database, connectionItem.UserName, connectionItem.Password);
			await mysqlConnection.OpenAsync().ConfigureAwait(continueOnCapturedContext: false);
			using MySqlCommand mysqlCommand = new MySqlCommand(querySql, mysqlConnection);
			using DbDataReader dr4 = await mysqlCommand.ExecuteReaderAsync().ConfigureAwait(continueOnCapturedContext: false);
			DataTable dataTable = await dr4.GetSchemaTableAsync().ConfigureAwait(continueOnCapturedContext: false);
			Dictionary<string, MySqlDbType> dicMySqlDbType = new Dictionary<string, MySqlDbType>();
			if (dataTable != null)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					if (Enum.TryParse<MySqlDbType>(row["ProviderType"].ToString(), out var result))
					{
						dicMySqlDbType[row["ColumnName"]?.ToString() ?? string.Empty] = result;
					}
				}
			}
			List<DbColumn> list = (await dr4.GetColumnSchemaAsync().ConfigureAwait(continueOnCapturedContext: false)).ToList();
			foreach (DbColumn item in list)
			{
				if (!string.IsNullOrWhiteSpace(item.BaseColumnName) && dicMySqlDbType.ContainsKey(item.BaseColumnName))
				{
					typeof(DbColumn).GetProperty("DataTypeName")?.SetValue(item, dicMySqlDbType[item.BaseColumnName].ToString());
				}
			}
			return list;
		}
		case DatabaseType.Sqlite:
		{
			using SqliteConnection sqliteConnection = BuildSqliteConnection(connectionItem.DatabasePath, connectionItem.Password);
			await sqliteConnection.OpenAsync().ConfigureAwait(continueOnCapturedContext: false);
			using SqliteCommand sqliteCommand = new SqliteCommand(querySql, sqliteConnection);
			using SqliteDataReader dr3 = await sqliteCommand.ExecuteReaderAsync().ConfigureAwait(continueOnCapturedContext: false);
			return (await dr3.GetColumnSchemaAsync().ConfigureAwait(continueOnCapturedContext: false)).ToList();
		}
		case DatabaseType.SqlServer:
		{
			using SqlConnection sqlserverConnection = BuildMsSqlConnection(connectionItem.AuthenticationType, connectionItem.Server, connectionItem.Port, connectionItem.Database, connectionItem.UserName, connectionItem.Password);
			await sqlserverConnection.OpenAsync().ConfigureAwait(continueOnCapturedContext: false);
			using SqlCommand sqlserverCommand = new SqlCommand(querySql, sqlserverConnection);
			using SqlDataReader dr2 = await sqlserverCommand.ExecuteReaderAsync().ConfigureAwait(continueOnCapturedContext: false);
			return (await dr2.GetColumnSchemaAsync().ConfigureAwait(continueOnCapturedContext: false)).ToList();
		}
		case DatabaseType.PostgreSql:
		{
			using NpgsqlConnection postgresqlConnection = BuildPostgreSqlConnection(connectionItem.Server, connectionItem.Port, connectionItem.Database, connectionItem.UserName, connectionItem.Password);
			await postgresqlConnection.OpenAsync().ConfigureAwait(continueOnCapturedContext: false);
			using NpgsqlCommand postgresqlCommand = new NpgsqlCommand(querySql, postgresqlConnection);
			using NpgsqlDataReader dr = await postgresqlCommand.ExecuteReaderAsync(CommandBehavior.KeyInfo).ConfigureAwait(continueOnCapturedContext: false);
			return (await dr.GetColumnSchemaAsync().ConfigureAwait(continueOnCapturedContext: false)).Cast<DbColumn>().ToList();
		}
		default:
			throw new Exception($"Database type: {connectionItem.DatabaseType} is illegal!");
		}
	}

	private void FormatQueryResult(List<dynamic>? queryResult, List<DbColumn>? columns)
	{
		if (queryResult == null || !queryResult.Any() || columns == null || !columns.Any())
		{
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (DbColumn column in columns)
		{
			dictionary[column.ColumnName] = column.DataTypeName ?? string.Empty;
		}
		foreach (dynamic item in queryResult)
		{
			IDictionary<string, object> dictionary2 = (IDictionary<string, object>)item;
			foreach (string key in dictionary2.Keys)
			{
				if (dictionary.ContainsKey(key))
				{
					string value = dictionary[key];
					object obj = dictionary2[key];
					if ("date".Equals(value, StringComparison.CurrentCultureIgnoreCase) && DateTime.TryParse(obj?.ToString(), out var result))
					{
						dictionary2[key] = result.Date.ToString("yyyy-MM-dd");
					}
				}
			}
		}
	}

	private List<TableItemField> GeneTableItemFields(string querySql, List<DbColumn> columns)
	{
		List<TableItemField> list = new List<TableItemField>();
		if (string.IsNullOrWhiteSpace(querySql))
		{
			return list;
		}
		int num = querySql.IndexOfKeyWord(SELECT, StringComparison.CurrentCultureIgnoreCase);
		int num2 = querySql.IndexOfKeyWord(FROM, StringComparison.CurrentCultureIgnoreCase);
		string[] array = querySql.Substring(num + SELECT.Length, num2 - (num + SELECT.Length)).Trim().Split(',', StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(AS, StringSplitOptions.RemoveEmptyEntries);
			if (array2.Any())
			{
				string[] array3 = array2[0].Split('.', StringSplitOptions.RemoveEmptyEntries);
				if (array3.Any())
				{
					string tableAlias = ((array3.Length > 1) ? array3[0].Trim().Trim(SqlHelper.QUOTE.ToArray()) : string.Empty);
					string text = ((array3.Length > 1) ? array3[1].Trim().Trim(SqlHelper.QUOTE.ToArray()) : array3[0].Trim().Trim(SqlHelper.QUOTE.ToArray()));
					string displayName = ((array2.Length > 1) ? array2[1].Trim().Trim(SqlHelper.QUOTE.ToArray()) : text);
					list.Add(new TableItemField(string.Empty, tableAlias, text, displayName, string.Empty, string.Empty, isValueType: false, ASTERISK.Equals(text)));
				}
			}
		}
		List<TableItemField> list2 = new List<TableItemField>();
		int num3 = 0;
		int j = 0;
		while (num3 < list.Count)
		{
			if (list[num3].IsAsterisk)
			{
				string text2 = string.Empty;
				int num4 = num3;
				while (++num4 < list.Count)
				{
					if (!list[num4].IsAsterisk)
					{
						text2 = list[num4].DisplayName;
						break;
					}
				}
				for (; j < columns.Count && !text2.Equals(columns[j].ColumnName); j++)
				{
					string? tableName = columns[j].BaseTableName ?? string.Empty;
					string tableAlias2 = list[num3].TableAlias;
					string? columnName = columns[j].BaseColumnName ?? columns[j].ColumnName ?? string.Empty;
					string displayName2 = columns[j].ColumnName ?? string.Empty;
					string dataTypeName = columns[j].DataType?.Name ?? string.Empty;
					string? databaseTypeName = columns[j].DataTypeName ?? string.Empty;
					int isValueType;
					if (!CHAR.Equals(columns[j].DataType?.Name, StringComparison.CurrentCultureIgnoreCase))
					{
						Type? dataType = columns[j].DataType;
						isValueType = (((object)dataType != null && dataType.IsValueType && (columns[j].DataType?.IsPrimitive ?? false)) ? 1 : 0);
					}
					else
					{
						isValueType = 0;
					}
					list2.Add(new TableItemField(tableName, tableAlias2, columnName, displayName2, dataTypeName, databaseTypeName, (byte)isValueType != 0, list[num3].IsAsterisk));
				}
				j--;
			}
			else
			{
				string? tableName2 = columns[j].BaseTableName ?? string.Empty;
				string tableAlias3 = list[num3].TableAlias;
				string columnName2 = list[num3].ColumnName ?? columns[j].BaseColumnName ?? columns[j].ColumnName ?? string.Empty;
				string displayName3 = columns[j].ColumnName ?? string.Empty;
				string dataTypeName2 = columns[j].DataType?.Name ?? string.Empty;
				string? databaseTypeName2 = columns[j].DataTypeName ?? string.Empty;
				int isValueType2;
				if (!CHAR.Equals(columns[j].DataType?.Name, StringComparison.CurrentCultureIgnoreCase))
				{
					Type? dataType2 = columns[j].DataType;
					isValueType2 = (((object)dataType2 != null && dataType2.IsValueType && (columns[j].DataType?.IsPrimitive ?? false)) ? 1 : 0);
				}
				else
				{
					isValueType2 = 0;
				}
				list2.Add(new TableItemField(tableName2, tableAlias3, columnName2, displayName3, dataTypeName2, databaseTypeName2, (byte)isValueType2 != 0, list[num3].IsAsterisk));
			}
			num3++;
			j++;
		}
		return list2;
	}

	private TableItemAction? GeneTableItemAction(TableItem tableItem, DatabaseType databaseType)
	{
		if (tableItem.Detail == null)
		{
			return null;
		}
		if (tableItem.Fields == null || !tableItem.Fields.Any())
		{
			return null;
		}
		Compiler compiler = BuildComplier(databaseType);
		TableItemAction tableItemAction = new TableItemAction
		{
			ActionType = tableItem.Detail.ActionType,
			MainSql = tableItem.QuerySql
		};
		if (tableItem.Detail.Filters != null)
		{
			List<string> list = new List<string>();
			List<KeyValuePair<string, bool>> list2 = new List<KeyValuePair<string, bool>>();
			int num = 0;
			foreach (ICollection<TableItemDetailFilter> filter2 in tableItem.Detail.Filters)
			{
				List<string> list3 = new List<string>();
				foreach (TableItemDetailFilter filter in filter2)
				{
					TableItemField tableItemField = tableItem.Fields.FirstOrDefault((TableItemField o) => o.DisplayName.Equals(filter.DisplayName));
					if (tableItemField == null)
					{
						return null;
					}
					string text = (string.IsNullOrWhiteSpace(tableItemField.TableAlias) ? (compiler.WrapValue(tableItemField.ColumnName) ?? "") : (tableItemField.TableAlias + "." + compiler.WrapValue(tableItemField.ColumnName)));
					string value;
					if (filter.LogicalOperatorType == LogicalOperatorType.Equal)
					{
						value = "=";
					}
					else if (filter.LogicalOperatorType == LogicalOperatorType.NotEqual)
					{
						value = "<>";
					}
					else if (filter.LogicalOperatorType == LogicalOperatorType.GreaterThan)
					{
						value = ">";
					}
					else if (filter.LogicalOperatorType == LogicalOperatorType.LessThan)
					{
						value = "<";
					}
					else if (filter.LogicalOperatorType != LogicalOperatorType.NotNullOrEmpty)
					{
						value = string.Empty;
					}
					else
					{
						value = ((tableItemField.isValueType || tableItemField.DataTypeName.Equals("datetime", StringComparison.CurrentCultureIgnoreCase) || tableItemField.DataTypeName.Equals("date", StringComparison.CurrentCultureIgnoreCase) || tableItemField.DataTypeName.Equals("time", StringComparison.CurrentCultureIgnoreCase)) ? "is not null" : ("is not null and " + text + " <> ''"));
					}
					string value2;
					if (filter.LogicalOperatorType == LogicalOperatorType.NotNullOrEmpty)
					{
						value2 = string.Empty;
					}
					else if (filter.IsVariable)
					{
						value2 = $"{{{num++}}}";
					}
					else
					{
						value2 = (tableItemField.isValueType ? (filter.Operand ?? "") : ("'" + filter.Operand + "'"));
					}
					list3.Add($"{text} {value} {value2}");
					if (filter.IsVariable)
					{
						list2.Add(new KeyValuePair<string, bool>(filter.Operand ?? string.Empty, tableItemField.isValueType));
					}
				}
				list.Add("(" + string.Join(" and ", list3) + ")");
			}
			tableItemAction.FilterSql = string.Join(" or ", list);
			tableItemAction.FilterSqlParams = list2;
		}
		if (tableItem.Detail.Sorts != null)
		{
			List<string> list4 = new List<string>();
			foreach (TableItemDetailSort sort in tableItem.Detail.Sorts)
			{
				TableItemField tableItemField2 = tableItem.Fields.FirstOrDefault((TableItemField o) => o.DisplayName.Equals(sort.DisplayName));
				if (tableItemField2 == null)
				{
					return null;
				}
				string text2 = (string.IsNullOrWhiteSpace(tableItemField2.TableAlias) ? (compiler.WrapValue(tableItemField2.ColumnName) ?? "") : (tableItemField2.TableAlias + "." + compiler.WrapValue(tableItemField2.ColumnName)));
				list4.Add(text2 + ((sort.SortType == SortType.AscendingDescending) ? " desc" : string.Empty));
			}
			tableItemAction.SortSql = string.Join(",", list4);
		}
		if (tableItem.Detail.IsNullMapping() && tableItem.Detail.ActionType != ActionType.Delete)
		{
			return tableItemAction;
		}
		switch (tableItem.Detail.ActionType)
		{
		case ActionType.Query:
		{
			TableItemActionAssignment tableItemActionAssignment2 = new TableItemActionAssignment();
			if (tableItem.Detail.Mapping?.IoMappings != null && tableItem.Detail.Mapping.IoMappings.Any())
			{
				List<TableItemActionIOAssignment> list12 = new List<TableItemActionIOAssignment>();
				foreach (TableItemDetailIOMapping ioMapping3 in tableItem.Detail.Mapping.IoMappings)
				{
					list12.Add(new TableItemActionIOAssignment(ioMapping3.DisplayName, ioMapping3.RelativeVariable, ioMapping3.DataType));
				}
				tableItemActionAssignment2.IoAssignments = list12;
			}
			if (tableItem.Detail.Mapping?.InnerMappings != null && tableItem.Detail.Mapping.InnerMappings.Any())
			{
				List<TableItemActionInnerAssignment> list13 = new List<TableItemActionInnerAssignment>();
				foreach (TableItemDetailInnerMapping innerMapping3 in tableItem.Detail.Mapping.InnerMappings)
				{
					list13.Add(new TableItemActionInnerAssignment(innerMapping3.DisplayName, innerMapping3.RelativeVariable, innerMapping3.DataType));
				}
				tableItemActionAssignment2.InnerAssignments = list13;
			}
			if (tableItem.Detail.Mapping?.SystemMappings != null && tableItem.Detail.Mapping.SystemMappings.Any())
			{
				List<TableItemActionSystemAssignment> list14 = new List<TableItemActionSystemAssignment>();
				foreach (TableItemDetailSystemMapping systemMapping3 in tableItem.Detail.Mapping.SystemMappings)
				{
					list14.Add(new TableItemActionSystemAssignment(systemMapping3.DisplayName, systemMapping3.RelativeVariable, systemMapping3.DataType));
				}
				tableItemActionAssignment2.SystemAssignments = list14;
			}
			tableItemAction.Assignment = tableItemActionAssignment2;
			tableItemAction.MainSql = tableItem.QuerySql;
			break;
		}
		case ActionType.Modify:
		{
			if (!tableItem.IsBasic)
			{
				return tableItemAction;
			}
			List<string> list10 = new List<string>();
			List<KeyValuePair<string, bool>> list11 = new List<KeyValuePair<string, bool>>();
			int num2 = 0;
			if (tableItem.Detail.Mapping?.IoMappings != null)
			{
				foreach (TableItemDetailIOMapping ioMapping2 in tableItem.Detail.Mapping.IoMappings)
				{
					TableItemField tableItemField6 = tableItem.Fields.FirstOrDefault((TableItemField o) => o.DisplayName.Equals(ioMapping2.DisplayName));
					if (tableItemField6 == null)
					{
						return tableItemAction;
					}
					string value3 = (string.IsNullOrWhiteSpace(tableItemField6.TableAlias) ? (compiler.WrapValue(tableItemField6.ColumnName) ?? "") : (tableItemField6.TableAlias + "." + compiler.WrapValue(tableItemField6.ColumnName)));
					list10.Add($"{value3}={{{num2++}}}");
					list11.Add(new KeyValuePair<string, bool>(ioMapping2.RelativeVariable, tableItemField6.isValueType));
				}
			}
			if (tableItem.Detail.Mapping?.InnerMappings != null)
			{
				foreach (TableItemDetailInnerMapping innerMapping2 in tableItem.Detail.Mapping.InnerMappings)
				{
					TableItemField tableItemField7 = tableItem.Fields.FirstOrDefault((TableItemField o) => o.DisplayName.Equals(innerMapping2.DisplayName));
					if (tableItemField7 == null)
					{
						return tableItemAction;
					}
					string value4 = (string.IsNullOrWhiteSpace(tableItemField7.TableAlias) ? (compiler.WrapValue(tableItemField7.ColumnName) ?? "") : (tableItemField7.TableAlias + "." + compiler.WrapValue(tableItemField7.ColumnName)));
					list10.Add($"{value4}={{{num2++}}}");
					list11.Add(new KeyValuePair<string, bool>(innerMapping2.RelativeVariable, tableItemField7.isValueType));
				}
			}
			if (tableItem.Detail.Mapping?.SystemMappings != null)
			{
				foreach (TableItemDetailSystemMapping systemMapping2 in tableItem.Detail.Mapping.SystemMappings)
				{
					TableItemField tableItemField8 = tableItem.Fields.FirstOrDefault((TableItemField o) => o.DisplayName.Equals(systemMapping2.DisplayName));
					if (tableItemField8 == null)
					{
						return tableItemAction;
					}
					string value5 = (string.IsNullOrWhiteSpace(tableItemField8.TableAlias) ? (compiler.WrapValue(tableItemField8.ColumnName) ?? "") : (tableItemField8.TableAlias + "." + compiler.WrapValue(tableItemField8.ColumnName)));
					list10.Add($"{value5}={{{num2++}}}");
					list11.Add(new KeyValuePair<string, bool>(systemMapping2.RelativeVariable, tableItemField8.isValueType));
				}
			}
			tableItemAction.MainSql = "update " + compiler.WrapValue(tableItem.BasicDatabaseTableName) + " set " + string.Join(',', list10);
			tableItemAction.MainSqlParams = list11;
			break;
		}
		case ActionType.Delete:
		{
			if (!tableItem.IsBasic)
			{
				return tableItemAction;
			}
			TableItemActionAssignment tableItemActionAssignment = new TableItemActionAssignment();
			if (tableItem.Detail.Mapping?.IoMappings != null && tableItem.Detail.Mapping.IoMappings.Any())
			{
				List<TableItemActionIOAssignment> list7 = new List<TableItemActionIOAssignment>();
				foreach (TableItemDetailIOMapping ioMapping4 in tableItem.Detail.Mapping.IoMappings)
				{
					list7.Add(new TableItemActionIOAssignment(ioMapping4.DisplayName, ioMapping4.RelativeVariable, ioMapping4.DataType));
				}
				tableItemActionAssignment.IoAssignments = list7;
			}
			if (tableItem.Detail.Mapping?.InnerMappings != null && tableItem.Detail.Mapping.InnerMappings.Any())
			{
				List<TableItemActionInnerAssignment> list8 = new List<TableItemActionInnerAssignment>();
				foreach (TableItemDetailInnerMapping innerMapping4 in tableItem.Detail.Mapping.InnerMappings)
				{
					list8.Add(new TableItemActionInnerAssignment(innerMapping4.DisplayName, innerMapping4.RelativeVariable, innerMapping4.DataType));
				}
				tableItemActionAssignment.InnerAssignments = list8;
			}
			if (tableItem.Detail.Mapping?.SystemMappings != null && tableItem.Detail.Mapping.SystemMappings.Any())
			{
				List<TableItemActionSystemAssignment> list9 = new List<TableItemActionSystemAssignment>();
				foreach (TableItemDetailSystemMapping systemMapping4 in tableItem.Detail.Mapping.SystemMappings)
				{
					list9.Add(new TableItemActionSystemAssignment(systemMapping4.DisplayName, systemMapping4.RelativeVariable, systemMapping4.DataType));
				}
				tableItemActionAssignment.SystemAssignments = list9;
			}
			tableItemAction.MainSql = "delete from " + compiler.WrapValue(tableItem.BasicDatabaseTableName);
			break;
		}
		case ActionType.Insert:
		{
			if (!tableItem.IsBasic)
			{
				return tableItemAction;
			}
			List<string> list5 = new List<string>();
			List<KeyValuePair<string, bool>> list6 = new List<KeyValuePair<string, bool>>();
			if (tableItem.Detail.Mapping?.IoMappings != null)
			{
				foreach (TableItemDetailIOMapping ioMapping in tableItem.Detail.Mapping.IoMappings)
				{
					TableItemField tableItemField3 = tableItem.Fields.FirstOrDefault((TableItemField o) => o.DisplayName.Equals(ioMapping.DisplayName));
					if (tableItemField3 == null)
					{
						return tableItemAction;
					}
					string item = (string.IsNullOrWhiteSpace(tableItemField3.TableAlias) ? (compiler.WrapValue(tableItemField3.ColumnName) ?? "") : (tableItemField3.TableAlias + "." + compiler.WrapValue(tableItemField3.ColumnName)));
					list5.Add(item);
					list6.Add(new KeyValuePair<string, bool>(ioMapping.RelativeVariable, tableItemField3.isValueType));
				}
			}
			if (tableItem.Detail.Mapping?.InnerMappings != null)
			{
				foreach (TableItemDetailInnerMapping innerMapping in tableItem.Detail.Mapping.InnerMappings)
				{
					TableItemField tableItemField4 = tableItem.Fields.FirstOrDefault((TableItemField o) => o.DisplayName.Equals(innerMapping.DisplayName));
					if (tableItemField4 == null)
					{
						return tableItemAction;
					}
					string item2 = (string.IsNullOrWhiteSpace(tableItemField4.TableAlias) ? (compiler.WrapValue(tableItemField4.ColumnName) ?? "") : (tableItemField4.TableAlias + "." + compiler.WrapValue(tableItemField4.ColumnName)));
					list5.Add(item2);
					list6.Add(new KeyValuePair<string, bool>(innerMapping.RelativeVariable, tableItemField4.isValueType));
				}
			}
			if (tableItem.Detail.Mapping?.SystemMappings != null)
			{
				foreach (TableItemDetailSystemMapping systemMapping in tableItem.Detail.Mapping.SystemMappings)
				{
					TableItemField tableItemField5 = tableItem.Fields.FirstOrDefault((TableItemField o) => o.DisplayName.Equals(systemMapping.DisplayName));
					if (tableItemField5 == null)
					{
						return tableItemAction;
					}
					string item3 = (string.IsNullOrWhiteSpace(tableItemField5.TableAlias) ? (compiler.WrapValue(tableItemField5.ColumnName) ?? "") : (tableItemField5.TableAlias + "." + compiler.WrapValue(tableItemField5.ColumnName)));
					list5.Add(item3);
					list6.Add(new KeyValuePair<string, bool>(systemMapping.RelativeVariable, tableItemField5.isValueType));
				}
			}
			tableItemAction.MainSql = $"insert into {compiler.WrapValue(tableItem.BasicDatabaseTableName)} ({string.Join(',', list5)}) values ({{{string.Join("},{", Enumerable.Range(0, list5.Count))}}})";
			tableItemAction.MainSqlParams = list6;
			break;
		}
		}
		return tableItemAction;
	}

	private async Task<(bool, string, string)> QueryActionAsync(ConnectionItem item, TableItemAction action)
	{
		string errorMsg = string.Empty;
		StringBuilder sbResult = new StringBuilder();
		StringBuilder stringBuilder = sbResult;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder);
		handler.AppendLiteral("测试时间: ");
		handler.AppendFormatted(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
		stringBuilder2.AppendLine(ref handler);
		stringBuilder = sbResult;
		StringBuilder stringBuilder3 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder);
		handler.AppendLiteral("动作: ");
		handler.AppendFormatted(GetActionName(action.ActionType));
		stringBuilder3.AppendLine(ref handler);
		sbResult.AppendLine();
		if (action.ActionType != ActionType.Query)
		{
			errorMsg = "映射表配置非查询动作不能执行查询";
			return (false, errorMsg, sbResult.AppendLine(errorMsg).ToString());
		}
		if (string.IsNullOrWhiteSpace(action.MainSql))
		{
			errorMsg = "SQL查询语句为空";
			return (false, errorMsg, sbResult.AppendLine(errorMsg).ToString());
		}
		if (action.IsNullAssignment())
		{
			errorMsg = "未配置映射关系";
			return (false, errorMsg, sbResult.AppendLine(errorMsg).ToString());
		}
		List<string> list = null;
		if (action.FilterSqlParams != null && action.FilterSqlParams.Any())
		{
			list = new List<string>();
			foreach (KeyValuePair<string, bool> filterSqlParam in action.FilterSqlParams)
			{
				_variableDataCache.Raws.TryGetValue(filterSqlParam.Key, out IVariableValue value);
				if (filterSqlParam.Value)
				{
					list.Add($"{value?.Value ?? NULL}");
					continue;
				}
				list.Add((value == null) ? NULL : $"'{value.Value}'");
			}
		}
		string text;
		if (!string.IsNullOrWhiteSpace(action.FilterSql))
		{
			if (list == null)
			{
				text = action.FilterSql;
			}
			else
			{
				string? filterSql = action.FilterSql;
				object[] args = list.ToArray();
				text = string.Format(filterSql, args);
			}
		}
		else
		{
			text = string.Empty;
		}
		string filterSql2 = text;
		string sql = JoinOrderBySql(JoinWhereSql(action.MainSql, filterSql2), action.SortSql);
		Compiler compiler = BuildComplier(item.DatabaseType);
		sql = compiler.EngineCode switch
		{
			"mysql" => WrapLimited(sql, DatabaseType.MySQL, 1), 
			"sqlite" => WrapLimited(sql, DatabaseType.Sqlite, 1), 
			"sqlsrv" => WrapLimited(sql, DatabaseType.SqlServer, 1), 
			"postgres" => WrapLimited(sql, DatabaseType.PostgreSql, 1), 
			_ => throw new Exception("未支持当前数据库类型"), 
		};
		sbResult.AppendLine("数据库:");
		IEnumerable<object> enumerable = Enumerable.Empty<object>();
		try
		{
			using DbConnection dbConnection = BuildDbConnection(item.DatabaseType, item.AuthenticationType, item.Server, item.Port, item.Database, item.DatabasePath, item.UserName, item.Password);
			await dbConnection.OpenAsync().ConfigureAwait(continueOnCapturedContext: false);
			using QueryFactory db = new QueryFactory(dbConnection, compiler);
			Stopwatch stopwatch = Stopwatch.StartNew();
			enumerable = await (ConfiguredTaskAwaitable<IEnumerable<object>>)db.SelectAsync(sql).ConfigureAwait(continueOnCapturedContext: false);
			stopwatch.Stop();
			sbResult.AppendLine("执行结果: OK");
			stringBuilder = sbResult;
			StringBuilder stringBuilder4 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder);
			handler.AppendLiteral("查询时间: ");
			handler.AppendFormatted(stopwatch.Elapsed.TotalSeconds.ToString("0.00"));
			handler.AppendLiteral("s");
			stringBuilder4.AppendLine(ref handler);
		}
		catch (Exception ex)
		{
			errorMsg = ex.Message;
			sbResult.AppendLine("执行结果: ERROR");
			sbResult.AppendLine(ex.Message);
			return (false, errorMsg, sbResult.ToString());
		}
		IDictionary<string, object> dictionary = (IDictionary<string, object>)(dynamic)enumerable?.FirstOrDefault();
		if (dictionary == null)
		{
			return (true, errorMsg, sbResult.ToString());
		}
		sbResult.AppendLine().AppendLine("变量:");
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
		if (action.Assignment?.IoAssignments != null)
		{
			foreach (TableItemActionIOAssignment ioAssignment in action.Assignment.IoAssignments)
			{
				dictionary2[ioAssignment.RelativeVariable] = dictionary[ioAssignment.displayName];
			}
		}
		if (action.Assignment?.InnerAssignments != null)
		{
			foreach (TableItemActionInnerAssignment innerAssignment in action.Assignment.InnerAssignments)
			{
				dictionary2[innerAssignment.RelativeVariable] = dictionary[innerAssignment.displayName];
			}
		}
		ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>> readWriteResult = await _typeDeterminer.WriteVariableAsync(dictionary2).ConfigureAwait(continueOnCapturedContext: false);
		if (!readWriteResult.Content.All((KeyValuePair<string, DataQuality?> x) => x.Value == DataQuality.Good))
		{
			errorMsg = "变量下发失败";
			sbResult.AppendLine("下发结果: ERROR");
			foreach (string key in readWriteResult.Content.Keys)
			{
				if (readWriteResult.Content[key] != DataQuality.Good)
				{
					VariableInfo variableInfo = _typeDeterminer.FindTag(key);
					if (variableInfo != null)
					{
						stringBuilder = sbResult;
						StringBuilder stringBuilder5 = stringBuilder;
						handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder);
						handler.AppendLiteral("【");
						handler.AppendFormatted(key);
						handler.AppendLiteral("】: ");
						handler.AppendFormatted(SiotWriterError.GetErrorString(_languageRoot, variableInfo.DataType, null, null));
						stringBuilder5.AppendLine(ref handler);
					}
					else
					{
						stringBuilder = sbResult;
						StringBuilder stringBuilder6 = stringBuilder;
						handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder);
						handler.AppendLiteral("【");
						handler.AppendFormatted(key);
						handler.AppendLiteral("】: ");
						handler.AppendFormatted(readWriteResult.Content[key]);
						stringBuilder6.AppendLine(ref handler);
					}
				}
			}
			return (false, errorMsg, sbResult.ToString());
		}
		sbResult.AppendLine("下发结果: OK");
		return (true, errorMsg, sbResult.ToString());
	}

	private async Task<(bool, string, string)> ModifyActionAsync(long tableId, ConnectionItem item, TableItemAction action, bool isBackground)
	{
		string errorMsg = string.Empty;
		StringBuilder sbResult = new StringBuilder();
		StringBuilder stringBuilder = sbResult;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder);
		handler.AppendLiteral("测试时间: ");
		handler.AppendFormatted(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
		stringBuilder2.AppendLine(ref handler);
		stringBuilder = sbResult;
		StringBuilder stringBuilder3 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder);
		handler.AppendLiteral("动作: ");
		handler.AppendFormatted(GetActionName(action.ActionType));
		stringBuilder3.AppendLine(ref handler);
		sbResult.AppendLine();
		if (action.ActionType != ActionType.Modify)
		{
			errorMsg = "映射表配置非修改动作不能执行修改";
			return (false, errorMsg, sbResult.AppendLine(errorMsg).ToString());
		}
		if (string.IsNullOrWhiteSpace(action.MainSql))
		{
			errorMsg = "SQL更新语句为空";
			return (false, errorMsg, sbResult.AppendLine(errorMsg).ToString());
		}
		if (action.MainSqlParams == null || !action.MainSqlParams.Any())
		{
			errorMsg = "未配置映射关系";
			return (false, errorMsg, sbResult.AppendLine(errorMsg).ToString());
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, bool> mainSqlParam in action.MainSqlParams)
		{
			_variableDataCache.Raws.TryGetValue(mainSqlParam.Key, out IVariableValue value);
			if (mainSqlParam.Value)
			{
				list.Add($"{value?.Value ?? NULL}");
				continue;
			}
			list.Add((value == null) ? NULL : $"'{value.Value}'");
		}
		string? mainSql = action.MainSql;
		object[] args = list.ToArray();
		string mainSql2 = string.Format(mainSql, args);
		List<string> list2 = null;
		if (action.FilterSqlParams != null && action.FilterSqlParams.Any())
		{
			list2 = new List<string>();
			foreach (KeyValuePair<string, bool> filterSqlParam in action.FilterSqlParams)
			{
				_variableDataCache.Raws.TryGetValue(filterSqlParam.Key, out IVariableValue value2);
				if (filterSqlParam.Value)
				{
					list2.Add($"{value2?.Value ?? NULL}");
					continue;
				}
				list2.Add((value2 == null) ? NULL : $"'{value2.Value}'");
			}
		}
		string text;
		if (!string.IsNullOrWhiteSpace(action.FilterSql))
		{
			if (list2 == null)
			{
				text = action.FilterSql;
			}
			else
			{
				string? filterSql = action.FilterSql;
				args = list2.ToArray();
				text = string.Format(filterSql, args);
			}
		}
		else
		{
			text = string.Empty;
		}
		string filterSql2 = text;
		string sql = JoinWhereSql(mainSql2, filterSql2);
		sbResult.AppendLine("数据库:");
		try
		{
			if (isBackground)
			{
				ExecuteCacheManager executeCacheManager = _executeCacheManager;
				long id = item.Id;
				string sql2 = sql;
				IConnectionService connectionService = this;
				executeCacheManager.Add(id, new ExecuteCache(item, sql2, ActionType.Modify, connectionService, await _tableItemRepository.GetTableItemsAsync(new long[1] { tableId }).ConfigureAwait(continueOnCapturedContext: false), _logger));
				return (true, string.Empty, "执行结果: 后台写入");
			}
			Compiler compiler = BuildComplier(item.DatabaseType);
			using DbConnection dbConnection = BuildDbConnection(item.DatabaseType, item.AuthenticationType, item.Server, item.Port, item.Database, item.DatabasePath, item.UserName, item.Password);
			await dbConnection.OpenAsync().ConfigureAwait(continueOnCapturedContext: false);
			using QueryFactory db = new QueryFactory(dbConnection, compiler);
			Stopwatch stopwatch = Stopwatch.StartNew();
			await (ConfiguredTaskAwaitable<IEnumerable<object>>)db.SelectAsync(sql).ConfigureAwait(continueOnCapturedContext: false);
			stopwatch.Stop();
			sbResult.AppendLine("执行结果: OK");
			stringBuilder = sbResult;
			StringBuilder stringBuilder4 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder);
			handler.AppendLiteral("写入时间: ");
			handler.AppendFormatted(stopwatch.Elapsed.TotalSeconds.ToString("0.00"));
			handler.AppendLiteral("s");
			stringBuilder4.AppendLine(ref handler);
			return (true, errorMsg, sbResult.ToString());
		}
		catch (Exception ex)
		{
			errorMsg = ex.Message;
			sbResult.AppendLine("执行结果: ERROR");
			sbResult.AppendLine(ex.Message);
			return (false, errorMsg, sbResult.ToString());
		}
	}

	private async Task<(bool, string, string)> InsertActionAsync(long tableId, ConnectionItem item, TableItemAction action, bool isBackground)
	{
		string errorMsg = string.Empty;
		StringBuilder sbResult = new StringBuilder();
		StringBuilder stringBuilder = sbResult;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder);
		handler.AppendLiteral("测试时间: ");
		handler.AppendFormatted(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
		stringBuilder2.AppendLine(ref handler);
		stringBuilder = sbResult;
		StringBuilder stringBuilder3 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder);
		handler.AppendLiteral("动作: ");
		handler.AppendFormatted(GetActionName(action.ActionType));
		stringBuilder3.AppendLine(ref handler);
		sbResult.AppendLine();
		if (action.ActionType != ActionType.Insert)
		{
			errorMsg = "映射表配置非插入动作不能执行插入";
			return (false, errorMsg, sbResult.AppendLine(errorMsg).ToString());
		}
		if (string.IsNullOrWhiteSpace(action.MainSql))
		{
			errorMsg = "SQL插入语句为空";
			return (false, errorMsg, sbResult.AppendLine(errorMsg).ToString());
		}
		if (action.MainSqlParams == null || !action.MainSqlParams.Any())
		{
			errorMsg = "未配置映射关系";
			return (false, errorMsg, sbResult.AppendLine(errorMsg).ToString());
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, bool> mainSqlParam in action.MainSqlParams)
		{
			_variableDataCache.Raws.TryGetValue(mainSqlParam.Key, out IVariableValue value);
			if (mainSqlParam.Value)
			{
				list.Add($"{value?.Value ?? NULL}");
				continue;
			}
			list.Add((value == null) ? NULL : $"'{value.Value}'");
		}
		string? mainSql = action.MainSql;
		object[] args = list.ToArray();
		string sql = string.Format(mainSql, args);
		sbResult.AppendLine("数据库:");
		try
		{
			if (isBackground)
			{
				ExecuteCacheManager executeCacheManager = _executeCacheManager;
				long id = item.Id;
				string sql2 = sql;
				IConnectionService connectionService = this;
				executeCacheManager.Add(id, new ExecuteCache(item, sql2, ActionType.Insert, connectionService, await _tableItemRepository.GetTableItemsAsync(new long[1] { tableId }).ConfigureAwait(continueOnCapturedContext: false), _logger));
				return (true, string.Empty, "执行结果: 后台写入");
			}
			Compiler compiler = BuildComplier(item.DatabaseType);
			using DbConnection dbConnection = BuildDbConnection(item.DatabaseType, item.AuthenticationType, item.Server, item.Port, item.Database, item.DatabasePath, item.UserName, item.Password);
			await dbConnection.OpenAsync().ConfigureAwait(continueOnCapturedContext: false);
			using QueryFactory db = new QueryFactory(dbConnection, compiler);
			Stopwatch stopwatch = Stopwatch.StartNew();
			await (ConfiguredTaskAwaitable<IEnumerable<object>>)db.SelectAsync(sql).ConfigureAwait(continueOnCapturedContext: false);
			stopwatch.Stop();
			sbResult.AppendLine("执行结果: OK");
			stringBuilder = sbResult;
			StringBuilder stringBuilder4 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder);
			handler.AppendLiteral("插入时间: ");
			handler.AppendFormatted(stopwatch.Elapsed.TotalSeconds.ToString("0.00"));
			handler.AppendLiteral("s");
			stringBuilder4.AppendLine(ref handler);
			return (true, errorMsg, sbResult.ToString());
		}
		catch (Exception ex)
		{
			errorMsg = ex.Message;
			sbResult.AppendLine("执行结果: ERROR");
			sbResult.AppendLine(ex.Message);
			return (false, errorMsg, sbResult.ToString());
		}
	}

	private async Task<(bool, string, string)> DeleteActionAsync(long tableId, ConnectionItem item, TableItemAction action, bool isBackground)
	{
		string errorMsg = string.Empty;
		StringBuilder sbResult = new StringBuilder();
		StringBuilder stringBuilder = sbResult;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder);
		handler.AppendLiteral("测试时间: ");
		handler.AppendFormatted(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
		stringBuilder2.AppendLine(ref handler);
		stringBuilder = sbResult;
		StringBuilder stringBuilder3 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder);
		handler.AppendLiteral("动作: ");
		handler.AppendFormatted(GetActionName(action.ActionType));
		stringBuilder3.AppendLine(ref handler);
		sbResult.AppendLine();
		if (action.ActionType != ActionType.Delete)
		{
			errorMsg = "映射表配置非删除动作不能执行删除";
			return (false, errorMsg, sbResult.AppendLine(errorMsg).ToString());
		}
		if (string.IsNullOrWhiteSpace(action.MainSql))
		{
			errorMsg = "SQL删除语句为空";
			return (false, errorMsg, sbResult.AppendLine(errorMsg).ToString());
		}
		List<string> list = null;
		if (action.FilterSqlParams != null && action.FilterSqlParams.Any())
		{
			list = new List<string>();
			foreach (KeyValuePair<string, bool> filterSqlParam in action.FilterSqlParams)
			{
				_variableDataCache.Raws.TryGetValue(filterSqlParam.Key, out IVariableValue value);
				if (filterSqlParam.Value)
				{
					list.Add($"{value?.Value ?? NULL}");
					continue;
				}
				list.Add((value == null) ? NULL : $"'{value.Value}'");
			}
		}
		string text;
		if (!string.IsNullOrWhiteSpace(action.FilterSql))
		{
			if (list == null)
			{
				text = action.FilterSql;
			}
			else
			{
				string? filterSql = action.FilterSql;
				object[] args = list.ToArray();
				text = string.Format(filterSql, args);
			}
		}
		else
		{
			text = string.Empty;
		}
		string filterSql2 = text;
		string sql = JoinWhereSql(action.MainSql, filterSql2);
		sbResult.AppendLine("数据库:");
		try
		{
			if (isBackground)
			{
				ExecuteCacheManager executeCacheManager = _executeCacheManager;
				long id = item.Id;
				string sql2 = sql;
				IConnectionService connectionService = this;
				executeCacheManager.Add(id, new ExecuteCache(item, sql2, ActionType.Delete, connectionService, await _tableItemRepository.GetTableItemsAsync(new long[1] { tableId }).ConfigureAwait(continueOnCapturedContext: false), _logger));
				return (true, string.Empty, "执行结果: 后台写入");
			}
			Compiler compiler = BuildComplier(item.DatabaseType);
			using DbConnection dbConnection = BuildDbConnection(item.DatabaseType, item.AuthenticationType, item.Server, item.Port, item.Database, item.DatabasePath, item.UserName, item.Password);
			await dbConnection.OpenAsync().ConfigureAwait(continueOnCapturedContext: false);
			using QueryFactory db = new QueryFactory(dbConnection, compiler);
			Stopwatch stopwatch = Stopwatch.StartNew();
			await (ConfiguredTaskAwaitable<IEnumerable<object>>)db.SelectAsync(sql).ConfigureAwait(continueOnCapturedContext: false);
			stopwatch.Stop();
			sbResult.AppendLine("执行结果: OK");
			stringBuilder = sbResult;
			StringBuilder stringBuilder4 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder);
			handler.AppendLiteral("删除时间: ");
			handler.AppendFormatted(stopwatch.Elapsed.TotalSeconds.ToString("0.00"));
			handler.AppendLiteral("s");
			stringBuilder4.AppendLine(ref handler);
			return (true, errorMsg, sbResult.ToString());
		}
		catch (Exception ex)
		{
			errorMsg = ex.Message;
			sbResult.AppendLine("执行结果: ERROR");
			sbResult.AppendLine(ex.Message);
			return (false, errorMsg, sbResult.ToString());
		}
	}

	private string GetActionName(ActionType actionType)
	{
		return actionType switch
		{
			ActionType.Query => "查询", 
			ActionType.Modify => "修改", 
			ActionType.Insert => "插入", 
			ActionType.Delete => "删除", 
			_ => "未知", 
		};
	}

	private string WrapLimited(string sql, DatabaseType databaseType, int limited)
	{
		if (string.IsNullOrWhiteSpace(sql))
		{
			return sql;
		}
		switch (databaseType)
		{
		case DatabaseType.MySQL:
		case DatabaseType.Sqlite:
		case DatabaseType.PostgreSql:
			return $"{sql} limit {limited}";
		case DatabaseType.SqlServer:
		{
			int startIndex = sql.IndexOfKeyWord(SELECT, StringComparison.CurrentCultureIgnoreCase) + SELECT.Length;
			return sql.Insert(startIndex, $" top {limited} ");
		}
		default:
			throw new Exception($"Database type: {databaseType} is illegal!");
		}
	}

	private string TransformToCountSql(string mainSql)
	{
		if (string.IsNullOrWhiteSpace(mainSql))
		{
			return mainSql;
		}
		int num = mainSql.IndexOfKeyWord(SELECT, StringComparison.CurrentCultureIgnoreCase);
		int num2 = mainSql.IndexOfKeyWord(FROM, StringComparison.CurrentCultureIgnoreCase);
		string text = mainSql.Substring(0, num + SELECT.Length);
		int num3 = num2;
		return text + " count(1) " + mainSql.Substring(num3, mainSql.Length - num3);
	}

	private string JoinWhereSql(string mainSql, string? filterSql)
	{
		if (string.IsNullOrWhiteSpace(mainSql))
		{
			return mainSql;
		}
		if (string.IsNullOrWhiteSpace(filterSql))
		{
			return mainSql.Trim();
		}
		int num = mainSql.IndexOfKeyWord("where", StringComparison.CurrentCultureIgnoreCase);
		if (num > -1)
		{
			return mainSql.Insert(num + "where".Length, " (" + filterSql.Trim() + ") and ");
		}
		int num2 = mainSql.LastIndexOfKeyWord("order", StringComparison.CurrentCultureIgnoreCase);
		if (num2 > -1)
		{
			int num3 = mainSql.LastIndexOfKeyWord("by", StringComparison.CurrentCultureIgnoreCase);
			if (num3 > num2)
			{
				int num4 = num2 + "order".Length;
				if (string.IsNullOrWhiteSpace(mainSql.Substring(num4, num3 - num4)))
				{
					return mainSql.Insert(num2, "where " + filterSql.Trim() + " ");
				}
			}
		}
		return mainSql.Trim() + " where " + filterSql.Trim();
	}

	private string JoinOrderBySql(string mainSql, string? sortSql)
	{
		if (string.IsNullOrWhiteSpace(mainSql))
		{
			return mainSql;
		}
		if (string.IsNullOrWhiteSpace(sortSql))
		{
			return mainSql.Trim();
		}
		int num = mainSql.LastIndexOfKeyWord("order", StringComparison.CurrentCultureIgnoreCase);
		if (num > -1)
		{
			int num2 = mainSql.LastIndexOfKeyWord("by", StringComparison.CurrentCultureIgnoreCase);
			if (num2 > num)
			{
				int num3 = num + "order".Length;
				if (string.IsNullOrWhiteSpace(mainSql.Substring(num3, num2 - num3)))
				{
					return mainSql.Insert(num2 + "by".Length, " " + sortSql.Trim() + ",");
				}
			}
		}
		return mainSql.Trim() + " order by " + sortSql.Trim();
	}

	internal DbConnection BuildDbConnection(DatabaseType databaseType, AuthenticationType? authenticationType, string? server, int? port, string? database, string? databasePath, string? userName, string? password)
	{
		return databaseType switch
		{
			DatabaseType.MySQL => (DbConnection)BuildMySqlConnection(server, port, database, userName, password), 
			DatabaseType.Sqlite => BuildSqliteConnection(databasePath, password), 
			DatabaseType.SqlServer => BuildMsSqlConnection(authenticationType, server, port, database, userName, password), 
			DatabaseType.PostgreSql => BuildPostgreSqlConnection(server, port, database, userName, password), 
			_ => throw new Exception($"Database type: {databaseType} is illegal!"), 
		};
	}

	private MySqlConnection BuildMySqlConnection(string? server, int? port, string? database, string? userName, string? password)
	{
		return new MySqlConnection($"Server={server};Port={port};Database={database};Uid={userName};Pwd={password};default command timeout=5;");
	}

	private SqliteConnection BuildSqliteConnection(string? databasePath, string? password)
	{
		if (!string.IsNullOrWhiteSpace(password))
		{
			return new SqliteConnection($"Data Source={databasePath};Password={password};Mode=ReadWrite;");
		}
		return new SqliteConnection("Data Source=" + databasePath + ";Mode=ReadWrite;");
	}

	private SqlConnection BuildMsSqlConnection(AuthenticationType? authenticationType, string? server, int? port, string? database, string? userName, string? password)
	{
		return authenticationType switch
		{
			AuthenticationType.SqlServer => new SqlConnection($"Server={server},{port};Database={database};User Id={userName};Password={password};Trusted_Connection=False;Connect Timeout=5;"), 
			AuthenticationType.Windows => new SqlConnection($"Server={server},{port};Database={database};Trusted_Connection=True;Connect Timeout=5;"), 
			_ => throw new Exception($"Authentication type: {authenticationType} is illegal!"), 
		};
	}

	private NpgsqlConnection BuildPostgreSqlConnection(string? server, int? port, string? database, string? userName, string? password)
	{
		return new NpgsqlConnection($"Host={server};Port={port};Username={userName};Password={password};Database={database};Timeout=5");
	}

	internal Compiler BuildComplier(DatabaseType databaseType)
	{
		return databaseType switch
		{
			DatabaseType.MySQL => (Compiler)new MySqlCompiler(), 
			DatabaseType.Sqlite => new SqliteCompiler(), 
			DatabaseType.SqlServer => new SqlServerCompiler(), 
			DatabaseType.PostgreSql => new PostgresCompiler(), 
			_ => throw new Exception($"Database type: {databaseType} is illegal!"), 
		};
	}

	public void BuildDataPipeline(TableItemTrigger trigger, long connectionItemId, long tableItemId, TableItemAction tableItemAction)
	{
		DataSourceBuilder dataSourceBuilder = CreateDataSource(trigger);
		if (dataSourceBuilder != null)
		{
			DataPoolBuilder builder = dataSourceBuilder.AddProcessingUnit().WithConfig(new ConnectionServiceUnitConfig(Guid.NewGuid().ToString("N"), connectionItemId, trigger.TableItemId, tableItemAction)).ToPool()
				.WithConfig(new DemoDataPoolConfig(Guid.NewGuid().ToString("N")));
			DataPipeline dataPipelines = _dataPipelineBuilder.BuildDataPipeline(builder);
			_dataPipelineService.ReleasePipeline("Connection", trigger.Id.ToString());
			_dataPipelineService.InitPipeline("Connection", trigger.Id.ToString(), dataPipelines);
		}
	}

	private DataSourceBuilder CreateDataSource(TableItemTrigger trigger)
	{
		DataSourceBuilder result = null;
		switch (trigger.TriggerType)
		{
		case TriggerType.定时触发:
			result = CreateSIOTPollingDataSource(trigger);
			break;
		case TriggerType.变量触发:
			result = CreateSIOTListeningDataSource(trigger, isListenToTableVariable: false);
			break;
		case TriggerType.报警触发:
			result = CreateVariableAlarmListeningDataSource(trigger);
			break;
		case TriggerType.外设触发:
			result = CreatePeripheralListeningDataSource(trigger);
			break;
		}
		return result;
	}

	private DataSourceBuilder CreateSIOTPollingDataSource(TableItemTrigger trigger)
	{
		return new DataSourceBuilder(_dataPipelineFactory).WithConfig(new SIOTPollingDataSourceConfig(Guid.NewGuid().ToString(), trigger.FrequencyUnit, trigger.FrequencyValue, new SIOTMetadataInfo
		{
			ID = Guid.NewGuid().ToString(),
			Type = "SIOT",
			MetadataFieldInfos = new List<SIOTMetadataFieldInfo>()
		}, (!trigger.EffectiveDateTime.HasValue) ? DateTime.Now : trigger.EffectiveDateTime.Value, isAggregateTable: false, trigger.MatchAll ? trigger.Condition : null));
	}

	private DataSourceBuilder CreateSIOTListeningDataSource(TableItemTrigger trigger, bool isListenToTableVariable)
	{
		string expression = null;
		if (!string.IsNullOrWhiteSpace(trigger.Condition) && ((isListenToTableVariable && trigger.MatchAll) || !isListenToTableVariable))
		{
			expression = trigger.Condition;
		}
		return new DataSourceBuilder(_dataPipelineFactory).WithConfig(new SIOTListeningDataSourceConfig(Guid.NewGuid().ToString(), new SIOTMetadataInfo
		{
			ID = Guid.NewGuid().ToString(),
			Type = "SIOT",
			MetadataFieldInfos = new List<SIOTMetadataFieldInfo>()
		}, expression, trigger.ConditionDetail, trigger.FrequencyCheck ? new int?(trigger.FrequencyValue) : ((int?)null), trigger.FrequencyUnit, isFillMetadataVariableValue: false, isListenToTableVariable: false));
	}

	private DataSourceBuilder CreateVariableAlarmListeningDataSource(TableItemTrigger trigger)
	{
		return new DataSourceBuilder(_dataPipelineFactory).WithConfig(new VariableAlarmListeningDataSourceConfig(Guid.NewGuid().ToString(), trigger.AlarmPointIds.Select((Guid p) => p.ToString()).ToArray(), trigger.FrequencyCheck ? new int?(trigger.FrequencyValue) : ((int?)null), trigger.FrequencyUnit, new SIOTMetadataInfo
		{
			ID = Guid.NewGuid().ToString(),
			Type = "SIOT",
			MetadataFieldInfos = new List<SIOTMetadataFieldInfo>()
		}));
	}

	private DataSourceBuilder CreatePeripheralListeningDataSource(TableItemTrigger trigger)
	{
		return new DataSourceBuilder(_dataPipelineFactory).WithConfig(new PeripheralDataSourceConfig(Guid.NewGuid().ToString(), trigger.FrequencyCheck ? new int?(trigger.FrequencyValue) : ((int?)null), trigger.FrequencyUnit)
		{
			Peripherals = trigger.DeviceData,
			MetadataFieldInfos = new List<SIOTMetadataFieldInfo>()
		});
	}
}
