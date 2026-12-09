using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using CMS.DataPersistence;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.TimeSeries;
using CMS.TimeSeries.InfluxDB;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.HistoricArchive.Abstractions;
using CMS.Unit.HistoricArchive.Models;
using CMS.Unit.HistoricArchive.Models.Enums;
using CMS.Unit.Variable.Repository.Abstractions;
using CMS.Unit.VariableTimingData;
using InfluxDB.Client.Core.Flux.Domain;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Data.DataSetProviders;

public class HistoryDataSetProvider : VariableDataSetProvider
{
	private const string UtcTimeFormatter = "yyyy-MM-ddTHH:mm:ssZ";

	private readonly IHistoricArchiveService _historicArchiveService;

	private readonly HistoryDataSetProviderHelper _historyDataSetProviderHelper;

	private readonly ILogger<HistoryDataSetProvider> _logger;

	private readonly VariableTimingDataServiceBox _dataServiceBox;

	public override string Key => "history";

	public override string Name => "变量历史归档";

	public override int Order { get; set; } = -2147483448;

	public override IEnumerable<ProviderOperationType> Operations => new ProviderOperationType[2]
	{
		ProviderOperationType.DiagramQuery,
		ProviderOperationType.Report
	};

	public HistoryDataSetProvider(IVarTagRepository tagRepository, IHistoricArchiveService historicArchiveService, HistoryDataSetProviderHelper historyDataSetProviderHelper, ILogger<HistoryDataSetProvider> logger, VariableTimingDataServiceBox dataServiceBox)
		: base(tagRepository)
	{
		_historicArchiveService = historicArchiveService;
		_historyDataSetProviderHelper = historyDataSetProviderHelper;
		_logger = logger;
		_dataServiceBox = dataServiceBox;
	}

	public override async Task<GetDataResultBack?> QueryDataAsync(GetDataRequest request, Action<MigratorTypeInfo, QueryExecuteContext>? action = null, ReplyNameModes replyNameMode = ReplyNameModes.ReplaceId)
	{
		ReplaceName(request);
		foreach (SaveDataConfigMeasure measure in request.Measures)
		{
			measure.ReplaceId = measure.Id;
		}
		MigratorTypeInfo opt = await GetMigratorTypeInfoFromHistoryAsync(request);
		Dictionary<string, VariableInfo> vars = new Dictionary<string, VariableInfo>();
		foreach (MigratorFieldInfo item in opt.Fields)
		{
			VariableInfo variableInfo = await FindTagAsync(int.Parse(item.Id));
			if (variableInfo != null)
			{
				vars.Add(item.Id, variableInfo);
				vars.Add(item.Name, variableInfo);
			}
		}
		Func<string, VariableInfo> typeFetcher = (string x) => (x == "_time" || x == "记录时间") ? new VariableInfo
		{
			Name = "_time",
			DataType = VariableDataType.DateTime
		} : vars[x];
		List<IQueryTranslateResult> result = new List<IQueryTranslateResult>();
		double? cc = null;
		List<double> qcs = new List<double>();
		ValueStopwatch sw = ValueStopwatch.StartNew();
		QueryExecuteContext queryExecuteContext = new QueryExecuteContext();
		action?.Invoke(opt, queryExecuteContext);
		IAsyncConverter<ReaderWithTranslateResult, IQueryResult> converter = queryExecuteContext.GetDataConverter<ReaderWithTranslateResult, IQueryResult>();
		long? total = null;
		if (request.Total || (request.DataLimit.HasValue && request.PageIndex.HasValue && request.PageSize.HasValue))
		{
			string leftTime = null;
			string rightTime = null;
			string countFluxQuery = ToFlux(request, ref leftTime, ref rightTime, hasLimit: false, count: true);
			result.Add(new QueryTranslateResult(countFluxQuery));
			sw = ValueStopwatch.StartNew();
			List<FluxTable> list;
			try
			{
				list = ((!string.IsNullOrWhiteSpace(countFluxQuery)) ? (await _dataServiceBox.Connection.GetQueryApi().QueryAsync(countFluxQuery, _dataServiceBox.DengineIdentity.Org)) : new List<FluxTable>(0));
			}
			catch (Exception)
			{
				_logger.LogError("Flux \n{flux}", countFluxQuery);
				throw;
			}
			cc = sw.GetElapsedTime().TotalMilliseconds;
			total = ((list.Count == 0) ? new long?(0L) : new long?(long.Parse(list[0].Records[0].GetValueByKey("_tmp")?.ToString())));
		}
		string leftTime2 = null;
		string rightTime2 = null;
		int num = 0;
		if (request.PageIndex.HasValue && request.PageSize.HasValue)
		{
			num = (request.PageIndex.Value - 1) * request.PageSize.Value;
		}
		if (!total.HasValue || total.Value > num)
		{
			if (request.HistoryTimeRanges != null)
			{
				foreach (TimeRange historyTimeRange in request.HistoryTimeRanges)
				{
					string leftTime3 = historyTimeRange.From.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
					string rightTime3 = historyTimeRange.To.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
					string text = ToFlux(request, ref leftTime3, ref rightTime3, hasLimit: true, count: false, total);
					if (!string.IsNullOrWhiteSpace(text))
					{
						await RunExportAsync(text);
					}
				}
			}
			else
			{
				string text2 = ToFlux(request, ref leftTime2, ref rightTime2, hasLimit: true, count: false, total);
				if (!string.IsNullOrWhiteSpace(text2))
				{
					await RunExportAsync(text2);
				}
			}
		}
		Dictionary<string, Dictionary<string, object>> mergeData = null;
		if (!string.IsNullOrEmpty(leftTime2) && !string.IsNullOrEmpty(rightTime2))
		{
			mergeData = FetchMergeInflux(new MultipleQueryRequest
			{
				HistoryStartTime = request.HistoryStartTime,
				HistoryEndTime = request.HistoryEndtime,
				FieldList = request.Measures.Select((SaveDataConfigMeasure x) => new MultipleQueryField
				{
					DataSet = new MultipleQueryFieldDataSet
					{
						Id = request.DataSetId,
						SpecialId = "history"
					},
					Mode = x.Mode,
					Id = x.Id,
					Name = x.FieldName,
					MergeType = x.MergeType
				}).ToList()
			}, result, qcs, typeFetcher, (string name) => vars.TryGetValue(name, out VariableInfo value) ? value.Name : name, leftTime2, rightTime2);
		}
		return new GetDataResultBack
		{
			QC = qcs,
			CC = cc,
			KeyNameMap = opt.IdNameMap,
			Result = null,
			Total = total,
			QueryTranslateResults = result,
			MergeData = mergeData
		};
		async Task<IQueryResult> RunExportAsync(string fluxQuery)
		{
			List<FluxTable> tables;
			try
			{
				tables = ((fluxQuery != null) ? (await _dataServiceBox.Connection.GetQueryApi().QueryAsync(fluxQuery, _dataServiceBox.DengineIdentity.Org)) : new List<FluxTable>(0));
			}
			catch (Exception)
			{
				_logger.LogError("Flux \n{flux}", fluxQuery);
				throw;
			}
			qcs.Add(sw.GetElapsedTime().TotalMilliseconds);
			result.Add(new QueryTranslateResult(fluxQuery));
			return await converter.ConvertAsync(new ReaderWithTranslateResult(new FluxTableDataReader(tables), result[0]));
		}
	}

