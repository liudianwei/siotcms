using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Ao.Stock.Explains;
using Ao.Stock.Mirror;
using Ao.Stock.Querying;
using CMS.DataPersistence;
using CMS.DataPersistence.Data;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.DataPersistence.SQL.Sqlkata;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.DataProcessingUnitImpl;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.Data.Abstractions.DataSetProviders;
using CMS.Unit.Data.Internal;
using CMS.Unit.Data.Models.DataSetProviders;
using CMS.Unit.Data.Services;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using Dapper;
using DatabaseSchemaReader.DataSchema;
using Microsoft.Extensions.Logging;
using SqlKata;
using SqlKata.Execution;

namespace CMS.Unit.Data.DataSetProviders;

public class DefaultDataSetProvider : IDataSetProvider
{
	private readonly IFolderService _folderService;

	private readonly IFilingTableService _filingTableService;

	private readonly IAggregateTableService _aggregateTableService;

	private readonly DBHelper _dbHelper;

	private readonly PubSubClient _pubSubClient;

	private readonly ILogger<DemoUnit> _demoLogger;

	private readonly ILogger<DefaultDataSetProvider> _logger;

	public string Key => "data";

	public string Name => "数据管理";

	public int Order { get; set; } = int.MinValue;

	public IEnumerable<ProviderOperationType> Operations => new ProviderOperationType[3]
	{
		ProviderOperationType.DiagramQuery,
		ProviderOperationType.Report,
		ProviderOperationType.EventAction
	};

	public DefaultDataSetProvider(IFolderService folderService, IFilingTableService filingTableService, IAggregateTableService aggregateTableService, ILogger<DefaultDataSetProvider> logger, DBHelper dbHelper, PubSubClient pubSubClient, ILogger<DemoUnit> demoLogger)
	{
		_folderService = folderService;
		_filingTableService = filingTableService;
		_aggregateTableService = aggregateTableService;
		_logger = logger;
		_dbHelper = dbHelper;
		_pubSubClient = pubSubClient;
		_demoLogger = demoLogger;
	}

	public async Task<IEnumerable<DataSetNode>> GetDataTableTreeAsync()
	{
		DataSetNode root = new DataSetNode
		{
			Id = Guid.Empty.ToString(),
			IsFolder = true
		};
		await BuildTreeAsync(root);
		return root.Children;
	}

	public async Task<IEnumerable<DataFieldDto>> GetDataFieldsAsync(string dataSetId)
	{
		Guid id = Guid.Parse(dataSetId);
		FilingTable filingTable = await _filingTableService.GetFilingTableAsync(id);
		if (filingTable != null)
		{
			return await GetFilingTableFields(filingTable);
		}
		AggregateTable aggregateTable = await _aggregateTableService.GetAggregateTableAsync(id);
		if (aggregateTable == null)
		{
			throw new KeyNotFoundException(dataSetId);
		}
		return await GetAggregateTableFields(aggregateTable);
	}

	public async Task<MigratorTypeInfo> GetMigratorTypeInfoAsync(GetDataRequest request)
	{
		return await _dbHelper.FillingTableConversion.GetMigratorTypeAsync(request.DataSetId);
	}

