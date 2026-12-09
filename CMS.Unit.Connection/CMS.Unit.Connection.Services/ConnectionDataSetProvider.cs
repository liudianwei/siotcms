using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using CMS.ConfigDb;
using CMS.DataPersistence;
using CMS.DataPersistence.Data;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Unit.Connection.Abstractions;
using CMS.Unit.Connection.Models;
using CMS.Unit.Connection.Models.Dtos.Commons;
using CMS.Unit.Connection.Models.Dtos.DBConnections;
using CMS.Unit.Connection.Models.Dtos.DiagramQueries;
using CMS.Unit.Connection.Models.Entities;
using CMS.Unit.Connection.Models.Enums;
using CMS.Unit.Connection.Models.Enums.DiagramQueries;
using CMS.Unit.Data.Abstractions.DataSetProviders;
using CMS.Unit.Data.DataSetProviders;
using CMS.Unit.Data.Models.DataSetProviders;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Connection.Services;

public class ConnectionDataSetProvider : IDataSetProvider
{
	private readonly ITableOperationService _tableOperationService;

	private readonly ConfigDbContext _configDbContext;

	private readonly IDataRuntimeConfig _dataRuntimeConfig;

	public string Key => "connection";

	public string Name => "互联管理";

	public int Order { get; set; } = -2147483548;

	public bool IsSupportEventActions => true;

	public IEnumerable<ProviderOperationType> Operations => new ProviderOperationType[3]
	{
		ProviderOperationType.DiagramQuery,
		ProviderOperationType.Report,
		ProviderOperationType.EventAction
	};

	public ConnectionDataSetProvider(ITableOperationService tableOperationService, ConfigDbContext configDbContext, IDataRuntimeConfig dataRuntimeConfig)
	{
		_tableOperationService = tableOperationService;
		_configDbContext = configDbContext;
		_dataRuntimeConfig = dataRuntimeConfig;
	}

	public async Task<IEnumerable<DataSetNode>> GetDataTableTreeAsync()
	{
		List<ConnectionItem> connectionItems = await _configDbContext.ConnectionItems.Where((ConnectionItem a) => (int)a.ConnectionType == 5 && (int)a.Status == 1).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		List<DBConnectionItem> list = await _configDbContext.DBConnectionItems.Where((DBConnectionItem d) => (int)d.Status == 1).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		List<DataSetNode> list2 = new List<DataSetNode>();
		foreach (ConnectionItem item in connectionItems)
		{
			DataSetNode dataSetNode = new DataSetNode
			{
				Id = item.Id.ToString(),
				Name = item.Name,
				IsFolder = true
			};
			foreach (DBConnectionItem item2 in list)
			{
				if (item2.ConnectionItemId == item.Id)
				{
					DataSetNode dataSetNode2 = new DataSetNode
					{
						Id = item2.Id.ToString(),
						Name = item2.Name,
						IsFolder = false
					};
					dataSetNode.Children.Add(dataSetNode2);
					dataSetNode2.Operations.Add(TableOperationType.Select);
					dataSetNode2.Operations.Add(TableOperationType.Export);
					if (item2.ItemType == DBConnectionItemType.DataTable)
					{
						dataSetNode2.Operations.Add(TableOperationType.Insert);
						dataSetNode2.Operations.Add(TableOperationType.Update);
						dataSetNode2.Operations.Add(TableOperationType.Delete);
					}
				}
			}
			list2.Add(dataSetNode);
		}
		return list2;
	}

	public async Task<IEnumerable<DataFieldDto>> GetDataFieldsAsync(string dataSetId)
	{
		long id = long.Parse(dataSetId);
		DBConnectionItem dBConnectionItem = await _configDbContext.DBConnectionItems.FirstOrDefaultAsync((DBConnectionItem x) => x.Id == id).ConfigureAwait(continueOnCapturedContext: false);
		if (dBConnectionItem == null)
		{
			return Array.Empty<DataFieldDto>();
		}
		return from f in JsonSerializer.Deserialize<List<DBTableField>>(dBConnectionItem.TableFields)
			select new DataFieldDto
			{
				Id = f.FieldName,
				Name = f.Alias,
				FieldType = ToFieldType(f.FieldType)
			};
	}