	public override async Task<WebQueryMulityResult> QueryMulityAsync(MultipleQueryRequest multipleQuery)
	{
		multipleQuery.Prepare();
		GetDataRequest getDataRequest = new GetDataRequest
		{
			Measures = (from x in multipleQuery.Selects.SelectMany((SelectRequest x) => x.Fields)
				select new SaveDataConfigMeasure
				{
					FieldName = x
				}).ToList(),
			Dimensions = new DimensionConfig[0],
			Limit = multipleQuery.Limit,
			WhereJson = multipleQuery.WhereJson
		};
		multipleQuery.HistoryStartTime = getDataRequest.HistoryStartTime;
		multipleQuery.HistoryEndTime = getDataRequest.HistoryEndtime;
		SelectRequest select = multipleQuery.Selects[0];
		await FindVarsAsync(select.Fields);
		Dictionary<string, VariableInfo> vars = VarMap;
		List<WebQueryMulityResultItem> results = new List<WebQueryMulityResultItem>();
		new SubTableItemHistoryConverter(select, results);
		List<VariableInsertItem> lst = new List<VariableInsertItem>();
		WebQueryMulityResult ret = new WebQueryMulityResult
		{
			QCs = new List<double>(),
			TranslateResults = new List<IQueryTranslateResult>(),
			Data = results,
			PageIndex = multipleQuery.PageIndex.GetValueOrDefault(),
			PageSize = multipleQuery.PageSize.GetValueOrDefault()
		};
		string leftTime = null;
		string rightTime = null;
		GetTimeFilter(multipleQuery.Filters, multipleQuery.WhereJson, ref leftTime, ref rightTime, out var ok);
		if (!ok)
		{
			ret.MergeResults = new Dictionary<string, Dictionary<string, object>>(0);
			return ret;
		}
		List<string> needFillList = new List<string>();
		foreach (KeyValuePair<long, ArchiveSetting> item2 in _historicArchiveService.GetArchiveSettingAsync(from x in @select.Fields
			where !(x == "-1") && !(x == "_time") && !(x == "记录时间")
			select long.Parse(x)).GetAwaiter().GetResult())
		{
			if (item2.Value != null && item2.Value.ArchiveType == ArchiveType.变化记录)
			{
				needFillList.Add(item2.Key.ToString());
			}
		}
		string limitOffset = string.Empty;
		if (multipleQuery.Limit.HasValue)
		{
			string value = string.Empty;
			int? value2 = multipleQuery.PageSize;
			if (multipleQuery.Limit.HasValue && multipleQuery.PageSize.HasValue && multipleQuery.PageIndex.HasValue)
			{
				value2 = Math.Min(multipleQuery.PageSize.Value, multipleQuery.Limit.Value - (multipleQuery.PageIndex.Value - 1) * multipleQuery.PageSize.Value);
			}
			if (multipleQuery.PageIndex.HasValue && multipleQuery.PageSize.HasValue)
			{
				value = $", offset: {(multipleQuery.PageIndex.Value - 1) * multipleQuery.PageSize.Value}";
			}
			limitOffset = $"  |> limit(n: {value2}{value})";
		}
		foreach (string item in select.Fields)
		{
			switch (item)
			{
			case "-1":
			case "_time":
			case "记录时间":
				continue;
			}
			string str = $"\r\nimport \"internal/debug\"\r\n\r\ndata = from(bucket: \"{_dataServiceBox.DengineIdentity.Bucket}\")\r\n  |> range(start: {leftTime}, stop: {rightTime})\r\n  |> filter(fn: (r) => r[\"_measurement\"] == \"{_dataServiceBox.DengineIdentity.Measurement}\" and r[\"_field\"]==\"{GetColumn(item)}\" and r[\"{"variable"}\"] == \"{item}\")\r\n  |> sort(columns: [\"_time\"])\r\n  |> map(fn: (r) => ({{r with value: if r[\"isnull\"]==\"0\" then r[\"_value\"] else debug.null()}}))\r\n  |> drop(columns: [\"isnull\"])\r\n";
			if (needFillList.Contains(item))
			{
				string text = string.Empty;
				if (leftTime != "0")
				{
					string value3 = DateTime.Parse(leftTime).AddDays(-1.0).ToUniversalTime()
						.ToString("yyyy-MM-ddTHH:mm:ssZ");
					string text2 = $"\r\ndata_start = from(bucket: \"{_dataServiceBox.DengineIdentity.Bucket}\")\r\n  |> range(start: {value3}, stop: {leftTime})\r\n  |> filter(fn: (r) => r[\"_measurement\"] == \"{_dataServiceBox.DengineIdentity.Measurement}\" and r[\"_field\"] == \"{GetColumn(item)}\" and r[\"{"variable"}\"] == \"{item}\")\r\n  |> last()\r\n  |> map(fn: (r) => ({{ r with _time: time(v: \"{leftTime}\") }}))\r\n  |> map(fn: (r) => ({{r with value: if r[\"isnull\"]==\"0\" then r[\"_value\"] else debug.null()}}))\r\n  |> drop(columns: [\"isnull\"])\r\n";
					str += text2;
					text = "data_start, ";
				}
				long value4 = new DateTimeOffset(DateTime.Parse(rightTime).AddMilliseconds(-1.0).ToUniversalTime()).ToUnixTimeMilliseconds() * 1000000;
				string text3 = $"\r\ndata_end = data\r\n  |> last()\r\n  |> map(fn: (r) => ({{ r with _time: time(v: {value4}) }}))\r\n";
				str = str + text3 + "\n";
				str = str + "union(tables: [" + text + "data, data_end]) |> sort(columns: [\"_time\"])";
			}
			else
			{
				str += "\ndata";
			}
			string countSql = str + "\n";
			if (multipleQuery.Limit.HasValue)
			{
				countSql += $"  |> limit(n:{multipleQuery.Limit})";
			}
			countSql += "\n  |> count()";
			str = str + "\n" + limitOffset;
			ValueStopwatch sw = ValueStopwatch.StartNew();
			List<FluxTable> source = await _dataServiceBox.Connection.GetQueryApi().QueryAsync(str, _dataServiceBox.DengineIdentity.Org);
			ret.QCs.Add(sw.GetElapsedTime().TotalMilliseconds);
			ret.TranslateResults.Add(new QueryTranslateResult(str));
			string variable = select.AliasFields[select.Fields.IndexOf(item)];
			foreach (FluxRecord item3 in source.SelectMany((FluxTable x) => x.Records))
			{
				lst.Add(new VariableInsertItem
				{
					DataQuality = (int.TryParse(item3.GetValueByKey("dataquality")?.ToString(), out var result) ? new int?(result) : ((int?)null)),
					Time = (item3.GetTimeInDateTime()?.ToLocalTime() ?? default(DateTime)),
					Value = item3.GetValue(),
					Variable = variable
				});
			}
			sw = ValueStopwatch.StartNew();
			List<FluxTable> list = await _dataServiceBox.Connection.GetQueryApi().QueryAsync(countSql, _dataServiceBox.DengineIdentity.Org);
			ret.QCs.Add(sw.GetElapsedTime().TotalMilliseconds);
			ret.TranslateResults.Add(new QueryTranslateResult(countSql));
			if (list.Count != 0)
			{
				long val = (long)list[0].Records[0].GetValue();
				ret.Total = (int)Math.Max(ret.Total, val);
				ret.PageCount = (int)Math.Ceiling(((double)ret.Total / (double?)multipleQuery.PageSize) ?? 1.0);
			}
		}
		ret.MergeResults = FetchMergeInflux(multipleQuery, ret.TranslateResults, ret.QCs, GetVar, (string name) => vars.TryGetValue(name, out VariableInfo value9) ? value9.Name : name, leftTime, rightTime);
		if (select.Fields.Any((string x) => x == "记录时间" || x == "-1"))
		{
			var list2 = (from x in lst
				group x by x.Time into x
				orderby x.Key
				select new
				{
					Key = x.Key,
					Value = x.OrderBy((VariableInsertItem y) => y.Time).ToList()
				}).ToList();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (var item4 in list2)
			{
				WebQueryMulityResultItem webQueryMulityResultItem = new WebQueryMulityResultItem();
				webQueryMulityResultItem["记录时间"] = item4.Key;
				HashSet<string> hashSet = new HashSet<string>(select.Fields);
				foreach (VariableInsertItem item5 in item4.Value)
				{
					string text4 = select.Fields[select.AliasFields.IndexOf(item5.Variable)];
					hashSet.Remove(text4);
					if (vars.TryGetValue(text4, out VariableInfo value5))
					{
						text4 = value5.Name;
					}
					webQueryMulityResultItem[text4] = item5.Value;
					dictionary[text4] = item5.Value;
				}
				if (hashSet.Count != 0)
				{
					foreach (string item6 in hashSet)
					{
						string key = item6;
						if (vars.TryGetValue(item6, out VariableInfo value6))
						{
							key = value6.Name;
						}
						if (needFillList.Contains(item6) && dictionary.ContainsKey(key))
						{
							webQueryMulityResultItem[key] = dictionary[key];
						}
						else
						{
							webQueryMulityResultItem[key] = null;
						}
					}
				}
				results.Add(webQueryMulityResultItem);
			}
		}
		else
		{
			var list3 = (from x in lst
				group x by x.Variable into x
				orderby multipleQuery.FieldList.FindIndex((MultipleQueryField q) => q.Name == x.Key)
				select new
				{
					Key = x.Key,
					Value = x.OrderBy((VariableInsertItem y) => y.Time).ToList()
				}).ToList();
			if (list3.Count == 0 || list3.All(x => x.Value.Count == 0))
			{
				return ret;
			}
			int num = list3.Max(x => x.Value.Count);
			ret.PageCount = (int)Math.Ceiling((double)ret.Total / (double)ret.PageSize);
			for (int num2 = 0; num2 < num; num2++)
			{
				WebQueryMulityResultItem webQueryMulityResultItem2 = new WebQueryMulityResultItem();
				foreach (string item7 in select.Fields.Where((string x) => x != "记录时间" && x != "-1"))
				{
					if (vars.TryGetValue(item7, out VariableInfo value7))
					{
						webQueryMulityResultItem2[value7.Name] = null;
					}
				}
				results.Add(webQueryMulityResultItem2);
			}
			for (int num3 = 0; num3 < list3.Count; num3++)
			{
				var anon = list3[num3];
				for (int num4 = 0; num4 < num; num4++)
				{
					string key2 = select.Fields[select.AliasFields.IndexOf(anon.Key)];
					if (vars.TryGetValue(key2, out VariableInfo value8))
					{
						key2 = value8.Name;
					}
					if (anon.Value.Count > num4)
					{
						results[num4][key2] = anon.Value[num4].Value;
					}
					else
					{
						results[num4][key2] = null;
					}
				}
			}
		}
		return ret;
	}