	public async Task<IEnumerable<IDictionary<string, object?>>?> QueryOriginalAsync(string dataSetId, int limit, int skip = 0)
	{
		MigratorTypeInfo migType = await _dbHelper.FillingTableConversion.GetMigratorTypeAsync(dataSetId);
		using DbConnection dbc = await _dbHelper.GetDbConnectionAsync();
		QueryFactory queryFactory = new QueryFactory(dbc, _dbHelper.Compiler);
		Query query = queryFactory.Query(dataSetId).OrderByDesc("_id").Limit(limit);
		string sql = queryFactory.Compiler.Compile(query).ToString();
		DataActivity.GetDataStartWithSql(_logger, sql, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\DataSetProviders\\DefaultDataSetProvider.cs", "QueryOriginalAsync", 118);
		List<object> list = (await query.GetAsync()).ToList();
		if (list.Count == 0)
		{
			DataActivity.GetDataNoData(_logger, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\DataSetProviders\\DefaultDataSetProvider.cs", "QueryOriginalAsync", 123);
			return new List<IDictionary<string, object>>(0);
		}
		DataActivity.GetDataDone(_logger, list.Count, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\DataSetProviders\\DefaultDataSetProvider.cs", "QueryOriginalAsync", 127);
		List<IDictionary<string, object>> list2 = new List<IDictionary<string, object>>(list.Count);
		List<string> list3 = ((IDictionary<string, object>)(dynamic)list[0]).Keys.ToList();
		bool flag = KnowsDbCode.IsSqlite(_dbHelper.RuntimeConfig.EngineCode);
		for (int k = 0; k < list.Count; k++)
		{
			IDictionary<string, object> dictionary = (IDictionary<string, object>)(dynamic)list[k];
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			foreach (string item in list3)
			{
				string key = item;
				bool flag2 = false;
				object obj = dictionary[item];
				if (obj == null)
				{
					dictionary2[key] = obj;
					continue;
				}
				if (migType.GetFieldTypeOrUnknow(item) == FieldType.日期)
				{
					DateTime time = ((!flag) ? ((DateTime)obj) : DateTime.Parse(obj.ToString() ?? string.Empty));
					dictionary2[key] = migType.FormatTime(item, time);
					continue;
				}
				if (flag2)
				{
					dictionary2["id"] = dictionary[item];
				}
				dictionary2[key] = dictionary[item];
			}
			list2.Add(dictionary2);
		}
		return list2;
	}

	public async Task<GetDataResultBack?> QueryDataAsync(GetDataRequest request, Action<MigratorTypeInfo, QueryExecuteContext>? action = null, ReplyNameModes replyNameMode = ReplyNameModes.ReplaceId)
	{
		MigratorTypeInfo opt = await _dbHelper.FillingTableConversion.GetMigratorTypeAsync(request.DataSetId);
		if (opt == null)
		{
			return null;
		}
		if (!string.IsNullOrWhiteSpace(request.WhereJson))
		{
			request.WhereJson = request.WhereJson.Replace("数据ID", "_id");
		}
		using DbConnection dbc = await _dbHelper.GetDbConnectionAsync();
		dbc.Open();
		List<IQueryTranslateResult?> result = new List<IQueryTranslateResult>((!request.Total) ? 1 : 2);
		request.ReplaceNames(opt, request.NoAggregation);
		bool hasTimestamp = opt.Fields.Any((MigratorFieldInfo x) => x.Name == "记录时间");
		int fieldCount = request.Measures.Count + request.Dimensions.Length + 1;
		KataSQLQueryExecuter executer = new KataSQLQueryExecuter(dbc, _dbHelper.Compiler, fieldCount, _logger);
		QueryExecuteContext executeContext = new QueryExecuteContext();
		action?.Invoke(opt, executeContext);
		Query query = new Query().From(request.DataSetId);
		query = MergetRequest(query, request, opt, replyNameMode, noSelect: false, null, hasTimestamp);
		Query clone = query.Clone();
		if (request.DataLimit.HasValue)
		{
			int num = request.DataLimit.Value;
			if (request.Limit.HasValue && request.Limit.Value < num)
			{
				num = request.Limit.Value;
			}
			if (request.PageIndex.HasValue && request.PageSize.HasValue && request.Limit.HasValue)
			{
				int? num2 = request.PageIndex * request.PageSize - request.Limit;
				if (num2 > request.PageSize)
				{
					num = 0;
				}
				else if (num2 > 0)
				{
					int num3 = request.Limit.Value % request.PageSize.Value;
					if (num3 < num)
					{
						num = num3;
					}
				}
			}
			query = query.Limit(num);
		}
		if (request.PageIndex.HasValue && request.PageSize.HasValue)
		{
			query = query.Skip((request.PageIndex.Value - 1) * request.PageSize.Value);
		}
		double? cc = null;
		List<double> qc = new List<double>();
		ValueStopwatch sw = ValueStopwatch.StartNew();
		Dictionary<string, Dictionary<string, object>> mergeResult = (executeContext.MergeResults = new Dictionary<string, Dictionary<string, object>>());
		foreach (SaveDataConfigMeasure item in request.Measures)
		{
			if (item.MergeType != MultipleMergeTypes.None)
			{
				string key = item.FieldName + $"({(int)item.Mode})";
				if (!mergeResult.TryGetValue(key, out Dictionary<string, object> map))
				{
					map = (mergeResult[key] = new Dictionary<string, object>());
				}
				KeyValuePair<string, object> keyValuePair = await QueryMergeItemAsync(request.DataSetId, item.FieldName, null, request.Dimensions, item.Mode, opt, dbc, request.Filters, qc, result, item.MergeType, request.WhereJson);
				map[((int)item.MergeType).ToString()] = keyValuePair.Value;
				map = null;
			}
		}
		IQueryResult res = await executer.ExecuteAsync(query, executeContext);
		qc.Add(sw.GetElapsedTime().TotalMilliseconds);
		result.Add(res.TranslateResult);
		long? total = null;
		if (request.Total)
		{
			clone = clone.Clone().ClearComponent("select").ClearComponent("order");
			if (request.Limit.HasValue)
			{
				clone = clone.Limit(request.Limit.Value);
			}
			Query countQuery = new Query().From(clone.SelectRaw("1 as c"), "_").AsCount();
			sw = ValueStopwatch.StartNew();
			total = await executer.CountAsync(countQuery, executeContext);
			cc = sw.GetElapsedTime().TotalMilliseconds;
			IQueryTranslateResult queryInfo = executer.GetQueryInfo(countQuery, executeContext);
			result.Add(queryInfo);
		}
		IList explainResults = null;
		if (request.Explain)
		{
			string sql = _dbHelper.Compiler.Compile(query).ToString();
			if (KnowsDbCode.IsMysql(_dbHelper.RuntimeConfig.EngineCode) || KnowsDbCode.IsMariaDB(_dbHelper.RuntimeConfig.EngineCode))
			{
				string sql2 = ExplainGenerator.MySql(sql);
				explainResults = ExplainResultSet<MySqlExplainResult>.FromDbConnection(dbc, sql2);
			}
			else if (KnowsDbCode.IsSqlite(_dbHelper.RuntimeConfig.EngineCode))
			{
				string sql3 = ExplainGenerator.Sqlite(sql);
				explainResults = ExplainResultSet<SqliteExplainResult>.FromDbConnection(dbc, sql3);
			}
			else if (KnowsDbCode.IsPostgreSql(_dbHelper.RuntimeConfig.EngineCode))
			{
				string sql4 = ExplainGenerator.PostgreSql(sql);
				explainResults = ExplainResultSet<PostgreSqlExplainResult>.FromDbConnection(dbc, sql4);
			}
		}
		return new GetDataResultBack
		{
			Result = res,
			KeyNameMap = opt.IdNameMap,
			QueryTranslateResults = result,
			Total = total,
			ExplainResults = explainResults,
			CC = cc,
			QC = qc,
			MergeData = mergeResult
		};
	}

	public async Task<QueryColumnResult?> QueryColumnAsync(string dataSetId, string fieldName, int? limit, bool distinct)
	{
		MigratorTypeInfo opt = await _dbHelper.FillingTableConversion.GetMigratorTypeAsync(dataSetId);
		if (opt == null)
		{
			return null;
		}
		string name = fieldName;
		string value;
		if (name == "数据ID")
		{
			name = "_id";
		}
		else if (opt.IdNameMap.TryGetValue(fieldName, out value))
		{
			name = value;
		}
		using DbConnection dbc = await _dbHelper.GetDbConnectionAsync();
		Query query = new Query(dataSetId).Select(name);
		if (distinct)
		{
			query = query.Distinct();
		}
		if (limit.HasValue)
		{
			query = query.Limit(limit.Value);
		}
		if (KnowsDbCode.IsSqlServer(_dbHelper.RuntimeConfig.EngineCode))
		{
			query.OrderBy(name);
		}
		string sql = _dbHelper.Compiler.Compile(query).ToString();
		using DbCommand command = dbc.CreateCommand(sql);
		using DbDataReader dbDataReader = await command.ExecuteReaderAsync();
		QueryColumnResult queryColumnResult = new QueryColumnResult
		{
			DataSetId = dataSetId
		};
		queryColumnResult.Values = new List<object>();
		while (dbDataReader.Read())
		{
			object obj = dbDataReader[0];
			if (!(obj is DateTime time))
			{
				if (obj is decimal num)
				{
					decimal num2 = Math.Round(num);
					queryColumnResult.Values.Add((num2 == num) ? num2 : num);
				}
				else if (obj is DBNull)
				{
					queryColumnResult.Values.Add(null);
				}
				else
				{
					queryColumnResult.Values.Add(obj);
				}
			}
			else
			{
				queryColumnResult.Values.Add(opt.FormatTime(dbDataReader.GetName(0), time));
			}
		}
		return queryColumnResult;
	}

	public async Task<IEnumerable<IDictionary<string, string?>>> SelectAsync(GetDataRequest request)
	{
		Query query = await GetQueryAsync(request, _dbHelper);
		if (request.Limit.HasValue)
		{
			query = query.Limit(request.Limit.Value);
		}
		string sql = _dbHelper.Compiler.Compile(query).ToString();
		return await _dbHelper.ReadMapAsync(sql);
	}

	public async Task<int> InsertAsync(string dataSetId, IDictionary<string, string?> data)
	{
		List<FilingTableField> fields = await _dbHelper.FilingTableRepository.GetFilingTableFieldsAsync(Guid.Parse(dataSetId));
		if (fields == null || fields.Count == 0)
		{
			throw new Exception("数据表" + dataSetId + "不存在");
		}
		using DbConnection conn = await _dbHelper.GetDbConnectionAsync();
		DateTime now = DateTime.Now;
		Dictionary<string, object?> effectData = new Dictionary<string, object>
		{
			["记录时间"] = now,
			["更新时间"] = now
		};
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (KeyValuePair<string, string> kv in data)
		{
			FilingTableField filingTableField = fields.FirstOrDefault((FilingTableField x) => x.Id == kv.Key);
			if (filingTableField == null)
			{
				throw new Exception("数据表" + dataSetId + "不存在字段" + kv.Key);
			}
			if (!filingTableField.Nullable && string.IsNullOrEmpty(kv.Value))
			{
				return -3;
			}
			if (filingTableField.IsIndex)
			{
				string text = _dbHelper.Wrapper.Quto(filingTableField.FieldName) + " = " + _dbHelper.ValueToStringNoWrap(filingTableField, kv.Value);
				if (kv.Value == null)
				{
					text = _dbHelper.Wrapper.Quto(filingTableField.FieldName) + " IS NULL";
				}
				string sql = "SELECT 1 FROM " + _dbHelper.Wrapper.Quto(dataSetId) + " WHERE " + text;
				if (conn.Query(sql).Any())
				{
					return -2;
				}
			}
			effectData[filingTableField.FieldName] = _dbHelper.ValueToObject(filingTableField, kv.Value);
			list.Add(_dbHelper.Wrapper.Quto(filingTableField.FieldName));
			list2.Add(_dbHelper.ValueToString(filingTableField, kv.Value));
		}
		list.Add(_dbHelper.Wrapper.Quto("记录时间"));
		list.Add(_dbHelper.Wrapper.Quto("更新时间"));
		list2.Add(_dbHelper.Wrapper.WrapValue(now));
		list2.Add(_dbHelper.Wrapper.WrapValue(now));
		string sql2 = $"INSERT INTO {_dbHelper.Wrapper.Quto(dataSetId)}({string.Join(',', list)}) VALUES ({string.Join(',', list2)})";
		int result = await conn.ExecuteAsync(sql2);
		List<DataMessage> list3 = new List<DataMessage>();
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
				{ "IsDataAggregationDataKey", false },
				{
					"DataPoolEffectItem",
					new List<DataPoolEffectItem>
					{
						new DataPoolEffectItem
						{
							New = effectData
						}
					}
				}
			}
		});
		list3.Add(dataMessage);
		_pubSubClient.Publish(new DataPipelineEvent(_pubSubClient.GetTableCompleteTopic(dataSetId), list3));
		_pubSubClient.Publish(new DataPipelineEvent(_pubSubClient.GetTableChangedTopic(dataSetId), list3));
		return result;
	}