	public async Task<MigratorTypeInfo> GetMigratorTypeInfoAsync(GetDataRequest request)
	{
		long tableId = long.Parse(request.DataSetId);
		return await GetMigratorTypeInfo(tableId).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<IEnumerable<IDictionary<string, object?>>?> QueryOriginalAsync(string dataSetId, int limit, int skip = 0)
	{
		long tableId = long.Parse(dataSetId);
		return await _tableOperationService.QueryAsync(tableId, new List<Condition>(), new List<Sorting>(), limit).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<GetDataResultBack?> QueryDataAsync(GetDataRequest request, Action<MigratorTypeInfo, QueryExecuteContext>? action = null, ReplyNameModes replyNameMode = ReplyNameModes.ReplaceId)
	{
		DiagramQueryDto connectionRequest = ToConnectionRequestDto(request);
		MigratorTypeInfo opt = await GetMigratorTypeInfo(long.Parse(request.DataSetId)).ConfigureAwait(continueOnCapturedContext: false);
		request.ReplaceNames(opt, request.NoAggregation);
		QueryExecuteContext queryExecuteContext = new QueryExecuteContext();
		action?.Invoke(opt, queryExecuteContext);
		(IQueryResult QueryResult, long? Total) res = await ExecuteQueryAsync(connectionRequest, queryExecuteContext).ConfigureAwait(continueOnCapturedContext: false);
		Dictionary<string, Dictionary<string, object>> mergeData = await _tableOperationService.QueryMergeAsync(connectionRequest).ConfigureAwait(continueOnCapturedContext: false);
		return new GetDataResultBack
		{
			Result = res.QueryResult,
			Total = res.Total,
			MergeData = mergeData,
			KeyNameMap = opt.IdNameMap
		};
	}

	public async Task<WebQueryMulityResult> QueryMulityAsync(MultipleQueryRequest multipleQuery)
	{
		Dictionary<long, MigratorTypeInfo> migTypes = new Dictionary<long, MigratorTypeInfo>();
		Dictionary<string, string> replMap = new Dictionary<string, string>();
		WebQueryMulityResult webQueryMulityResult = await InitMigratorTypesAsync(multipleQuery.Selects.Select((SelectRequest x) => long.Parse(x.DataSetId)).Distinct(), migTypes, replMap).ConfigureAwait(continueOnCapturedContext: false);
		if (webQueryMulityResult != null)
		{
			return webQueryMulityResult;
		}
		HashSet<string> hashSet = ReplaceNames(multipleQuery, replMap);
		hashSet.Remove("_id");
		hashSet.Remove("记录时间");
		if (hashSet.Count != 0)
		{
			return new WebQueryMulityResult
			{
				Type = QueryMulityResultTypes.FieldNotFound,
				NotFoundFields = hashSet
			};
		}
		InitializeSelectAliases(multipleQuery);
		WebQueryMulityResult ret = new WebQueryMulityResult
		{
			QCs = new List<double>(),
			TranslateResults = new List<IQueryTranslateResult>(),
			Data = new List<WebQueryMulityResultItem>(),
			PageIndex = multipleQuery.PageIndex.GetValueOrDefault(),
			PageSize = multipleQuery.PageSize.GetValueOrDefault()
		};
		Dictionary<string, Dictionary<string, object>> mergeResults = new Dictionary<string, Dictionary<string, object>>();
		ret.MergeResults = mergeResults;
		bool flag = !multipleQuery.PageSize.HasValue || !multipleQuery.PageIndex.HasValue;
		int? limit = (flag ? ((int?)null) : multipleQuery.PageSize);
		int? skip = (flag ? ((int?)null) : ((multipleQuery.PageIndex - 1) * multipleQuery.PageSize.GetValueOrDefault()));
		MainResult mainResult = null;
		foreach (SelectRequest item in multipleQuery.Selects.OrderBy((SelectRequest x) => (x.ForeignKeys != null) ? 1 : 0))
		{
			long tableId = long.Parse(item.DataSetId);
			SelectRequest subJoin = ((item.ForeignKeys == null) ? null : item);
			List<WebQueryMulityResultItem> subItem = new List<WebQueryMulityResultItem>();
			ValueStopwatch vs = ValueStopwatch.StartNew();
			MigratorTypeInfo mainTypeFetcher = migTypes[(item.ForeignKeys == null || item.ForeignKeys.Count == 0) ? tableId : long.Parse(item.ForeignKeys[0].SourceDataSetId)];
			if (subJoin == null)
			{
				await QueryTotalAsync(tableId, multipleQuery.Filters, multipleQuery.WhereJson, multipleQuery.Limit, ret).ConfigureAwait(continueOnCapturedContext: false);
				if (ret.PageSize != 0)
				{
					ret.PageCount = (int)Math.Ceiling((double)ret.Total / (double)ret.PageSize);
				}
			}
			IQueryTranslateResult item2 = await QueryJoinAsync(tableId, item, multipleQuery, mainTypeFetcher, subItem, multipleQuery.Filters, migTypes, mainResult, limit, skip, multipleQuery.WhereJson, subJoin == null).ConfigureAwait(continueOnCapturedContext: false);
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
						if (!item3.Subs.TryGetValue(item.DataSetId, out QueryMulityResultItem value))
						{
							value = new QueryMulityResultItem();
							item3.Subs.Add(item.DataSetId, value);
						}
						value.Add(fk);
					}
				}
			}
			ret.TranslateResults.Add(item2);
		}
		return ret;
	}

	public async Task<QueryColumnResult?> QueryColumnAsync(string dataSetId, string fieldName, int? limit, bool distinct)
	{
		long id = long.Parse(dataSetId);
		MigratorTypeInfo opt = await GetMigratorTypeInfo(id).ConfigureAwait(continueOnCapturedContext: false);
		return (await _tableOperationService.QueryColumnAsync(id, fieldName, limit, distinct, (IDataReader reader) =>
		{
			QueryColumnResult queryColumnResult = new QueryColumnResult
			{
				DataSetId = dataSetId
			};
			queryColumnResult.Values = new List<object>();
			while (reader.Read())
			{
				object obj = reader[0];
				if (!(obj is DateTime time))
				{
					if (obj is decimal num)
					{
						decimal num2 = Math.Round(num);
						queryColumnResult.Values.Add((num2 == num) ? num2 : num);
					}
					else
					{
						queryColumnResult.Values.Add(obj);
					}
				}
				else
				{
					queryColumnResult.Values.Add(opt.FormatTime(reader.GetName(0), time));
				}
			}
			return queryColumnResult;
		}).ConfigureAwait(continueOnCapturedContext: false)) as QueryColumnResult;
	}

	public async Task<IEnumerable<IDictionary<string, string?>>> SelectAsync(GetDataRequest request)
	{
		long tableId = long.Parse(request.DataSetId);
		return (await _tableOperationService.QueryToWriteAsync(tableId, CaseConnectionCondition(request.Filters), CaseConnectionSorting(request), request.Limit.GetValueOrDefault()).ConfigureAwait(continueOnCapturedContext: false)).Select((IDictionary<string, object> x) => x.ToDictionary((KeyValuePair<string, object> y) => y.Key.ToString(), (KeyValuePair<string, object> y) => y.Value?.ToString()));
	}

	public async Task<int> InsertAsync(string dataSetId, IDictionary<string, string?> data)
	{
		long tableId = long.Parse(dataSetId);
		Dictionary<string, object> item = ((IEnumerable<KeyValuePair<string, string>>)data).ToDictionary((Func<KeyValuePair<string, string>, string>)((KeyValuePair<string, string> x) => x.Key), (Func<KeyValuePair<string, string>, object>)((KeyValuePair<string, string> x) => x.Value));
		List<IDictionary<string, object>> values = new List<IDictionary<string, object>> { item };
		return await _tableOperationService.InsertAsync(tableId, values).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<int> UpdateAsync(UpdateRequest request)
	{
		long tableId = long.Parse(request.Request.DataSetId);
		return await _tableOperationService.UpdateAsync(tableId, ((IEnumerable<KeyValuePair<string, string>>)request.Updates).ToDictionary((Func<KeyValuePair<string, string>, string>)((KeyValuePair<string, string> x) => x.Key), (Func<KeyValuePair<string, string>, object>)((KeyValuePair<string, string> x) => x.Value)), CaseConnectionCondition(request.Request.Filters)).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<int> DeleteAsync(GetDataRequest request)
	{
		long tableId = long.Parse(request.DataSetId);
		return await _tableOperationService.DeleteAsync(tableId, CaseConnectionCondition(request.Filters), CaseConnectionSorting(request), request.Limit.GetValueOrDefault()).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static CMS.Unit.DataConfig.Models.Enums.FieldType ToFieldType(string databaseType)
	{
		return databaseType switch
		{
			"bool" => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			"bit" => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			"tinyint" => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			"int" => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			"bigint" => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			"float" => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			"double" => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			"decimal" => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			"string" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"varchar" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"varchar2" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"enum" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"json" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"text" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"mediumtext" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"longtext" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"char" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"binary" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"varbinary" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"blob" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"mediumblob" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"longblob" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"date" => CMS.Unit.DataConfig.Models.Enums.FieldType.日期, 
			"time" => CMS.Unit.DataConfig.Models.Enums.FieldType.日期, 
			"datetime" => CMS.Unit.DataConfig.Models.Enums.FieldType.日期, 
			"timestamp" => CMS.Unit.DataConfig.Models.Enums.FieldType.日期, 
			"year" => CMS.Unit.DataConfig.Models.Enums.FieldType.日期, 
			"boolean" => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			"smallint" => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			"integer" => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			"real" => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			"double precision" => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			"numeric" => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			"money" => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			"character" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"character varying" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"bytea" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"interval" => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			"point" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"line" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"lseg" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"box" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"path" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"polygon" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"circle" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"cidr" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"inet" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"macaddr" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"macaddr8" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"bit varying" => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			"uuid" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"xml" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"jsonb" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"jsonpath" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"timetz" => CMS.Unit.DataConfig.Models.Enums.FieldType.日期, 
			"time with time zone" => CMS.Unit.DataConfig.Models.Enums.FieldType.日期, 
			"time without time zone" => CMS.Unit.DataConfig.Models.Enums.FieldType.日期, 
			"time_stamp" => CMS.Unit.DataConfig.Models.Enums.FieldType.日期, 
			"timestamp with time zone" => CMS.Unit.DataConfig.Models.Enums.FieldType.日期, 
			"timestamp without time zone" => CMS.Unit.DataConfig.Models.Enums.FieldType.日期, 
			"timestamptz" => CMS.Unit.DataConfig.Models.Enums.FieldType.日期, 
			"datetime2" => CMS.Unit.DataConfig.Models.Enums.FieldType.日期, 
			"datetimeoffset" => CMS.Unit.DataConfig.Models.Enums.FieldType.日期, 
			"smalldatetime" => CMS.Unit.DataConfig.Models.Enums.FieldType.日期, 
			"smallmoney" => CMS.Unit.DataConfig.Models.Enums.FieldType.数值, 
			"nchar" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"ntext" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"nvarchar" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"image" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"hierarchyid" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"geography" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"geometry" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"sql_variant" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			"uniqueidentifier" => CMS.Unit.DataConfig.Models.Enums.FieldType.文本, 
			_ => CMS.Unit.DataConfig.Models.Enums.FieldType.Unknow, 
		};
	}

	private async Task<MigratorTypeInfo> GetMigratorTypeInfo(long tableId)
	{
		return new MigratorTypeInfo((await _tableOperationService.GetFieldsAsync(tableId).ConfigureAwait(continueOnCapturedContext: false)).Select((DataTableFieldDto o) => new MigratorFieldInfo(o.Id, o.FieldName, (CMS.Unit.DataConfig.Models.Enums.FieldType)o.FieldType, HandleType.Unknow)).ToList());
	}

	private async Task<WebQueryMulityResult?> InitMigratorTypesAsync(IEnumerable<long> dataSetIds, Dictionary<long, MigratorTypeInfo> migTypes, Dictionary<string, string> replMap)
	{
		foreach (long item in dataSetIds)
		{
			MigratorTypeInfo migratorTypeInfo = await GetMigratorTypeInfo(item).ConfigureAwait(continueOnCapturedContext: false);
			if (migratorTypeInfo == null)
			{
				return new WebQueryMulityResult
				{
					Type = QueryMulityResultTypes.NoDataSet,
					NoDataSetId = item.ToString()
				};
			}
			foreach (KeyValuePair<string, string> item2 in migratorTypeInfo.IdNameMap)
			{
				replMap[$"{item}_{item2.Key}"] = item2.Value;
			}
			migTypes[item] = migratorTypeInfo;
		}
		return null;
	}

	private async Task QueryTotalAsync(long tableId, List<GetDataRequestFilters>? filters, string? whereJson, int? limit, WebQueryMulityResult result)
	{
		DiagramQueryDto diagramQueryDto = new DiagramQueryDto
		{
			DataSetId = tableId,
			Limit = limit,
			WhereJson = whereJson
		};
		if (filters != null && filters.Count != 0)
		{
			diagramQueryDto.Filters = ToFilters(filters);
		}
		else
		{
			diagramQueryDto.Filters = new List<FilterDto>();
		}
		result.Total = (int)(await _tableOperationService.QueryCountAsync(diagramQueryDto).ConfigureAwait(continueOnCapturedContext: false));
	}

	private async Task<IQueryTranslateResult?> QueryJoinAsync(long tableId, SelectRequest request, MultipleQueryRequest mrequest, MigratorTypeInfo info, List<WebQueryMulityResultItem> itm, List<GetDataRequestFilters>? filters, Dictionary<long, MigratorTypeInfo> migTypes, MainResult? mainResult, int? limit, int? skip, string? whereJson, bool main)
	{
		ReportQueryDto reportQueryDto = new ReportQueryDto
		{
			DataSetId = tableId,
			DataSetAlias = request.Alias,
			Limit = limit,
			SubLimit = mrequest.SubLimit,
			Skip = skip,
			WhereJson = whereJson
		};
		reportQueryDto.Filters = ToFilters(filters);
		reportQueryDto.Dimensions = ToDimensions(request);
		reportQueryDto.ForeignKeys = ToForeignKeys(request.ForeignKeys);
		reportQueryDto.MainResult = ToMainResult(mainResult);
		QueryExecuteContext context = new QueryExecuteContext();
		context.SetDataConverter(new SubTableItemConverter(request, itm, info, KnowsDbCode.IsSqlite(_dataRuntimeConfig.EngineCode)));
		QueryTranslateResult res = new QueryTranslateResult(string.Empty, new Dictionary<string, object>());
		Func<IDataReader, object> func = (IDataReader reader) =>
		{
			if (context.HasConverter)
			{
				IAsyncConverter<ReaderWithTranslateResult, IQueryResult> dataConverter = context.GetDataConverter<ReaderWithTranslateResult, IQueryResult>();
				if (dataConverter != null)
				{
					using (dataConverter as IDisposable)
					{
						return dataConverter.ConvertAsync(new ReaderWithTranslateResult(reader, res)).GetAwaiter().GetResult();
					}
				}
			}
			return (object)null;
		};
		if (main)
		{
			List<ForeignKeyDto> list = (reportQueryDto.ForeignKeys = new List<ForeignKeyDto>());
			foreach (SelectRequest select in mrequest.Selects)
			{
				list.AddRange(ToForeignKeys(select.ForeignKeys));
				if (select.ForeignKeys == null || select.ForeignKeys.Count <= 0)
				{
					continue;
				}
				foreach (ForeginKeyRequest foreignKey in select.ForeignKeys)
				{
					request.Fields.Add(foreignKey.SourceAlias);
					request.AliasFields.Add(foreignKey.SourceAlias);
				}
			}
			object obj = await _tableOperationService.QueryReportMainAsync(reportQueryDto, func).ConfigureAwait(continueOnCapturedContext: false);
			if (obj != null)
			{
				IQueryResult obj2 = obj as IQueryResult;
				obj2.Dispose();
				return obj2.TranslateResult;
			}
			throw new InvalidOperationException("Must has converter");
		}
		if (request.ForeignKeys.Count > 0)
		{
			long joinDataSetId = long.Parse(request.ForeignKeys[0].SourceDataSetId);
			SelectRequest selectRequest = mrequest.Selects.First((SelectRequest x) => x.DataSetId == joinDataSetId.ToString());
			reportQueryDto.MainAlias = selectRequest.Alias;
			foreach (ForeginKeyRequest foreignKey2 in request.ForeignKeys)
			{
				request.Fields.Add(foreignKey2.DestAlias);
				request.AliasFields.Add(foreignKey2.DestAlias);
			}
		}
		object obj3 = await _tableOperationService.QueryReportSubAsync(reportQueryDto, func).ConfigureAwait(continueOnCapturedContext: false);
		if (obj3 != null)
		{
			IQueryResult obj4 = obj3 as IQueryResult;
			obj4.Dispose();
			return obj4.TranslateResult;
		}
		throw new InvalidOperationException("Must has converter");
	}

	private static HashSet<string> ReplaceNames(MultipleQueryRequest request, Dictionary<string, string> idNameMap)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (SelectRequest select in request.Selects)
		{
			for (int i = 0; i < select.Fields.Count; i++)
			{
				string text = select.Fields[i];
				string key = select.DataSetId + "_" + text;
				if (idNameMap.TryGetValue(key, out string value))
				{
					select.Fields[i] = value;
				}
				else if (!request.FuncStrings.Contains(text) && !string.IsNullOrWhiteSpace(text))
				{
					hashSet.Add(text);
				}
			}
			if (select.ForeignKeys == null)
			{
				continue;
			}
			for (int j = 0; j < select.ForeignKeys.Count; j++)
			{
				ForeginKeyRequest foreginKeyRequest = select.ForeignKeys[j];
				string key2 = select.DataSetId + "_" + foreginKeyRequest.SourceField;
				if (idNameMap.TryGetValue(key2, out string value2))
				{
					foreginKeyRequest.SourceField = value2;
				}
				else if (string.IsNullOrEmpty(foreginKeyRequest.SourceFieldFunc))
				{
					hashSet.Add(foreginKeyRequest.SourceField);
				}
				string key3 = foreginKeyRequest.SourceDataSetId + "_" + foreginKeyRequest.DestinationField;
				if (idNameMap.TryGetValue(key3, out string value3))
				{
					foreginKeyRequest.DestinationField = value3;
				}
				else if (string.IsNullOrEmpty(foreginKeyRequest.SourceFieldFunc))
				{
					hashSet.Add(foreginKeyRequest.DestinationField);
				}
			}
		}
		ReplaceFilter(long.Parse(request.Selects[0].DataSetId), idNameMap, request.Filters, hashSet);
		return hashSet;
	}

	private static void ReplaceFilter(long tableId, Dictionary<string, string> idNameMap, List<GetDataRequestFilters> filters, HashSet<string> notFoundSet = null)
	{
		if (filters == null)
		{
			return;
		}
		foreach (GetDataRequestFilters filter in filters)
		{
			string key = $"{tableId}_{filter.FieldName}";
			if (idNameMap.TryGetValue(key, out string value))
			{
				filter.FieldName = value;
			}
			else
			{
				notFoundSet?.Add(filter.FieldName);
			}
			if (filter.InnerFilters != null)
			{
				ReplaceFilter(tableId, idNameMap, filter.InnerFilters);
			}
		}
	}

	private static DiagramQueryDto ToConnectionRequestDto(GetDataRequest request)
	{
		return new DiagramQueryDto
		{
			DataSetId = long.Parse(request.DataSetId),
			Limit = request.Limit,
			PageIndex = request.PageIndex,
			PageSize = request.PageSize,
			Total = request.Total,
			WhereJson = request.WhereJson,
			NoAggregation = request.NoAggregation,
			NoDimensions = request.NoDimensions,
			Dimensions = ToDimensions(request.Dimensions),
			Measures = ToMeasures(request.Measures),
			Filters = ToFilters(request.Filters),
			Sorts = ToSorts(request.SortFields)
		};
	}

	private static List<DimensionDto> ToDimensions(DimensionConfig[] dimensions)
	{
		List<DimensionDto> list = new List<DimensionDto>();
		foreach (DimensionConfig dimensionConfig in dimensions)
		{
			DimensionDto item = new DimensionDto
			{
				Id = dimensionConfig.Id,
				FieldName = dimensionConfig.FieldName,
				AliasName = dimensionConfig.AliasName,
				Sort = (SortType)dimensionConfig.Sort,
				TimeFormat = dimensionConfig.TimeFormat,
				ReplaceId = dimensionConfig.ReplaceId
			};
			list.Add(item);
		}
		return list;
	}

	private static List<DimensionDto> ToDimensions(SelectRequest request)
	{
		List<DimensionDto> list = new List<DimensionDto>();
		for (int i = 0; i < request.Fields.Count; i++)
		{
			DimensionDto item = new DimensionDto
			{
				FieldName = request.Fields[i],
				AliasName = request.AliasFields[i]
			};
			list.Add(item);
		}
		return list;
	}

	private static List<MeasureDto> ToMeasures(List<SaveDataConfigMeasure> measures)
	{
		List<MeasureDto> list = new List<MeasureDto>();
		foreach (SaveDataConfigMeasure measure in measures)
		{
			MeasureDto item = new MeasureDto
			{
				Id = measure.Id,
				FieldName = measure.FieldName,
				AliasName = measure.AliasName,
				Sort = (SortType)measure.Sort,
				DataFormat = (DataFormat)measure.DataFormat,
				Mode = (CMS.Unit.Connection.Models.Enums.DiagramQueries.AggregationMode)measure.Mode,
				MergeType = (MergeType)measure.MergeType,
				ReplaceId = measure.ReplaceId
			};
			list.Add(item);
		}
		return list;
	}

	private static List<FilterDto> ToFilters(List<GetDataRequestFilters>? filters)
	{
		List<FilterDto> list = new List<FilterDto>();
		if (filters == null || filters.Count == 0)
		{
			return list;
		}
		foreach (GetDataRequestFilters filter in filters)
		{
			FilterDto filterDto = new FilterDto
			{
				FieldName = filter.FieldName,
				Values = filter.Values,
				Combine = (CombineType)filter.Combine
			};
			FilterDto filterDto2 = filterDto;
			filterDto2.Control = filter.Control switch
			{
				GetDataRequestFilterControls.Equals => OperatorType.Equal, 
				GetDataRequestFilterControls.NotEquals => OperatorType.NotEqual, 
				GetDataRequestFilterControls.MaxThen => OperatorType.GreaterThan, 
				GetDataRequestFilterControls.MaxOrEqualsThen => OperatorType.GreaterThanOrEqual, 
				GetDataRequestFilterControls.MinThen => OperatorType.LessThan, 
				GetDataRequestFilterControls.MinOrEqualsThen => OperatorType.LessThanOrEqual, 
				GetDataRequestFilterControls.Like => OperatorType.Like, 
				GetDataRequestFilterControls.In => OperatorType.Between, 
				GetDataRequestFilterControls.NotIn => OperatorType.ReBetween, 
				GetDataRequestFilterControls.Between => OperatorType.Between, 
				GetDataRequestFilterControls.ReBetween => OperatorType.ReBetween, 
				_ => throw new NotSupportedException("不支持的操作符：" + filter.Control), 
			};
			list.Add(filterDto);
		}
		return list;
	}

	private static List<SortDto> ToSorts(List<SortField>? sorts)
	{
		List<SortDto> list = new List<SortDto>();
		if (sorts == null || sorts.Count == 0)
		{
			return list;
		}
		foreach (SortField sort in sorts)
		{
			SortDto item = new SortDto
			{
				FieldName = sort.FieldName,
				Sort = ((sort.Sort != Sorts.Descending) ? SortType.Ascending : SortType.AscendingDescending)
			};
			list.Add(item);
		}
		return list;
	}

	private static List<ForeignKeyDto> ToForeignKeys(List<ForeginKeyRequest>? keys)
	{
		List<ForeignKeyDto> list = new List<ForeignKeyDto>();
		if (keys == null || keys.Count == 0)
		{
			return list;
		}
		foreach (ForeginKeyRequest key in keys)
		{
			ForeignKeyDto item = new ForeignKeyDto
			{
				SourceField = key.SourceField,
				SourceAlias = key.SourceAlias,
				DestinationField = key.DestinationField,
				DestAlias = key.DestAlias,
				SourceFieldFunc = key.SourceFieldFunc,
				DestinationFieldFunc = key.DestinationFieldFunc,
				SourceDataSetId = long.Parse(key.SourceDataSetId)
			};
			list.Add(item);
		}
		return list;
	}

	private static List<Dictionary<string, object>> ToMainResult(MainResult? mainResult)
	{
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		if (mainResult == null || mainResult.Datas == null || mainResult.Datas.Count == 0)
		{
			return list;
		}
		foreach (WebQueryMulityResultItem data in mainResult.Datas)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (string key in data.Keys)
			{
				dictionary[key] = data[key];
			}
			list.Add(dictionary);
		}
		return list;
	}

	private async Task<(IQueryResult QueryResult, long? Total)> ExecuteQueryAsync(DiagramQueryDto queryDto, QueryExecuteContext context)
	{
		Dictionary<string, object> args = new Dictionary<string, object>();
		QueryTranslateResult res = new QueryTranslateResult(string.Empty, args);
		(object, long?) tuple = await _tableOperationService.ExecuteReaderAsync(queryDto, (IDataReader reader) =>
		{
			if (context.HasConverter)
			{
				IAsyncConverter<ReaderWithTranslateResult, IQueryResult> dataConverter = context.GetDataConverter<ReaderWithTranslateResult, IQueryResult>();
				if (dataConverter != null)
				{
					using (dataConverter as IDisposable)
					{
						return dataConverter.ConvertAsync(new ReaderWithTranslateResult(reader, res)).GetAwaiter().GetResult();
					}
				}
			}
			return (object)null;
		}).ConfigureAwait(continueOnCapturedContext: false);
		if (tuple.Item1 != null)
		{
			return (QueryResult: tuple.Item1 as IQueryResult, Total: tuple.Item2);
		}
		throw new InvalidOperationException("Must has converter");
	}

	private static IEnumerable<Condition> CaseConnectionCondition(List<GetDataRequestFilters> filters)
	{
		if (filters == null || filters.Count == 0)
		{
			yield break;
		}
		foreach (GetDataRequestFilters filter in filters)
		{
			Condition condition = default;
			switch (filter.Control)
			{
			case GetDataRequestFilterControls.MaxThen:
				condition.Operator = OperatorType.GreaterThan;
				break;
			case GetDataRequestFilterControls.MaxOrEqualsThen:
				condition.Operator = OperatorType.GreaterThanOrEqual;
				break;
			case GetDataRequestFilterControls.MinThen:
				condition.Operator = OperatorType.LessThan;
				break;
			case GetDataRequestFilterControls.MinOrEqualsThen:
				condition.Operator = OperatorType.LessThanOrEqual;
				break;
			case GetDataRequestFilterControls.Equals:
				condition.Operator = OperatorType.Equal;
				break;
			case GetDataRequestFilterControls.NotEquals:
				condition.Operator = OperatorType.NotEqual;
				break;
			case GetDataRequestFilterControls.Like:
				condition.Operator = OperatorType.Like;
				break;
			case GetDataRequestFilterControls.Between:
				condition.Operator = OperatorType.Between;
				break;
			case GetDataRequestFilterControls.ReBetween:
				condition.Operator = OperatorType.ReBetween;
				break;
			}
			condition.Value1 = filter.Values?.FirstOrDefault()?.ToString();
			condition.Value2 = filter.Values?.Skip(1).FirstOrDefault()?.ToString();
			condition.Field = filter.FieldName;
			yield return condition;
		}
	}

	private static IEnumerable<Sorting> CaseConnectionSorting(GetDataRequest request)
	{
		foreach (SaveDataConfigMeasure measure in request.Measures)
		{
			if (measure.Sort != Sorts.Default)
			{
				SortType type = SortType.None;
				switch (measure.Sort)
				{
				case Sorts.Ascending:
					type = SortType.Ascending;
					break;
				case Sorts.Descending:
					type = SortType.AscendingDescending;
					break;
				}
				yield return new Sorting(measure.FieldName, type);
			}
		}
	}

	private static void InitializeSelectAliases(MultipleQueryRequest multipleQuery)
	{
		foreach (SelectRequest select in multipleQuery.Selects)
		{
			if (select.AliasFields != null)
			{
				continue;
			}
			select.AliasFields = new List<string>();
			foreach (string field in select.Fields)
			{
				MultipleQueryField? multipleQueryField = multipleQuery.FieldList?.FirstOrDefault((MultipleQueryField f) => f.DataSet.SpecialId == "connection" && f.DataSet.Id == select.DataSetId && f.Name == field);
				select.AliasFields.Add("_" + (multipleQueryField?.Id ?? field));
			}
		}
	}
}