	public override async Task<QueryColumnResult?> QueryColumnAsync(string dataSetId, string fieldName, int? limit, bool distinct)
	{
		string value = (limit.HasValue ? $"  |>limit(n:{limit})" : string.Empty);
		List<FluxTable> source = await _dataServiceBox.Connection.GetQueryApi().QueryAsync($"\r\nfrom(bucket: \"{_dataServiceBox.DengineIdentity.Bucket}\")\r\n  |> range(start: 0, stop: now())\r\n  |> filter(fn: (r) => r[\"_measurement\"] == \"{_dataServiceBox.DengineIdentity.Measurement}\" and r[\"_field\"]==\"{GetColumn(fieldName)}\")\r\n  |> filter(fn: (r) => r[\"variable\"] == \"{fieldName}\")\r\n  |> sort(desc:true)\r\n  |> keep(columns: [\"_value\"])\r\n  {value}\r\n  |> yield(name: \"data\")\r\n");
		return new QueryColumnResult
		{
			DataSetId = dataSetId,
			Values = (from x in source.SelectMany((FluxTable x) => x.Records)
				select ConvertToDisplayObject(x.Values["data"])).ToList()
		};
	}

	private object? ConvertToDisplayObject(object? val)
	{
		if (!(val is DateTime dateTime))
		{
			if (val is decimal num)
			{
				decimal num2 = Math.Round(num);
				return (num2 == num) ? num2 : num;
			}
			return val;
		}
		return dateTime.ToString("yyyy-MM-dd HH:mm:ss");
	}