	public async Task<int> UpdateAsync(UpdateRequest request)
	{
		MigratorTypeInfo conv = await _dbHelper.FillingTableConversion.GetMigratorTypeAsync(request.Request.DataSetId);
		using DbConnection dbc = await _dbHelper.GetDbConnectionAsync();
		DatabaseTable dDL = _dbHelper.GetDDL(dbc, request.Request.DataSetId);
		if (dDL == null)
		{
			throw new Exception("表" + request.Request.DataSetId + "不存在");
		}
		Dictionary<string, DatabaseColumn> mapColumns = dDL.Columns.ToDictionary((DatabaseColumn x) => x.Name);
		List<string?> cols = new List<string>();
		List<object?> colValues = new List<object>();
		if (dDL.Columns.Any((DatabaseColumn x) => x.Name == "更新时间"))
		{
			cols.Add("更新时间");
			colValues.Add(DateTime.Now);
		}
		foreach (KeyValuePair<string, string> c2 in request.Updates)
		{
			string text = c2.Key;
			MigratorFieldInfo migratorFieldInfo = conv.Fields.FirstOrDefault((MigratorFieldInfo x) => x.Id == c2.Key);
			if (migratorFieldInfo != null)
			{
				text = migratorFieldInfo.Name;
			}
			if (!mapColumns.TryGetValue(text, out var value))
			{
				throw new Exception($"列{request.Request.DataSetId}.{c2.Key}不存在");
			}
			if (!value.Nullable && string.IsNullOrEmpty(c2.Value))
			{
				return -3;
			}
			cols.Add(text);
			colValues.Add(_dbHelper.ValueToObject(value, c2.Value));
		}
		Query query = await GetQueryAsync(request.Request, _dbHelper);
		Query query2 = query.Clone().ClearComponent("select").SelectRaw("*");
		string sql = _dbHelper.Compiler.Compile(query2).ToString();
		List<IDictionary<string, object>> effectData = (await dbc.QueryAsync(sql)).Select((dynamic x) => (IDictionary<string, object>)x).ToList();
		foreach (KeyValuePair<string, string> c3 in request.Updates)
		{
			foreach (IDictionary<string, object> item in effectData)
			{
				string key = c3.Key;
				MigratorFieldInfo migratorFieldInfo2 = conv.Fields.FirstOrDefault((MigratorFieldInfo x) => x.Id == c3.Key);
				if (migratorFieldInfo2 != null)
				{
					key = migratorFieldInfo2.Name;
				}
				item[key] = _dbHelper.ValueToObject(mapColumns[key], c3.Value);
			}
		}
		query = query.AsUpdate(cols, colValues);
		string sql2 = _dbHelper.Compiler.Compile(query).ToString();
		int result = await dbc.ExecuteAsync(sql2);
		List<DataMessage> list = new List<DataMessage>();
		foreach (IDictionary<string, object> item2 in effectData)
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
					{ "IsDataAggregationDataKey", false },
					{
						"DataPoolEffectItem",
						new List<DataPoolEffectItem>
						{
							new DataPoolEffectItem
							{
								New = item2
							}
						}
					}
				}
			});
			list.Add(dataMessage);
		}
		if (list.Count != 0)
		{
			foreach (DataMessage item3 in list)
			{
				_pubSubClient.Publish(new DataPipelineEvent(_pubSubClient.GetTableCompleteTopic(request.Request.DataSetId), new List<DataMessage> { item3 }));
				_pubSubClient.Publish(new DataPipelineEvent(_pubSubClient.GetTableChangedTopic(request.Request.DataSetId), new List<DataMessage> { item3 }));
			}
		}
		return result;
	}

	public async Task<int> DeleteAsync(GetDataRequest request)
	{
		using DbConnection dbc = await _dbHelper.GetDbConnectionAsync();
		(_dbHelper.GetDDL(dbc, request.DataSetId) ?? throw new Exception("表" + request.DataSetId + "不存在")).Columns.ToDictionary((DatabaseColumn x) => x.Name);
		Query query = (await GetQueryAsync(request, _dbHelper)).ClearComponent("select").Select("_id");
		if (request.Limit.HasValue)
		{
			query = query.Limit(request.Limit.Value);
		}
		string sql = _dbHelper.Compiler.Compile(query).ToString();
		using DbTransaction trans = dbc.BeginTransaction();
		List<int> ids = new List<int>();
		using (IDataReader dataReader = dbc.ExecuteReader(sql, null, trans))
		{
			while (dataReader.Read())
			{
				ids.Add(Convert.ToInt32(dataReader[0]));
			}
		}
		foreach (int item in ids)
		{
			Query query2 = new Query(request.DataSetId).Where("_id", item).AsDelete();
			string sql2 = _dbHelper.Compiler.Compile(query2).ToString();
			await dbc.ExecuteAsync(sql2, null, trans);
		}
		trans.Commit();
		_pubSubClient.Publish(new DataPipelineEvent(_pubSubClient.GetTableChangedTopic(request.DataSetId), null));
		return ids.Count;
	}

	private async Task BuildTreeAsync(DataSetNode node)
	{
		if (!node.IsFolder)
		{
			return;
		}
		Guid id = Guid.Parse(node.Id);
		List<Folder> folderChildren = await _folderService.GetFolderChildrenAsync(id);
		List<FilingTable> filingTableChildren = await _filingTableService.GetFilingTablesAsync(id);
		List<AggregateTable> aggregateTablesChildren = await _aggregateTableService.GetAggregateTablesAsync(id);
		foreach (Folder item in folderChildren)
		{
			DataSetNode dataSetNode = new DataSetNode
			{
				Id = item.Id.ToString(),
				Name = item.Name,
				IsFolder = true
			};
			node.Children.Add(dataSetNode);
			await BuildTreeAsync(dataSetNode);
		}
		foreach (FilingTable item2 in filingTableChildren)
		{
			DataSetNode dataSetNode2 = new DataSetNode
			{
				Id = item2.Id.ToString(),
				Name = item2.Name,
				IsFolder = false
			};
			node.Children.Add(dataSetNode2);
			dataSetNode2.Operations.Add(TableOperationType.Select);
			dataSetNode2.Operations.Add(TableOperationType.Export);
			if (item2.TableType == FilingTableTypes.Business)
			{
				dataSetNode2.Operations.Add(TableOperationType.Insert);
				dataSetNode2.Operations.Add(TableOperationType.Update);
				dataSetNode2.Operations.Add(TableOperationType.Delete);
				dataSetNode2.Operations.Add(TableOperationType.Import);
			}
		}
		foreach (AggregateTable item3 in aggregateTablesChildren)
		{
			DataSetNode dataSetNode3 = new DataSetNode
			{
				Id = item3.Id.ToString(),
				Name = item3.Name,
				IsFolder = false
			};
			node.Children.Add(dataSetNode3);
			dataSetNode3.Operations.Add(TableOperationType.Select);
			dataSetNode3.Operations.Add(TableOperationType.Export);
		}
	}

	private async Task<IEnumerable<DataFieldDto>> GetFilingTableFields(FilingTable filingTable)
	{
		List<FilingTableField> list = (await _filingTableService.GetFilingTableFieldsAsync(filingTable.Id, queryHeader: true)).OrderBy((FilingTableField o) => o.Sort).ToList();
		List<DataFieldDto> list2 = new List<DataFieldDto>();
		foreach (FilingTableField item2 in list)
		{
			DataFieldDto item = new DataFieldDto
			{
				Id = item2.Id,
				Name = item2.FieldName,
				FieldType = item2.FieldType,
				IsSystemField = (item2.Sort <= 0 && filingTable.TableType == FilingTableTypes.Normal)
			};
			list2.Add(item);
		}
		return list2;
	}

	private async Task<IEnumerable<DataFieldDto>> GetAggregateTableFields(AggregateTable aggregateTable)
	{
		List<AggregateTableField> list = (await _aggregateTableService.GetAggregateTableFieldsAsync(aggregateTable.Id, queryHeader: true)).OrderBy((AggregateTableField o) => o.Order).ToList();
		List<DataFieldDto> list2 = new List<DataFieldDto>();
		foreach (AggregateTableField item2 in list)
		{
			DataFieldDto item = new DataFieldDto
			{
				Id = item2.Id,
				Name = item2.FieldName,
				FieldType = item2.FieldType,
				IsSystemField = (item2.Sort <= 0)
			};
			list2.Add(item);
		}
		return list2;
	}

	private Query MergetRequest(Query query, GetDataRequest request, MigratorTypeInfo info, ReplyNameModes replyNameMode = ReplyNameModes.ReplaceId, bool noSelect = false, IEnumerable<string>? onlyMeasure = null, bool hasTimestamp = true)
	{
		MultipleQueryMetadata multipleQueryMetadata = new MultipleQueryMetadata();
		DefaultMetadataVisitor<DefaultQueryContext> metadataVisitor = _dbHelper.RuntimeConfig.GetCurrentProvider().GetMetadataVisitor(query);
		IMethodWrapper methodWrapper = _dbHelper.RuntimeConfig.GetCurrentProvider().GetMethodWrapper();
		request.AddQuery(multipleQueryMetadata, info, methodWrapper, _dbHelper.AggregationQueryConditionConverter, replyNameMode, notSelect: false, noSelect, onlyMeasure, hasTimestamp);
		metadataVisitor.Visit(multipleQueryMetadata, metadataVisitor.CreateContext(multipleQueryMetadata));
		return query;
	}

	public async Task<KeyValuePair<string, object>> QueryMergeItemAsync(string dataSetId, string name, string? alias, DimensionConfig[] configs, AggregationMode mode, MigratorTypeInfo info, DbConnection connection, List<GetDataRequestFilters>? filters, List<double> qcs, List<IQueryTranslateResult> results, MultipleMergeTypes multipleMergeType, string? whereJson)
	{
		Query query = new Query(dataSetId);
		query = MergetRequest(query, new GetDataRequest
		{
			DataSetId = dataSetId,
			Filters = filters,
			Dimensions = configs,
			Measures = new List<SaveDataConfigMeasure>
			{
				new SaveDataConfigMeasure
				{
					FieldName = name,
					ReplaceId = "tmp",
					Mode = mode
				}
			},
			WhereJson = whereJson
		}, info);
		Query query2 = new Query().FromRaw($"({_dbHelper.Compiler.Compile(query)}) AS tmpdb").SelectRaw(GetMergeMethod(multipleMergeType) + "(tmp)");
		string text = _dbHelper.Compiler.Compile(query2).ToString();
		ValueStopwatch valueStopwatch = ValueStopwatch.StartNew();
		using DbCommand dbCommand = connection.CreateCommand();
		dbCommand.CommandText = text;
		qcs.Add(valueStopwatch.GetElapsedTime().TotalMilliseconds);
		results.Add(new QueryTranslateResult(text));
		return new KeyValuePair<string, object>(name, dbCommand.ExecuteScalar());
	}

	public Task<KeyValuePair<string, object>> QueryMergeItemAsync(string dataSetId, string name, string? alias, DimensionConfig[] configs, AggregationMode mode, MigratorTypeInfo info, DbConnection connection, List<GetDataRequestFilters>? filters, WebQueryMulityResult result, MultipleMergeTypes multipleMergeType, string? whereJson)
	{
		return QueryMergeItemAsync(dataSetId, name, alias, configs, mode, info, connection, filters, result.QCs, result.TranslateResults, multipleMergeType, whereJson);
	}

	private string GetMergeMethod(MultipleMergeTypes multipleMergeType)
	{
		return multipleMergeType switch
		{
			MultipleMergeTypes.Sum => "SUM", 
			MultipleMergeTypes.Avg => "AVG", 
			MultipleMergeTypes.Max => "MAX", 
			MultipleMergeTypes.Min => "MIN", 
			_ => throw new NotSupportedException(multipleMergeType.ToString()), 
		};
	}

	private static async Task<Query> GetQueryAsync(GetDataRequest request, DBHelper dbHelper)
	{
		request.UpdateRange(ignoreTimestamp: true);
		Query query = new Query(request.DataSetId);
		return await dbHelper.GetQueryAsync(query, request);
	}

	public async Task<WebQueryMulityResult> QueryMulityAsync(MultipleQueryRequest multipleQuery)
	{
		multipleQuery.Prepare();
		if (multipleQuery.Selects.FirstOrDefault((SelectRequest x) => x.ForeignKeys == null) == null)
		{
			return new WebQueryMulityResult
			{
				Type = QueryMulityResultTypes.NoMainDataSet
			};
		}
		Dictionary<string, MigratorTypeInfo> migTypes = new Dictionary<string, MigratorTypeInfo>();
		Dictionary<string, string> replMap = new Dictionary<string, string>();
		WebQueryMulityResult webQueryMulityResult = await InitMigratorTypesAsync(multipleQuery.Selects.Select((SelectRequest x) => x.DataSetId).Distinct(), migTypes, replMap);
		if (webQueryMulityResult != null)
		{
			return webQueryMulityResult;
		}
		HashSet<string> hashSet = multipleQuery.ReplaceNames(replMap);
		hashSet.Remove("_id");
		hashSet.Remove("记录时间");
		hashSet.Remove("数据ID");
		hashSet.Remove("更新时间");
		if (hashSet.Count != 0)
		{
			return new WebQueryMulityResult
			{
				Type = QueryMulityResultTypes.FieldNotFound,
				NotFoundFields = hashSet
			};
		}
		IMethodWrapper methodWrapper = _dbHelper.RuntimeConfig.CurrentIntangible.Get<IMethodWrapper, int>(0);
		WebQueryMulityResult ret = new WebQueryMulityResult
		{
			QCs = new List<double>(),
			TranslateResults = new List<IQueryTranslateResult>(),
			Data = new List<WebQueryMulityResultItem>(),
			PageIndex = multipleQuery.PageIndex.GetValueOrDefault(),
			PageSize = multipleQuery.PageSize.GetValueOrDefault()
		};
		using (DbConnection dbc = await _dbHelper.GetDbConnectionAsync())
		{
			Dictionary<string, Dictionary<string, object>> mergeResult = (ret.MergeResults = new Dictionary<string, Dictionary<string, object>>());
			bool flag = !multipleQuery.PageSize.HasValue || !multipleQuery.PageIndex.HasValue;
			int? limit = (flag ? ((int?)null) : multipleQuery.PageSize);
			int? skip = (flag ? ((int?)null) : ((multipleQuery.PageIndex - 1) * multipleQuery.PageSize.GetValueOrDefault()));
			MainResult mainResult = null;
			foreach (SelectRequest item in multipleQuery.Selects.OrderBy((SelectRequest x) => (x.ForeignKeys != null) ? 1 : 0))
			{
				SelectRequest subJoin = ((item.ForeignKeys == null) ? null : item);
				List<WebQueryMulityResultItem> subItem = new List<WebQueryMulityResultItem>();
				ValueStopwatch vs = ValueStopwatch.StartNew();
				MigratorTypeInfo mainTypeFetcher = migTypes[(item.ForeignKeys == null || item.ForeignKeys.Count == 0) ? item.DataSetId : item.ForeignKeys[0].SourceDataSetId];
				if (subJoin == null)
				{
					await QueryTotalAsync(item, multipleQuery, methodWrapper, mainTypeFetcher, dbc, multipleQuery.Filters, ret, migTypes, multipleQuery.Limit, multipleQuery.WhereJson);
					if (ret.PageSize != 0)
					{
						ret.PageCount = (int)Math.Ceiling((double)ret.Total / (double)ret.PageSize);
					}
				}
				foreach (string fi in item.Fields)
				{
					MultipleQueryField multipleQueryField = multipleQuery.FieldList.FirstOrDefault((MultipleQueryField x) => x.Name == fi);
					if (multipleQueryField != null && multipleQueryField.MergeType != MultipleMergeTypes.None)
					{
						KeyValuePair<string, object> keyValuePair = await QueryMergeItemAsync(item.DataSetId, fi, item.Alias, new DimensionConfig[0], AggregationMode.None, mainTypeFetcher, dbc, multipleQuery.Filters, ret, multipleQueryField.MergeType, multipleQuery.WhereJson);
						if (mergeResult.TryGetValue(item.DataSetId, out Dictionary<string, object> value))
						{
							value[keyValuePair.Key] = keyValuePair.Value;
							continue;
						}
						mergeResult[item.DataSetId] = new Dictionary<string, object> { [keyValuePair.Key] = keyValuePair.Value };
					}
				}
				IQueryTranslateResult item2 = await QueryJoinAsync(item, multipleQuery, methodWrapper, mainTypeFetcher, dbc, subItem, multipleQuery.Filters, migTypes, mainResult, limit, skip, multipleQuery.WhereJson);
				ret.QCs.Add(vs.GetElapsedTime().TotalMilliseconds);
				if (subJoin == null)
				{
					mainResult = new MainResult
					{
						Datas = subItem
					};
				}
				if (item.ForeignKeys == null)
				{
					ret.Data = subItem;
				}
				else
				{
					foreach (WebQueryMulityResultItem fk in subItem)
					{
						IEnumerable<WebQueryMulityResultItem> source = ret.Data.AsEnumerable();
						foreach (ForeginKeyRequest xq in item.ForeignKeys)
						{
							source = source.Where((WebQueryMulityResultItem x) => object.Equals(x[xq.SourceAlias], fk[xq.DestAlias]));
						}
						foreach (WebQueryMulityResultItem item3 in source.ToList())
						{
							if (!item3.Subs.TryGetValue(item.DataSetId, out QueryMulityResultItem value2))
							{
								value2 = new QueryMulityResultItem();
								item3.Subs.Add(item.DataSetId, value2);
							}
							value2.Add(fk);
						}
					}
				}
				ret.TranslateResults.Add(item2);
			}
		}
		return ret;
	}

	private async Task QueryTotalAsync(SelectRequest request, MultipleQueryRequest mrequest, IMethodWrapper methodWrapper, MigratorTypeInfo info, DbConnection connection, List<GetDataRequestFilters>? filters, WebQueryMulityResult result, Dictionary<string, MigratorTypeInfo> migTypes, int? limit, string? whereJson)
	{
		Query query = new Query().FromRaw(methodWrapper.Quto(request.DataSetId) + " AS " + methodWrapper.Quto(request.Alias)).SelectRaw("1 AS tmpcol");
		ExpressionReplement expressionReplement = ExpressionReplement.Create(KnowsDbCode.GetSqlType(_dbHelper.RuntimeConfig.EngineCode));
		expressionReplement.SetColumns(new ExpressionReplementItem[1]
		{
			new ExpressionReplementItem("记录时间", methodWrapper.Quto("记录时间"))
		});
		if (migTypes.TryGetValue(request.DataSetId, out MigratorTypeInfo value))
		{
			foreach (MigratorFieldInfo field in value.Fields)
			{
				string raw = methodWrapper.Quto(request.Alias) + "." + methodWrapper.Quto(field.Name);
				expressionReplement.SetColumns(new ExpressionReplementItem[1]
				{
					new ExpressionReplementItem(field.Name, raw)
				});
			}
		}
		MultipleQueryMetadata multipleQueryMetadata = new MultipleQueryMetadata();
		string text = string.Empty;
		if (!string.IsNullOrEmpty(whereJson))
		{
			whereJson = whereJson.Replace("[\"数据ID\",", "[\"_id\",");
			text = _dbHelper.AggregationQueryConditionConverter.GenerateQueryCondition(whereJson, info);
		}
		if (0 == 0 && !string.IsNullOrWhiteSpace(text))
		{
			query = query.WhereRaw(text);
		}
		if (filters != null && filters.Count != 0)
		{
			foreach (GetDataRequestFilters filter in filters)
			{
				multipleQueryMetadata.Add(filter.AsDataFilter(info.GetFieldType, methodWrapper, request.Alias));
			}
		}
		DefaultMetadataVisitor<DefaultQueryContext> metadataVisitor = _dbHelper.RuntimeConfig.GetCurrentProvider().GetMetadataVisitor(query);
		metadataVisitor.Visit(multipleQueryMetadata, metadataVisitor.CreateContext(multipleQueryMetadata));
		if (limit.HasValue)
		{
			query = query.Limit(limit.Value);
		}
		string text2 = _dbHelper.Compiler.Compile(query).ToString();
		string sql = "SELECT COUNT(*) FROM (" + text2 + ") AS tmp;";
		ValueStopwatch sw = ValueStopwatch.StartNew();
		result.Total = await connection.QueryFirstAsync<int>(sql);
		result.QCs.Add(sw.GetElapsedTime().TotalMilliseconds);
		result.TranslateResults.Add(new QueryTranslateResult(sql));
	}

	private async Task<WebQueryMulityResult?> InitMigratorTypesAsync(IEnumerable<string> dataSetIds, Dictionary<string, MigratorTypeInfo> migTypes, Dictionary<string, string> replMap)
	{
		foreach (string item in dataSetIds)
		{
			MigratorTypeInfo migratorTypeInfo = await _dbHelper.FillingTableConversion.GetMigratorTypeAsync(item);
			if (migratorTypeInfo == null)
			{
				return new WebQueryMulityResult
				{
					Type = QueryMulityResultTypes.NoDataSet,
					NoDataSetId = item
				};
			}
			foreach (KeyValuePair<string, string> item2 in migratorTypeInfo.IdNameMap)
			{
				replMap[item2.Key] = item2.Value;
			}
			migTypes[item] = migratorTypeInfo;
		}
		return null;
	}

	private async Task<IQueryTranslateResult?> QueryJoinAsync(SelectRequest request, MultipleQueryRequest mrequest, IMethodWrapper methodWrapper, MigratorTypeInfo info, DbConnection connection, List<WebQueryMulityResultItem> itm, List<GetDataRequestFilters>? filters, Dictionary<string, MigratorTypeInfo> migTypes, MainResult? mainResult, int? limit, int? skip, string? whereJson)
	{
		if (request.Fields == null || request.Fields.Count == 0 || request.Fields.All((string x) => string.IsNullOrWhiteSpace(x)))
		{
			return null;
		}
		Query query = new Query().FromRaw(methodWrapper.Quto(request.DataSetId) + " AS " + methodWrapper.Quto(request.Alias));
		string text = string.Empty;
		if (!string.IsNullOrEmpty(whereJson))
		{
			whereJson = whereJson.Replace("[\"数据ID\",", "[\"_id\",");
			text = _dbHelper.AggregationQueryConditionConverter.GenerateQueryCondition(whereJson, info);
		}
		bool flag = request.ForeignKeys != null && request.ForeignKeys.Count != 0;
		if (flag && mainResult.Datas.Count == 0)
		{
			return null;
		}
		if (!flag && !string.IsNullOrWhiteSpace(text))
		{
			query = query.WhereRaw(text);
		}
		if (!flag)
		{
			if (skip.HasValue)
			{
				query.Skip(skip.Value);
			}
			if (limit.HasValue)
			{
				int num = limit.Value;
				if (mrequest.Limit.HasValue)
				{
					num = Math.Min(num, mrequest.Limit.Value);
				}
				query.Limit(num);
			}
		}
		string text2 = request.SelectString(methodWrapper);
		ExpressionReplement expressionReplement = ExpressionReplement.Create(KnowsDbCode.GetSqlType(_dbHelper.RuntimeConfig.EngineCode));
		expressionReplement.SetColumns(new ExpressionReplementItem[1]
		{
			new ExpressionReplementItem("记录时间", methodWrapper.Quto("记录时间"))
		});
		if (migTypes.TryGetValue(request.DataSetId, out MigratorTypeInfo value))
		{
			foreach (MigratorFieldInfo field in value.Fields)
			{
				string text3 = methodWrapper.Quto(request.Alias) + "." + methodWrapper.Quto(field.Name);
				if (expressionReplement.TranslationMethods.FunctionMapper.SqlType == SqlType.SqlServer)
				{
					text3 = expressionReplement.FunctionMapper.Cast(text3, DbType.String);
				}
				expressionReplement.SetColumns(new ExpressionReplementItem[1]
				{
					new ExpressionReplementItem(field.Name, text3)
				});
			}
		}
		SqlResult value2 = _dbHelper.Compiler.Compile(query);
		Query query2 = new Query().FromRaw($"({value2}) AS {methodWrapper.Quto(request.Alias)}");
		if (flag)
		{
			string joinDataSetId = request.ForeignKeys[0].SourceDataSetId;
			SelectRequest selectRequest = mrequest.Selects.First((SelectRequest x) => x.DataSetId == joinDataSetId);
			ExpressionReplement expressionReplement2 = ExpressionReplement.Create(KnowsDbCode.GetSqlType(_dbHelper.RuntimeConfig.EngineCode));
			expressionReplement2.SetColumns(new ExpressionReplementItem[1]
			{
				new ExpressionReplementItem("记录时间", methodWrapper.Quto("记录时间"))
			});
			if (migTypes.TryGetValue(request.DataSetId, out value))
			{
				foreach (MigratorFieldInfo field2 in value.Fields)
				{
					string text4 = methodWrapper.Quto(request.Alias) + "." + methodWrapper.Quto(field2.Name);
					if (expressionReplement2.TranslationMethods.FunctionMapper.SqlType == SqlType.SqlServer)
					{
						text4 = expressionReplement2.FunctionMapper.Cast(text4, DbType.String);
					}
					expressionReplement2.SetColumns(new ExpressionReplementItem[1]
					{
						new ExpressionReplementItem(field2.Name, text4)
					});
				}
			}
			ExpressionReplement expressionReplement3 = ExpressionReplement.Create(KnowsDbCode.GetSqlType(_dbHelper.RuntimeConfig.EngineCode));
			expressionReplement3.SetColumns(new ExpressionReplementItem[1]
			{
				new ExpressionReplementItem("记录时间", methodWrapper.Quto("记录时间"))
			});
			if (migTypes.TryGetValue(joinDataSetId, out MigratorTypeInfo value3))
			{
				foreach (MigratorFieldInfo field3 in value3.Fields)
				{
					string text5 = methodWrapper.Quto(selectRequest.Alias) + "." + methodWrapper.Quto(field3.Name);
					if (expressionReplement3.TranslationMethods.FunctionMapper.SqlType == SqlType.SqlServer)
					{
						text5 = expressionReplement3.FunctionMapper.Cast(text5, DbType.String);
					}
					expressionReplement3.SetColumns(new ExpressionReplementItem[1]
					{
						new ExpressionReplementItem(field3.Name, text5)
					});
				}
			}
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			foreach (ForeginKeyRequest foreignKey in request.ForeignKeys)
			{
				_ = string.Empty;
				string text6;
				if (!string.IsNullOrEmpty(foreignKey.DestinationFieldFunc))
				{
					try
					{
						text6 = expressionReplement.Interpreter.Eval(foreignKey.DestinationFieldFunc)?.ToString();
					}
					catch (Exception)
					{
						text6 = foreignKey.DestinationFieldFunc;
					}
				}
				else
				{
					text6 = methodWrapper.Quto(request.Alias) + "." + methodWrapper.Quto(foreignKey.DestinationField);
				}
				list.Add(text6);
				request.Fields.Add(foreignKey.DestAlias);
				request.AliasFields.Add(foreignKey.DestAlias);
				list2.Add(text6 + " AS " + foreignKey.DestAlias);
			}
			List<string> list3 = new List<string>();
			foreach (WebQueryMulityResultItem data in mainResult.Datas)
			{
				List<string> list4 = new List<string>();
				for (int num2 = 0; num2 < request.ForeignKeys.Count; num2++)
				{
					ForeginKeyRequest foreginKeyRequest = request.ForeignKeys[num2];
					string text7 = list[num2].ToString();
					list4.Add(text7 + "=" + methodWrapper.WrapValue(data[foreginKeyRequest.SourceAlias]));
				}
				list3.Add("(" + string.Join(" AND ", list4) + ")");
			}
			string value4 = string.Join(" OR ", list3);
			if (list3.Count == 0)
			{
				value4 = "1=1";
			}
			string text8 = $"\r\nSELECT\r\n  {text2},{string.Join(",", list2)}\r\nFROM\r\n  (\r\n    SELECT\r\n      *,\r\n      row_number() over (partition by {string.Join(",", list)}{((expressionReplement.FunctionMapper.SqlType == SqlType.SqlServer) ? " ORDER BY _id" : string.Empty)}) as rn\r\n    FROM\r\n      {methodWrapper.Quto(request.DataSetId)} AS {methodWrapper.Quto(request.Alias)}\r\n    where {value4}\r\n  ) AS {methodWrapper.Quto(request.Alias)}\r\nWHERE rn<={mrequest.SubLimit}\r\n";
			QueryExecuteContext queryExecuteContext = new QueryExecuteContext();
			queryExecuteContext.SetDataConverter(new SubTableItemConverter(request, itm, info, KnowsDbCode.IsSqlite(_dbHelper.RuntimeConfig.EngineCode)));
			IQueryResult queryResult = await new KataSQLQueryExecuter(connection, _dbHelper.Compiler, _logger).ExecuteAsync(new Query().FromRaw("(" + text8 + ") AS __tmptmp"), queryExecuteContext);
			queryResult.Dispose();
			return queryResult.TranslateResult;
		}
		List<string> list5 = new List<string> { text2 };
		if (mrequest.FieldRelaction != null && mrequest.FieldRelaction.Count != 0)
		{
			foreach (SelectRequest select in mrequest.Selects)
			{
				if (select.ForeignKeys == null)
				{
					continue;
				}
				foreach (ForeginKeyRequest foreignKey2 in select.ForeignKeys)
				{
					_ = string.Empty;
					string text9;
					if (!string.IsNullOrEmpty(foreignKey2.SourceFieldFunc))
					{
						try
						{
							text9 = expressionReplement.Interpreter.Eval(foreignKey2.SourceFieldFunc)?.ToString();
						}
						catch (Exception)
						{
							text9 = foreignKey2.SourceFieldFunc;
						}
					}
					else
					{
						text9 = methodWrapper.Quto(request.Alias) + "." + methodWrapper.Quto(foreignKey2.SourceField);
					}
					request.Fields.Add(foreignKey2.SourceAlias);
					request.AliasFields.Add(foreignKey2.SourceAlias);
					list5.Add(text9 + " as " + foreignKey2.SourceAlias);
				}
			}
		}
		query2 = query2.SelectRaw(string.Join(",", list5));
		MultipleQueryMetadata multipleQueryMetadata = new MultipleQueryMetadata();
		if (filters != null && filters.Count != 0)
		{
			foreach (GetDataRequestFilters filter in filters)
			{
				multipleQueryMetadata.Add(filter.AsDataFilter(info.GetFieldType, methodWrapper, request.Alias));
			}
		}
		DefaultMetadataVisitor<DefaultQueryContext> metadataVisitor = _dbHelper.RuntimeConfig.GetCurrentProvider().GetMetadataVisitor(query);
		metadataVisitor.Visit(multipleQueryMetadata, metadataVisitor.CreateContext(multipleQueryMetadata));
		if (mrequest.SubLimit.HasValue)
		{
			query2 = query2.Limit(mrequest.SubLimit.Value);
		}
		QueryExecuteContext queryExecuteContext2 = new QueryExecuteContext();
		queryExecuteContext2.SetDataConverter(new SubTableItemConverter(request, itm, info, KnowsDbCode.IsSqlite(_dbHelper.RuntimeConfig.EngineCode)));
		IQueryResult queryResult2 = await new KataSQLQueryExecuter(connection, _dbHelper.Compiler, _logger).ExecuteAsync(query2, queryExecuteContext2);
		queryResult2.Dispose();
		return queryResult2.TranslateResult;
	}
}