	private string GetInfluxFunction(AggregationMode mode)
	{
		return mode switch
		{
			AggregationMode.Sum => "sum", 
			AggregationMode.Avg => "mean", 
			AggregationMode.Min => "min", 
			AggregationMode.Max => "max", 
			AggregationMode.First => "first", 
			AggregationMode.Last => "last", 
			AggregationMode.Count => "count", 
			AggregationMode.DistintCount => "count", 
			_ => "count", 
		};
	}

	private string GetInfluxFunction(MultipleMergeTypes type)
	{
		return type switch
		{
			MultipleMergeTypes.Sum => "sum", 
			MultipleMergeTypes.Avg => "mean", 
			MultipleMergeTypes.Max => "max", 
			MultipleMergeTypes.Min => "min", 
			_ => throw new NotSupportedException(type.ToString()), 
		};
	}

	private string GetInfluxUnit(WindowUnits units)
	{
		return units switch
		{
			WindowUnits.Minute => "m", 
			WindowUnits.Hour => "h", 
			WindowUnits.Day => "d", 
			WindowUnits.Year => "y", 
			WindowUnits.Month => "mo", 
			WindowUnits.Week => "w", 
			WindowUnits.Second => "s", 
			_ => "s", 
		};
	}

	public (DateTime? min, DateTime? max) BuildHistoryFilter(List<GetDataRequestFilters> filters)
	{
		DateTime? item = null;
		DateTime? item2 = null;
		foreach (GetDataRequestFilters filter in filters)
		{
			if (filter.Control == GetDataRequestFilterControls.Between || filter.Control == GetDataRequestFilterControls.ReBetween)
			{
				DateTime dateTime = DateTime.Parse(filter.Values[0]?.ToString());
				DateTime dateTime2 = DateTime.Parse(filter.Values[1]?.ToString());
				if (filter.Control == GetDataRequestFilterControls.ReBetween)
				{
					DateTime dateTime3 = dateTime;
					dateTime = dateTime2;
					dateTime2 = dateTime3;
				}
				if (!item.HasValue)
				{
					item = dateTime;
				}
				else if (item.Value < dateTime)
				{
					item = dateTime;
				}
				if (!item2.HasValue)
				{
					item2 = dateTime2;
				}
				else if (item2.Value > dateTime2)
				{
					item2 = dateTime2;
				}
			}
		}
		return (min: item, max: item2);
	}

	private Dictionary<string, Dictionary<string, object>> FetchMergeInflux(MultipleQueryRequest request, List<IQueryTranslateResult> translatResule, List<double> qcs, Func<string, VariableInfo> typeFetcher, Func<string, string> nameFetcher, string leftTime, string rightTime)
	{
		Dictionary<string, Dictionary<string, object>> dictionary = new Dictionary<string, Dictionary<string, object>>();
		foreach (MultipleQueryField field in request.FieldList)
		{
			if (!(field.Name == "记录时间") && !(field.Name == "_time") && !(field.Name == "-1") && field.MergeType != MultipleMergeTypes.None)
			{
				string text = $"\r\nfrom(bucket: \"{_dataServiceBox.DengineIdentity.Bucket}\")\r\n  |> range(start: {leftTime}, stop: {rightTime})\r\n  |> filter(fn: (r) => r[\"_measurement\"] == \"{_dataServiceBox.DengineIdentity.Measurement}\" and r[\"_field\"]==\"{GetColumn(field.Name)}\" and r[\"variable\"] == \"{field.Id}\")\r\n  |> {GetInfluxFunction(field.MergeType)}()\r\n";
				ValueStopwatch valueStopwatch = ValueStopwatch.StartNew();
				List<FluxTable> list = _dataServiceBox.Connection.GetQueryApiSync().QuerySync(text);
				translatResule.Add(new QueryTranslateResult(text));
				qcs.Add(valueStopwatch.GetElapsedTime().TotalMilliseconds);
				if (!dictionary.TryGetValue(field.DataSet.Id, out var value))
				{
					value = new Dictionary<string, object>();
					dictionary[field.DataSet.Id] = value;
				}
				value[nameFetcher(field.Name + $"({(int)field.Mode})")] = ((list.Count == 0) ? null : list[0].Records[0].GetValue());
			}
		}
		return dictionary;
	}

	public string GetColumn(string id)
	{
		if (!VarMap.ContainsKey(id))
		{
			FindVarsAsync(new string[1] { id }).GetAwaiter().GetResult();
		}
		if (VarMap.TryGetValue(id, out VariableInfo value))
		{
			return GetValueColumn(value.DataType, (value.Type != VariableType.IO) ? ((double?)null) : value.GetConfig<IOVariableConfig>()?.Zoom);
		}
		return "_value";
	}

	private string GetValueColumn(VariableDataType type, double? zoom)
	{
		if (!VariableDataType.FloatTypes.HasFlag(type) && zoom.HasValue && zoom.ToString().Contains('.'))
		{
			return "fval";
		}
		if (VariableDataType.SaveAsLongTypes.HasFlag(type))
		{
			return "lval";
		}
		if (VariableDataType.UInt64.HasFlag(type))
		{
			return "uval";
		}
		if (VariableDataType.FloatTypes.HasFlag(type))
		{
			return "fval";
		}
		if (VariableDataType.DateTimeTypes.HasFlag(type))
		{
			return "tval";
		}
		if (VariableDataType.StringTypes.HasFlag(type))
		{
			return "sval";
		}
		throw new NotSupportedException(type.ToString());
	}

	private (DateTime left, DateTime right) CreateRange(string? whereJson)
	{
		bool leftEquals = false;
		bool rightEquals = true;
		_historyDataSetProviderHelper.GetHistoryWhereItems(whereJson, out var _, out var _, out var leftTime, out var rightTime, out var _, out leftEquals, out rightEquals);
		new List<string>();
		leftEquals = leftEquals || leftTime == DateTime.MinValue;
		if (leftTime == DateTime.MinValue)
		{
			leftEquals = false;
		}
		rightEquals = rightEquals || rightTime == DateTime.MaxValue;
		if (!leftEquals && leftTime != DateTime.MinValue)
		{
			leftTime = leftTime.AddSeconds(1.0);
		}
		if (rightEquals && rightTime != DateTime.MaxValue)
		{
			rightTime = rightTime.AddSeconds(1.0);
		}
		return (left: leftTime, right: rightTime);
	}

	private void GetTimeFilter(List<GetDataRequestFilters> filters, string? whereJson, ref string leftTime, ref string rightTime, out bool ok)
	{
		ok = true;
		bool flag = DateTime.TryParse(leftTime, out var result);
		bool flag2 = DateTime.TryParse(rightTime, out var result2);
		var (dateTime, dateTime2) = CreateRange(whereJson);
		if (flag && result > dateTime)
		{
			dateTime = result;
		}
		if (flag2 && result2 < dateTime2)
		{
			dateTime2 = result2;
		}
		if (filters != null && filters.Count != 0)
		{
			(DateTime?, DateTime?) tuple2 = BuildHistoryFilter(filters);
			if (dateTime == DateTime.MinValue)
			{
				dateTime = tuple2.Item1 ?? DateTime.MinValue;
			}
			else
			{
				DateTime value = dateTime;
				var (dateTime3, _) = tuple2;
				if (value < dateTime3)
				{
					dateTime = tuple2.Item1.Value;
				}
			}
			DateTime? dateTime4 = tuple2.Item2;
			if (dateTime4 != DateTime.MaxValue && dateTime4.HasValue)
			{
				dateTime4 = dateTime4.Value.AddSeconds(1.0);
			}
			if (dateTime2 == DateTime.MaxValue)
			{
				dateTime2 = dateTime4 ?? DateTime.MaxValue;
			}
			else
			{
				DateTime value = dateTime2;
				DateTime? dateTime3 = tuple2.Item2;
				if (value > dateTime3)
				{
					dateTime2 = dateTime4.Value;
				}
			}
		}
		if (string.IsNullOrEmpty(leftTime))
		{
			leftTime = "0";
		}
		if (string.IsNullOrEmpty(rightTime))
		{
			rightTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
		}
		DateTime now = DateTime.Now;
		if (dateTime != DateTime.MinValue && dateTime2 != DateTime.MaxValue && dateTime == dateTime2)
		{
			dateTime2 = dateTime2.AddSeconds(1.0);
		}
		if (dateTime != DateTime.MinValue)
		{
			if (dateTime2 != DateTime.MaxValue)
			{
				if (dateTime2 < dateTime)
				{
					ok = false;
				}
			}
			else if (dateTime > now)
			{
				ok = false;
			}
		}
		if (dateTime != DateTime.MinValue)
		{
			leftTime = dateTime.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
		}
		if (dateTime2 != DateTime.MaxValue)
		{
			rightTime = dateTime2.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
		}
		if (rightTime.StartsWith("9999-12-31T"))
		{
			rightTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
		}
	}

	private string ToFlux(GetDataRequest request, ref string leftTime, ref string rightTime, bool hasLimit, bool count = false, long? countValue = null)
	{
		GetTimeFilter(request.Filters, request.WhereJson, ref leftTime, ref rightTime, out var ok);
		if (!ok)
		{
			return string.Empty;
		}
		bool flag = request != null && !request.HistoryRawData && request.NoDimensions;
		bool flag2 = request != null && !request.HistoryRawData && request.HistoryUseWindow;
		List<string> needFillList = new List<string>();
		if (request.HistoryRawData || (flag2 && request.WindowMethod == AggregationMode.Last))
		{
			foreach (KeyValuePair<long, ArchiveSetting> item in _historicArchiveService.GetArchiveSettingAsync(from x in request.Measures
				where x.Id != "_time"
				select long.Parse(x.Id)).GetAwaiter().GetResult())
			{
				if (item.Value != null && item.Value.ArchiveType == ArchiveType.变化记录)
				{
					needFillList.Add(item.Key.ToString());
				}
			}
		}
		int? num = null;
		int? num2 = null;
		if ((!count & hasLimit) && request.DataLimit.HasValue)
		{
			num = request.DataLimit.Value;
			if (request.Limit.HasValue)
			{
				if (num > request.Limit.Value)
				{
					num = request.Limit.Value;
				}
				if (request.PageIndex.HasValue && request.PageSize.HasValue)
				{
					int? num3 = request.PageSize * request.PageIndex - request.Limit;
					if (num3 > request.PageSize.Value)
					{
						num = 0;
					}
					else if (num3 > 0)
					{
						num = request.Limit.Value % request.PageSize.Value;
					}
				}
			}
			if (request.PageIndex.HasValue && request.PageSize.HasValue)
			{
				num2 = (request.PageIndex.Value - 1) * request.PageSize.Value;
			}
		}
		bool flag3 = IsSortDesc(request, count);
		StringBuilder fluxQueryBuilder = new StringBuilder();
		List<string> list = new List<string>();
		var list2 = (from saveDataConfigMeasure in request.Measures
			where saveDataConfigMeasure.Id != "_time"
			group saveDataConfigMeasure by new
			{
				field = GetColumn(saveDataConfigMeasure.Id),
				mode = saveDataConfigMeasure.Mode
			}).ToList();
		foreach (var item2 in list2)
		{
			string text = "data_" + string.Join('_', item2.Select((SaveDataConfigMeasure saveDataConfigMeasure) => saveDataConfigMeasure.Id));
			StringBuilder stringBuilder = fluxQueryBuilder;
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(24, 2, stringBuilder);
			handler.AppendLiteral("data_");
			handler.AppendFormatted(text);
			handler.AppendLiteral(" = from(bucket: \"");
			handler.AppendFormatted(_dataServiceBox.DengineIdentity.Bucket);
			handler.AppendLiteral("\")");
			stringBuilder2.AppendLine(ref handler);
			stringBuilder = fluxQueryBuilder;
			StringBuilder stringBuilder3 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(27, 2, stringBuilder);
			handler.AppendLiteral("  |> range(start: ");
			handler.AppendFormatted(leftTime);
			handler.AppendLiteral(", stop: ");
			handler.AppendFormatted(rightTime);
			handler.AppendLiteral(")");
			stringBuilder3.AppendLine(ref handler);
			stringBuilder = fluxQueryBuilder;
			StringBuilder stringBuilder4 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(82, 4, stringBuilder);
			handler.AppendLiteral("  |> filter(fn: (r) => r[\"_measurement\"] == \"");
			handler.AppendFormatted(_dataServiceBox.DengineIdentity.Measurement);
			handler.AppendLiteral("\" and r[\"_field\"]==\"");
			handler.AppendFormatted(item2.Key.field);
			handler.AppendLiteral("\" and r[\"");
			handler.AppendFormatted("variable");
			handler.AppendLiteral("\"] =~/");
			handler.AppendFormatted(string.Join('|', item2.Select((SaveDataConfigMeasure saveDataConfigMeasure) => saveDataConfigMeasure.Id)));
			handler.AppendLiteral("/)");
			stringBuilder4.AppendLine(ref handler);
			if (flag | flag2)
			{
				string value = "inf";
				AggregationMode mode = AggregationMode.None;
				if (flag)
				{
					mode = item2.Key.mode;
				}
				else if (flag2)
				{
					value = request.WindowValue + GetInfluxUnit(request.WindowUnit.Value);
					mode = request.WindowMethod;
				}
				string influxFunction = GetInfluxFunction(mode);
				string value2 = ((request.CreateEmptyWindow && leftTime != "0") ? "true" : "false");
				stringBuilder = fluxQueryBuilder;
				StringBuilder stringBuilder5 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(68, 3, stringBuilder);
				handler.AppendLiteral("  |> aggregateWindow(every: ");
				handler.AppendFormatted(value);
				handler.AppendLiteral(", fn: ");
				handler.AppendFormatted(influxFunction);
				handler.AppendLiteral(", createEmpty: ");
				handler.AppendFormatted(value2);
				handler.AppendLiteral(", timeSrc:\"_start\")");
				stringBuilder5.AppendLine(ref handler);
			}
			list.Add("data_" + text);
			fluxQueryBuilder.AppendLine(string.Empty);
			List<SaveDataConfigMeasure> list3 = item2.Where((SaveDataConfigMeasure saveDataConfigMeasure) => needFillList.Contains(saveDataConfigMeasure.Id)).ToList();
			if (list3.Count > 0)
			{
				text = "data_" + string.Join('_', list3.Select((SaveDataConfigMeasure saveDataConfigMeasure) => saveDataConfigMeasure.Id));
				if (leftTime != "0")
				{
					string value3 = DateTime.Parse(leftTime).AddDays(-1.0).ToUniversalTime()
						.ToString("yyyy-MM-ddTHH:mm:ssZ");
					stringBuilder = fluxQueryBuilder;
					StringBuilder stringBuilder6 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(30, 2, stringBuilder);
					handler.AppendLiteral("fill_start_");
					handler.AppendFormatted(text);
					handler.AppendLiteral(" = from(bucket: \"");
					handler.AppendFormatted(_dataServiceBox.DengineIdentity.Bucket);
					handler.AppendLiteral("\")");
					stringBuilder6.AppendLine(ref handler);
					stringBuilder = fluxQueryBuilder;
					StringBuilder stringBuilder7 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(27, 2, stringBuilder);
					handler.AppendLiteral("  |> range(start: ");
					handler.AppendFormatted(value3);
					handler.AppendLiteral(", stop: ");
					handler.AppendFormatted(leftTime);
					handler.AppendLiteral(")");
					stringBuilder7.AppendLine(ref handler);
					stringBuilder = fluxQueryBuilder;
					StringBuilder stringBuilder8 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(82, 4, stringBuilder);
					handler.AppendLiteral("  |> filter(fn: (r) => r[\"_measurement\"] == \"");
					handler.AppendFormatted(_dataServiceBox.DengineIdentity.Measurement);
					handler.AppendLiteral("\" and r[\"_field\"]==\"");
					handler.AppendFormatted(item2.Key.field);
					handler.AppendLiteral("\" and r[\"");
					handler.AppendFormatted("variable");
					handler.AppendLiteral("\"] =~/");
					handler.AppendFormatted(string.Join('|', list3.Select((SaveDataConfigMeasure saveDataConfigMeasure) => saveDataConfigMeasure.Id)));
					handler.AppendLiteral("/)");
					stringBuilder8.AppendLine(ref handler);
					fluxQueryBuilder.AppendLine("  |> last()");
					stringBuilder = fluxQueryBuilder;
					StringBuilder stringBuilder9 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder);
					handler.AppendLiteral("  |> map(fn: (r) => ({ r with _time: time(v: \"");
					handler.AppendFormatted(leftTime);
					handler.AppendLiteral("\") }))");
					stringBuilder9.AppendLine(ref handler);
					list.Add("fill_start_" + text);
				}
				long value4 = new DateTimeOffset(DateTime.Parse(rightTime).AddMilliseconds(-1.0).ToUniversalTime()).ToUnixTimeMilliseconds() * 1000000;
				stringBuilder = fluxQueryBuilder;
				StringBuilder stringBuilder10 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(28, 2, stringBuilder);
				handler.AppendLiteral("fill_end_");
				handler.AppendFormatted(text);
				handler.AppendLiteral(" = from(bucket: \"");
				handler.AppendFormatted(_dataServiceBox.DengineIdentity.Bucket);
				handler.AppendLiteral("\")");
				stringBuilder10.AppendLine(ref handler);
				stringBuilder = fluxQueryBuilder;
				StringBuilder stringBuilder11 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(27, 2, stringBuilder);
				handler.AppendLiteral("  |> range(start: ");
				handler.AppendFormatted(leftTime);
				handler.AppendLiteral(", stop: ");
				handler.AppendFormatted(rightTime);
				handler.AppendLiteral(")");
				stringBuilder11.AppendLine(ref handler);
				stringBuilder = fluxQueryBuilder;
				StringBuilder stringBuilder12 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(82, 4, stringBuilder);
				handler.AppendLiteral("  |> filter(fn: (r) => r[\"_measurement\"] == \"");
				handler.AppendFormatted(_dataServiceBox.DengineIdentity.Measurement);
				handler.AppendLiteral("\" and r[\"_field\"]==\"");
				handler.AppendFormatted(item2.Key.field);
				handler.AppendLiteral("\" and r[\"");
				handler.AppendFormatted("variable");
				handler.AppendLiteral("\"] =~/");
				handler.AppendFormatted(string.Join('|', list3.Select((SaveDataConfigMeasure saveDataConfigMeasure) => saveDataConfigMeasure.Id)));
				handler.AppendLiteral("/)");
				stringBuilder12.AppendLine(ref handler);
				fluxQueryBuilder.AppendLine("  |> last()");
				stringBuilder = fluxQueryBuilder;
				StringBuilder stringBuilder13 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(50, 1, stringBuilder);
				handler.AppendLiteral("  |> map(fn: (r) => ({ r with _time: time(v: ");
				handler.AppendFormatted(value4);
				handler.AppendLiteral(") }))");
				stringBuilder13.AppendLine(ref handler);
				list.Add("fill_end_" + text);
			}
			fluxQueryBuilder.AppendLine(string.Empty);
		}
		fluxQueryBuilder.AppendLine((list.Count > 1) ? ("all = union(tables: [" + string.Join(",", list) + "])") : ("all = " + list.Last()));
		if (!count)
		{
			string value5 = string.Empty;
			bool flag4 = false;
			if (num.HasValue)
			{
				fluxQueryBuilder.AppendLine("unique_times = all");
				fluxQueryBuilder.AppendLine("  |> keep(columns: [\"_time\"])");
				fluxQueryBuilder.AppendLine("  |> distinct(column: \"_time\")");
				StringBuilder stringBuilder = fluxQueryBuilder;
				StringBuilder stringBuilder14 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(38, 1, stringBuilder);
				handler.AppendLiteral("  |> sort(columns: [\"_value\"], desc: ");
				handler.AppendFormatted(flag3.ToString().ToLower());
				handler.AppendLiteral(")");
				stringBuilder14.AppendLine(ref handler);
				stringBuilder = fluxQueryBuilder;
				StringBuilder stringBuilder15 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(25, 2, stringBuilder);
				handler.AppendLiteral("  |> limit(n: ");
				handler.AppendFormatted(num);
				handler.AppendLiteral(", offset: ");
				handler.AppendFormatted(num2.GetValueOrDefault());
				handler.AppendLiteral(")");
				stringBuilder15.AppendLine(ref handler);
				stringBuilder = fluxQueryBuilder;
				StringBuilder stringBuilder16 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(68, 1, stringBuilder);
				handler.AppendLiteral("min_time = unique_times |> ");
				handler.AppendFormatted(flag3 ? "last()" : "first()");
				handler.AppendLiteral(" |> findRecord(fn: (key) => true, idx: 0)");
				stringBuilder16.AppendLine(ref handler);
				stringBuilder = fluxQueryBuilder;
				StringBuilder stringBuilder17 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(68, 1, stringBuilder);
				handler.AppendLiteral("max_time = unique_times |> ");
				handler.AppendFormatted(flag3 ? "first()" : "last()");
				handler.AppendLiteral(" |> findRecord(fn: (key) => true, idx: 0)");
				stringBuilder17.AppendLine(ref handler);
				fluxQueryBuilder.AppendLine("min_time_val = if exists min_time._value then min_time._value else 0");
				fluxQueryBuilder.AppendLine("max_time_val = if exists max_time._value then max_time._value else 0");
				value5 = "  |> range(start:min_time_val, stop: time(v: int(v: max_time_val)+1))";
				if (needFillList.Count > 0 && countValue.HasValue && !(flag3 ? ((num + num2).GetValueOrDefault() >= countValue.Value) : (num2.GetValueOrDefault() == 0)))
				{
					fluxQueryBuilder.AppendLine("fill_page_start = all");
					fluxQueryBuilder.AppendLine("  |> group(columns:[\"variable\"])");
					fluxQueryBuilder.AppendLine("  |> range(start:0, stop: min_time._value)");
					fluxQueryBuilder.AppendLine("  |> sort(columns: [\"_value\"])");
					fluxQueryBuilder.AppendLine("  |> last()");
					fluxQueryBuilder.AppendLine("  |> map(fn: (r) => ({ r with _time: time(v: int(v: min_time._value)-1) }))");
					flag4 = true;
				}
			}
			fluxQueryBuilder.AppendLine(string.Empty);
			fluxQueryBuilder.AppendLine("range_all = all");
			string value6 = "result = range_all";
			if (!string.IsNullOrWhiteSpace(value5))
			{
				fluxQueryBuilder.AppendLine("  |> group(columns:[\"variable\"])");
				fluxQueryBuilder.AppendLine(value5);
				if (flag4)
				{
					value6 = "result = union(tables: [fill_page_start, range_all])";
				}
			}
			fluxQueryBuilder.AppendLine(value6);
			if (list2.Count > 1)
			{
				fluxQueryBuilder.AppendLine("  |> toString()");
			}
			fluxQueryBuilder.AppendLine("  |> group()");
			fluxQueryBuilder.AppendLine("  |> pivot(rowKey:[\"_time\"], columnKey: [\"variable\"], valueColumn: \"_value\")");
			if (needFillList.Count > 0)
			{
				fluxQueryBuilder.AppendLine("  |> sort(columns: [\"_time\"])");
				needFillList.ForEach((string x) =>
				{
					StringBuilder stringBuilder20 = fluxQueryBuilder;
					StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(40, 1, stringBuilder20);
					handler2.AppendLiteral("  |> fill(column: \"");
					handler2.AppendFormatted(GetReplaceName(x, request.Measures));
					handler2.AppendLiteral("\", usePrevious: true)");
					stringBuilder20.AppendLine(ref handler2);
				});
				if (flag4)
				{
					StringBuilder stringBuilder = fluxQueryBuilder;
					StringBuilder stringBuilder18 = stringBuilder;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder);
					handler.AppendLiteral("  |> limit(n: ");
					handler.AppendFormatted(num);
					handler.AppendLiteral(", offset: 1)");
					stringBuilder18.AppendLine(ref handler);
				}
			}
			if ((needFillList.Count == 0) | flag3)
			{
				StringBuilder stringBuilder = fluxQueryBuilder;
				StringBuilder stringBuilder19 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder);
				handler.AppendLiteral("  |> sort(columns: [\"_time\"], desc:");
				handler.AppendFormatted(flag3.ToString().ToLower());
				handler.AppendLiteral(")");
				stringBuilder19.AppendLine(ref handler);
			}
		}
		else
		{
			fluxQueryBuilder.AppendLine("result = all");
			fluxQueryBuilder.AppendLine("  |> keep(columns: [\"_time\"])");
			fluxQueryBuilder.AppendLine("  |> distinct(column: \"_time\")");
			fluxQueryBuilder.AppendLine("  |> map(fn: (r)=>({r with _tmp:1}))");
			fluxQueryBuilder.AppendLine("  |> count(column:\"_tmp\")");
		}
		fluxQueryBuilder.AppendLine("result");
		return fluxQueryBuilder.ToString();
	}

	private static bool IsSortDesc(GetDataRequest request, bool count)
	{
		if (!request.NoDimensions || !count)
		{
			if (request.SortFields != null && request.SortFields.Any())
			{
				SortField sortField = request.SortFields.FirstOrDefault((SortField x) => x.FieldName == "_time" || x.FieldName == "记录时间");
				if (sortField != null)
				{
					return sortField.Sort == Sorts.Descending;
				}
			}
			DimensionConfig dimensionConfig = request.Dimensions.FirstOrDefault((DimensionConfig x) => x.FieldName == "_time" || x.FieldName == "记录时间");
			if (dimensionConfig != null)
			{
				return dimensionConfig.Sort == Sorts.Descending;
			}
		}
		return false;
	}

	private static string GetReplaceName(string id, List<SaveDataConfigMeasure> dataConfigMeasures)
	{
		return dataConfigMeasures.FirstOrDefault((SaveDataConfigMeasure saveDataConfigMeasure) => saveDataConfigMeasure.Id == id)?.ReplaceId ?? id;
	}
}
