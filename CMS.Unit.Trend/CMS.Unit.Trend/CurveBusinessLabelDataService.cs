using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using CMS.DataPersistence;
using CMS.DataPersistence.Data;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.DataPersistence.SQL.Sqlkata;
using CMS.Framework.Variable;
using CMS.Project.Abstractions;
using CMS.Unit.Data.DataSetProviders;
using CMS.Unit.HistoricArchive.Abstractions;
using CMS.Unit.HistoricArchive.Models;
using CMS.Unit.HistoricArchive.Models.Enums;
using CMS.Unit.Trend.Abstractions;
using CMS.Unit.Trend.Models;
using CMS.Unit.Trend.Repository.Abstractions;
using CMS.Unit.Trend.Services;
using CMS.Unit.Trend.Utils;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.VariableTimingData;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SqlKata;
using SqlKata.Compilers;

namespace CMS.Unit.Trend;

public class CurveBusinessLabelDataService : ICurveBusinessLabelDataService
{
	private readonly ICurveGroupService _curveGroupService;

	private readonly ICurveService _curveService;

	private readonly ICurveBusinessLabelService _curveBusinessLabelService;

	private readonly ICurveGroupTriggerRepository _curveGroupTriggerRepository;

	private readonly IDataRuntimeConfig _dataRuntimeConfig;

	private readonly IProjectAccessor _projectAccessor;

	private readonly Compiler _compiler;

	private readonly VarService _varService;

	private readonly VariableTimingDataServiceBox _variableTimingDataServiceBox;

	private readonly HistoryDataSetProvider _historyDataSetProvider;

	private readonly HistoryDataSetProviderHelper _historyDataSetProviderHelper;

	private readonly AggregationQueryConditionConverter _aggregationQueryConditionConverter;

	private readonly ILogger<CurveBusinessLabelDataService> logger;

	private readonly IHistoricArchiveService _historicArchiveService;

	private readonly IVariableQueryService _queryService;

	private readonly int EachRoundCount = 2000;

	private static readonly int ParallelCount = ((global::System.Environment.ProcessorCount / 2 < 1) ? 1 : (global::System.Environment.ProcessorCount / 2));

	public CurveBusinessLabelDataService(ICurveGroupService curveGroupService, ICurveService curveService, ICurveBusinessLabelService curveBusinessLabelService, IDataRuntimeConfig dataRuntimeConfig, IProjectAccessor projectAccessor, VariableTimingDataServiceBox variableTimingDataServiceBox, VarService varService, ICurveGroupTriggerRepository curveGroupTriggerRepository, HistoryDataSetProvider kataUsedDataQueryService, AggregationQueryConditionConverter aggregationQueryConditionConverter, ILogger<CurveBusinessLabelDataService> logger, IHistoricArchiveService historicArchiveService, IVariableQueryService queryService, HistoryDataSetProviderHelper historyDataSetProviderHelper)
	{
		_curveGroupService = curveGroupService ?? throw new ArgumentNullException("curveGroupService");
		_curveService = curveService ?? throw new ArgumentNullException("curveService");
		_curveBusinessLabelService = curveBusinessLabelService ?? throw new ArgumentNullException("curveBusinessLabelService");
		_dataRuntimeConfig = dataRuntimeConfig ?? throw new ArgumentNullException("dataRuntimeConfig");
		_projectAccessor = projectAccessor ?? throw new ArgumentNullException("projectAccessor");
		_compiler = _dataRuntimeConfig.CurrentIntangible.Get<Compiler, int>(0);
		_variableTimingDataServiceBox = variableTimingDataServiceBox ?? throw new ArgumentNullException("variableTimingDataServiceBox");
		_varService = varService ?? throw new ArgumentNullException("varService");
		_curveGroupTriggerRepository = curveGroupTriggerRepository ?? throw new ArgumentNullException("curveGroupTriggerRepository");
		_historyDataSetProvider = kataUsedDataQueryService ?? throw new ArgumentNullException("kataUsedDataQueryService");
		_aggregationQueryConditionConverter = aggregationQueryConditionConverter ?? throw new ArgumentNullException("aggregationQueryConditionConverter");
		this.logger = logger;
		_historicArchiveService = historicArchiveService;
		_queryService = queryService;
		_historyDataSetProviderHelper = historyDataSetProviderHelper;
	}

	public async Task<QueryRealTimeResponse> QueryRealTimeAsync(QueryRealTimeRequest request)
	{
		QueryRealTimeResponse response = new QueryRealTimeResponse();
		CurveGroupDto curveGgroup = await _curveGroupService.GetByIdAsync(request.CurveGroupId);
		if (curveGgroup != null)
		{
			IEnumerable<CurveDto> curves = await _curveService.GetByGroupIdAsync(request.CurveGroupId);
			if (curves.Any())
			{
				response.BLDateTimeRange = new List<BLDataTimeRangeDto>();
				IEnumerable<CurveBusinessLabelDto> curveBLs = await _curveBusinessLabelService.GetByGroupIdAsync(request.CurveGroupId);
				List<CurveBusinessLabelDto> labels = new List<CurveBusinessLabelDto>();
				object obj = null;
				new List<GetDataRequestFilters>();
				CurveBusinessLabelDto curveBusinessLabelDto = curveBLs.FirstOrDefault((CurveBusinessLabelDto e) => e.IsRealTime);
				int? blLimit = null;
				if (curveBusinessLabelDto != null)
				{
					blLimit = 1;
					labels.Add(curveBusinessLabelDto);
				}
				else if (curveGgroup.RealTimeConfigEnabled && curveGgroup.RealTimeSignalEnabled)
				{
					CurveGroupTrigger curveGroupTrigger = await _curveGroupTriggerRepository.GetByCurveGroupIdAsyc(curveGgroup.Id);
					if (curveGroupTrigger == null || !curveGroupTrigger.RealTimeRenderSignalLastTriggerTime.HasValue)
					{
						response.BLDateTimeRange.Add(new BLDataTimeRangeDto
						{
							Data = "NoTriggerTime",
							From = DateTime.MaxValue,
							To = DateTime.MaxValue
						});
						return response;
					}
					response.BLDateTimeRange.Add(new BLDataTimeRangeDto
					{
						Data = "SearchByTriggerTime",
						From = curveGroupTrigger.RealTimeRenderSignalLastTriggerTime.Value,
						To = DateTime.Now
					});
					obj = new object[1][] { new object[3]
					{
						"记录时间",
						">=",
						new
						{
							type = "date",
							content = new string[2]
							{
								"yyyy-MM-dd HH:mm:ss",
								curveGroupTrigger.RealTimeRenderSignalLastTriggerTime.Value.ToString("yyyy-MM-dd HH:mm:ss")
							}
						}
					} };
				}
				else if (request.From.HasValue && request.To.HasValue)
				{
					response.BLDateTimeRange.Add(new BLDataTimeRangeDto
					{
						Data = "FixedTime",
						From = request.From.Value,
						To = request.To.Value
					});
					obj = new object[2][]
					{
						new object[3]
						{
							"记录时间",
							">=",
							new
							{
								type = "date",
								content = new string[2]
								{
									"yyyy-MM-dd HH:mm:ss",
									request.From.Value.ToString("yyyy-MM-dd HH:mm:ss")
								}
							}
						},
						new object[3]
						{
							"记录时间",
							"<=",
							new
							{
								type = "date",
								content = new string[2]
								{
									"yyyy-MM-dd HH:mm:ss",
									request.To.Value.ToString("yyyy-MM-dd HH:mm:ss")
								}
							}
						}
					};
				}
				else if (request.From.HasValue)
				{
					response.BLDateTimeRange.Add(new BLDataTimeRangeDto
					{
						Data = "FixedTimeFrontConfig",
						From = request.From.Value,
						To = DateTime.Now
					});
					obj = new object[1][] { new object[3]
					{
						"记录时间",
						">=",
						new
						{
							type = "date",
							content = new string[2]
							{
								"yyyy-MM-dd HH:mm:ss",
								request.From.Value.ToString("yyyy-MM-dd HH:mm:ss")
							}
						}
					} };
				}
				string whereJson = ((obj == null) ? null : JsonConvert.SerializeObject(obj));
				await GetBusinessLabelRangeAsync(response, labels, curveBLs.Where((CurveBusinessLabelDto e) => e.IsAttachAnnotation).ToArray(), whereJson, blLimit, 1);
				ProcessTimeRange(response, whereJson);
				string every = null;
				string mod = null;
				if (request.HistoryUseWindow && request.WindowValue > 0 && request.WindowUnit.HasValue && request.WindowMethod.HasValue)
				{
					every = request.WindowValue + GetInfluxUnit(request.WindowUnit.Value);
					mod = GetInfluxFunction(request.WindowMethod.Value);
				}
				await QueryDataFromArchivingAsync(response, curves, request.ArchivingDataLimit, every, mod);
			}
		}
		return response;
	}

	public async Task<QueryHistoryResponse> QueryHistoryAsync(QueryHistoryRequest request)
	{
		QueryHistoryResponse response = new QueryHistoryResponse();
		List<GetDataRequestFilters>? filters = request.Filters;
		if (filters != null && filters.Count > 0)
		{
			JArray jArray = ((request.FilterJson != null) ? JArray.Parse(request.FilterJson) : new JArray());
			(DateTime?, DateTime?) tuple = _historyDataSetProvider.BuildHistoryFilter(request.Filters);
			if (tuple.Item1.HasValue && tuple.Item1 != DateTime.MinValue)
			{
				jArray.Add(new JArray
				{
					"记录时间",
					">=",
					new JObject
					{
						{ "type", "date" },
						{
							"content",
							new JArray
							{
								"yyyy-MM-dd HH:mm:ss",
								tuple.Item1.Value.ToString("yyyy-MM-dd HH:mm:ss")
							}
						}
					}
				});
			}
			if (tuple.Item2 != DateTime.MaxValue)
			{
				jArray.Add(new JArray
				{
					"记录时间",
					"<=",
					new JObject
					{
						{ "type", "date" },
						{
							"content",
							new JArray
							{
								"yyyy-MM-dd HH:mm:ss",
								tuple.Item2.Value.ToString("yyyy-MM-dd HH:mm:ss")
							}
						}
					}
				});
			}
			request.FilterJson = JsonConvert.SerializeObject(jArray);
		}
		if (!IsEmpty(request.FilterJson))
		{
			IEnumerable<CurveDto> curves = null;
			if (request.CurveIds?.Any() ?? false)
			{
				curves = await _curveService.GetListAsync(request.CurveIds);
				request.CurveGroupIds = curves.Select((CurveDto e) => e.CurveGroupId).Distinct().ToList();
			}
			else if (request.CurveGroupIds?.Any() ?? false)
			{
				curves = await _curveService.GetByGroupIdsAsync(request.CurveGroupIds);
			}
			if ((curves?.Any() ?? false) && (request.CurveGroupIds?.Any() ?? false))
			{
				IEnumerable<CurveBusinessLabelDto> source = await _curveBusinessLabelService.GetByGroupIdsAsync(request.CurveGroupIds);
				await GetBusinessLabelRangeAsync(response, source.Where((CurveBusinessLabelDto e) => e.IsHistory).ToList(), source.Where((CurveBusinessLabelDto e) => e.IsAttachAnnotation).ToList(), request.FilterJson, null, request.BusinessLabelDataLimit);
				ProcessTimeRange(response, request.FilterJson);
				if (!request.OnlyGetTimeRange)
				{
					await QueryDataFromArchivingAsync(response, curves, request.ArchivingDataLimit);
				}
			}
		}
		return response;
	}

	public async Task<QueryColumnResult> QueryColumnAsync(int curveGroupId, string fieldName, int limit)
	{
		QueryColumnResult result = new QueryColumnResult
		{
			DataSetId = ServiceUtils.GetTableName(curveGroupId),
			Values = new List<object>()
		};
		if (await _curveGroupService.GetByIdAsync(curveGroupId) != null)
		{
			EBusinessLabelType? type = ((fieldName == "记录时间") ? new EBusinessLabelType?(EBusinessLabelType.Time) : _curveBusinessLabelService.Repository.AsQueryable().FirstOrDefault((CurveBusinessLabel e) => e.Name == fieldName)?.Type);
			if (type.HasValue)
			{
				Query query = new Query().From(result.DataSetId).Select(fieldName).Distinct()
					.Limit(limit);
				if (KnowsDbCode.IsSqlServer(_dataRuntimeConfig.EngineCode))
				{
					query.OrderBy(fieldName);
				}
				await foreach (DataRow item in GetBusinessLabelDatasAsync(query, recursion: false, null))
				{
					result.Values.Add(ServiceUtils.Convert(type, item[fieldName]));
				}
			}
		}
		return result;
	}

	private async Task GetBusinessLabelRangeAsync(QueryTrendDataBaseResponse response, IEnumerable<CurveBusinessLabelDto> labels, IEnumerable<CurveBusinessLabelDto> additionalLabels, string? whereJson, int? blLimit, int backTableLimit)
	{
		bool consecutiveResultSet = AllIsSearchTime(whereJson);
		List<CurveBusinessLabelDto> allLabels = new List<CurveBusinessLabelDto>();
		if (!consecutiveResultSet)
		{
			allLabels.AddRange(labels);
		}
		foreach (CurveBusinessLabelDto additionalLabel in additionalLabels)
		{
			if (!allLabels.Any((CurveBusinessLabelDto e) => e.Name == additionalLabel.Name))
			{
				allLabels.Add(additionalLabel);
			}
		}
		if (!allLabels.Any())
		{
			return;
		}
		try
		{
			Dictionary<CurveBusinessLabelDto, List<AdditionalLabelDto>> additionalLabelInfos = new Dictionary<CurveBusinessLabelDto, List<AdditionalLabelDto>>();
			if (blLimit.HasValue)
			{
				blLimit++;
			}
			List<BLDataTimeRangeDto> bLDateTimeRange = new List<BLDataTimeRangeDto>();
			List<int> list = (from label in labels.Concat(additionalLabels)
				select label.CurveGroupId).Distinct().ToList();
			foreach (int groupId in list)
			{
				List<CurveBusinessLabelDto> list2 = allLabels.Where((CurveBusinessLabelDto e) => e.CurveGroupId == groupId).ToList();
				if (list2.Count == 0)
				{
					continue;
				}
				List<CurveBusinessLabelDto> sourceGroupLabels = labels.Where((CurveBusinessLabelDto e) => e.CurveGroupId == groupId).ToList();
				Dictionary<CurveBusinessLabelDto, List<AdditionalLabelDto>> groupAdditionalLabelInfos = additionalLabels.Where((CurveBusinessLabelDto e) => e.CurveGroupId == groupId).ToDictionary((CurveBusinessLabelDto e) => e, (CurveBusinessLabelDto v) => new List<AdditionalLabelDto>());
				bLDateTimeRange = await GetGroupBusinessLabelRangeAsync(response.SqlDebugInfos, list2, sourceGroupLabels, groupAdditionalLabelInfos, consecutiveResultSet, whereJson, blLimit, backTableLimit);
				if (!groupAdditionalLabelInfos.Any())
				{
					continue;
				}
				foreach (KeyValuePair<CurveBusinessLabelDto, List<AdditionalLabelDto>> item in groupAdditionalLabelInfos)
				{
					additionalLabelInfos[item.Key] = item.Value;
				}
			}
			response.BLDateTimeRange = bLDateTimeRange;
			response.AdditionalLabelInfo = additionalLabelInfos;
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "GetBusinessLabelRange");
		}
	}

	private async Task<List<BLDataTimeRangeDto>> GetGroupBusinessLabelRangeAsync(SqlDebugInfos sqlDebugInfos, List<CurveBusinessLabelDto> groupLabels, List<CurveBusinessLabelDto> sourceGroupLabels, Dictionary<CurveBusinessLabelDto, List<AdditionalLabelDto>> additionalLabelInfos, bool consecutiveResultSet, string? whereJson, int? blLimit, int backTableLimit)
	{
		List<BLDataTimeRangeDto> results = new List<BLDataTimeRangeDto>();
		string previousValue = null;
		IAsyncEnumerable<DataRow> asyncEnumerable = QueryBLDatasAsync(groupLabels.First().CurveGroupId, whereJson, groupLabels, sqlDebugInfos);
		BLDataTimeRangeDto result = null;
		await foreach (DataRow item in asyncEnumerable)
		{
			DateTime dateTime = Convert.ToDateTime(item["记录时间"]);
			long id;
			string text;
			if (!consecutiveResultSet && sourceGroupLabels.Any())
			{
				id = (long)item["_id"];
				text = string.Join(",", sourceGroupLabels.Select((CurveBusinessLabelDto e) => e.Name + ":" + ServiceUtils.Convert(e.Type, item[e.Name])));
				if (!consecutiveResultSet)
				{
					long num = id;
					BLDataTimeRangeDto? bLDataTimeRangeDto = results.LastOrDefault();
					if (num != ((bLDataTimeRangeDto != null) ? new long?(bLDataTimeRangeDto.MinId - 1) : ((long?)null)))
					{
						goto IL_0238;
					}
				}
				if (!(previousValue == text))
				{
					goto IL_0238;
				}
				result.From = dateTime;
				result.MinId = id;
				goto IL_02bb;
			}
			goto IL_02f9;
			IL_02f9:
			foreach (CurveBusinessLabelDto key in additionalLabelInfos.Keys)
			{
				object obj = item[key.Name];
				AdditionalLabelDto additionalLabelDto = additionalLabelInfos[key].LastOrDefault();
				if (additionalLabelDto == null || additionalLabelDto.Value?.ToString() != obj?.ToString())
				{
					additionalLabelInfos[key].Add(new AdditionalLabelDto
					{
						DateTime = dateTime,
						Value = obj
					});
				}
				else
				{
					additionalLabelDto.DateTime = dateTime;
				}
			}
			continue;
			IL_0238:
			result = new BLDataTimeRangeDto
			{
				MaxId = id,
				MinId = id,
				Data = text,
				From = dateTime,
				To = results.LastOrDefault((BLDataTimeRangeDto e) => consecutiveResultSet || e.MinId == id + 1)?.From
			};
			results.Add(result);
			goto IL_02bb;
			IL_02bb:
			if (!blLimit.HasValue || results.Count != blLimit)
			{
				previousValue = text;
				goto IL_02f9;
			}
			break;
		}
		if (!consecutiveResultSet)
		{
			long? minId = (results.Any() ? new long?(results.Min((BLDataTimeRangeDto e) => e.MinId)) : ((long?)null));
			DataRow previousFitItem = await QueryPreviousBLDataAsync(groupLabels.First().CurveGroupId, whereJson, whereJson, groupLabels, minId, sqlDebugInfos);
			DataRow dataRow = await QueryPreviousBLDataAsync(groupLabels.First().CurveGroupId, null, (!minId.HasValue) ? whereJson : null, groupLabels, minId, sqlDebugInfos);
			if (previousFitItem != null && dataRow != null && (long)dataRow["_id"] == (long)previousFitItem["_id"])
			{
				results.Add(new BLDataTimeRangeDto
				{
					MaxId = (long)previousFitItem["_id"],
					MinId = (long)previousFitItem["_id"],
					Data = string.Join(",", groupLabels.Select((CurveBusinessLabelDto e) => e.Name + ":" + ServiceUtils.Convert(e.Type, previousFitItem[e.Name]))),
					From = (DateTime)previousFitItem["记录时间"],
					To = results.LastOrDefault()?.From
				});
			}
			if (blLimit.HasValue)
			{
				results = results.Take(blLimit.Value - 1).ToList();
			}
			List<BLDataTimeRangeDto> list = results.Where((BLDataTimeRangeDto e) => !e.To.HasValue).Take(backTableLimit).ToList();
			if (list.Any())
			{
				TaskPool.RunDisOrder(list, async (BLDataTimeRangeDto emptyTo) =>
				{
					DataRow dataRow2 = await QueryNextBLDataAsync(groupLabels.First().CurveGroupId, emptyTo.MaxId.Value, sqlDebugInfos);
					if (dataRow2 != null)
					{
						emptyTo.To = (DateTime)dataRow2["记录时间"];
					}
				}, ParallelCount);
				list.ForEach((BLDataTimeRangeDto e) =>
				{
					e.To = e.To ?? DateTime.Now;
				});
			}
			int num2 = results.IndexOf(results.FirstOrDefault((BLDataTimeRangeDto e) => !e.To.HasValue));
			if (num2 != -1)
			{
				results = results.Take(num2).ToList();
			}
		}
		return results;
	}

	private void ProcessTimeRange(QueryTrendDataBaseResponse response, string? whereJson)
	{
		_historyDataSetProviderHelper.GetHistoryWhereItems(whereJson, out var _, out var _, out var leftTime, out var rightTime, out var _, out var leftEquals, out var rightEquals);
		if (!leftEquals && leftTime != DateTime.MinValue)
		{
			leftTime = leftTime.AddSeconds(1.0);
		}
		if (!rightEquals && rightTime != DateTime.MaxValue)
		{
			rightTime = rightTime.AddSeconds(-1.0);
		}
		response.ArchivingDataTimeRange = new List<ArchivingTimeRangeDto>();
		if (AllIsSearchTime(whereJson) && (leftTime != DateTime.MinValue || rightTime != DateTime.MaxValue))
		{
			response.ArchivingDataTimeRange.Add(new ArchivingTimeRangeDto
			{
				From = leftTime,
				To = rightTime
			});
			return;
		}
		List<BLDataTimeRangeDto>? bLDateTimeRange = response.BLDateTimeRange;
		if (bLDateTimeRange == null || !bLDateTimeRange.Any())
		{
			return;
		}
		ArchivingTimeRangeDto archivingTimeRangeDto = null;
		foreach (BLDataTimeRangeDto item in response.BLDateTimeRange)
		{
			if (archivingTimeRangeDto != null)
			{
				DateTime value = archivingTimeRangeDto.From;
				DateTime? to = item.To;
				if (!(value != to))
				{
					value = archivingTimeRangeDto.From;
					to = item.To;
					if (value == to)
					{
						archivingTimeRangeDto.From = item.From;
					}
					continue;
				}
			}
			archivingTimeRangeDto = new ArchivingTimeRangeDto
			{
				From = item.From,
				To = item.To.Value
			};
			response.ArchivingDataTimeRange.Add(archivingTimeRangeDto);
		}
		response.ArchivingDataTimeRange.ForEach((ArchivingTimeRangeDto e) =>
		{
			if (e.To != e.From)
			{
				e.To = e.To.AddSeconds(-1.0);
			}
			if (leftTime > e.From)
			{
				e.From = leftTime;
			}
			if (rightTime < e.To)
			{
				e.To = rightTime;
			}
		});
	}

	private async Task QueryDataFromArchivingAsync(QueryTrendDataBaseResponse response, IEnumerable<CurveDto> curves, int limit, string? every = null, string? mod = null)
	{
		Dictionary<string, SortedDictionary<DateTime, object?>> tmpResult = new Dictionary<string, SortedDictionary<DateTime, object>>();
		List<VariableInfo> tags = _varService.GetTag(curves.Collect((CurveDto e) => e.TagName)).ToList();
		Dictionary<long, ArchiveSetting> dictionary = await _historicArchiveService.GetArchiveSettingAsync(((IEnumerable<VariableInfo>)tags).Select((Func<VariableInfo, long>)((VariableInfo x) => x.Id)));
		Dictionary<string, bool> needFill = new Dictionary<string, bool>();
		response.Settings = new Dictionary<string, ArchiveSetting>();
		foreach (VariableInfo item in tags)
		{
			needFill[item.Name] = dictionary.TryGetValue(item.Id, out var value) && value != null && value.ArchiveType == ArchiveType.变化记录;
			response.Settings[item.Name] = value;
		}
		var list = (from tag in tags
			from timeRange in response.ArchivingDataTimeRange
			select new
			{
				tag = tag,
				timeRange = timeRange,
				field = _historyDataSetProvider.GetColumn(tag.Id.ToString())
			}).ToList();
		list.ForEach(e =>
		{
			tmpResult[e.tag.Name] = new SortedDictionary<DateTime, object>();
		});
		TaskPool.RunOrder(list, async task =>
		{
			if (tmpResult[task.tag.Name].Count < limit)
			{
				using DbDataReader reader = QueryVariables(task.tag.Id, task.field, task.timeRange.From, task.timeRange.To, limit, needFill[task.tag.Name], every, mod, response.SqlDebugInfos);
				if (reader == null)
				{
					return;
				}
				while (await reader.ReadAsync())
				{
					DateTime key = (DateTime)reader["_time"];
					object value4 = reader["_value"];
					lock (tmpResult[task.tag.Name])
					{
						tmpResult[task.tag.Name][key] = value4;
					}
				}
			}
		}, null, ParallelCount);
		response.ArchivingData = (from x in tmpResult.SelectMany((KeyValuePair<string, SortedDictionary<DateTime, object>> x) => x.Value.Keys).Distinct()
			orderby x
			select x).Take(limit).ToDictionary((DateTime x) => x, (DateTime x) => new Dictionary<string, object>());
		foreach (KeyValuePair<string, SortedDictionary<DateTime, object>> kv in tmpResult)
		{
			List<CurveDto> list2 = curves.Where((CurveDto e) => e.TagName == kv.Key).ToList();
			if (needFill[kv.Key])
			{
				KeyValuePair<DateTime, object>[] array = kv.Value.ToArray();
				int num = 0;
				object value2 = null;
				foreach (KeyValuePair<DateTime, Dictionary<string, object>> archivingDatum in response.ArchivingData)
				{
					for (; num < array.Length && archivingDatum.Key >= array[num].Key; num++)
					{
						value2 = array[num].Value;
					}
					foreach (CurveDto item2 in list2)
					{
						archivingDatum.Value[item2.Name] = value2;
					}
				}
				continue;
			}
			foreach (KeyValuePair<DateTime, object> item3 in kv.Value)
			{
				if (!response.ArchivingData.TryGetValue(item3.Key, out Dictionary<string, object> value3))
				{
					continue;
				}
				foreach (CurveDto item4 in list2)
				{
					value3[item4.Name] = item3.Value;
				}
			}
		}
	}

	private bool AllIsSearchTime(string? whereJson)
	{
		if (!IsEmpty(whereJson))
		{
			return JArray.Parse(whereJson).All((JToken ja) => ja[0].ToString() == "记录时间");
		}
		return false;
	}

	private bool IsEmpty(string? whereJson)
	{
		if (!string.IsNullOrWhiteSpace(whereJson))
		{
			return !JArray.Parse(whereJson).Any();
		}
		return true;
	}

	private DbDataReader? QueryVariables(int tagId, string field, DateTime beginTime, DateTime endTime, int take, bool compensate, string? every, string? mod, SqlDebugInfos sqlDebugInfos)
	{
		if (_variableTimingDataServiceBox.TimeSeriesOperator == null)
		{
			return null;
		}
		Guid? translationId = sqlDebugInfos?.Start();
		DbDataReader result = _variableTimingDataServiceBox.TimeSeriesOperator.QueryVariables(new string[1] { tagId.ToString() }, field, beginTime, (endTime == DateTime.MaxValue) ? ((DateTime?)null) : new DateTime?(endTime), 0, take, compensate, every, mod, out string ql);
		sqlDebugInfos?.Stop(translationId, ql);
		return result;
	}

	private async IAsyncEnumerable<DataRow> QueryBLDatasAsync(int curGroupId, string? whereJson, IEnumerable<CurveBusinessLabelDto> curveBLs, SqlDebugInfos sqlDebugInfos)
	{
		Query query = new Query().Select(curveBLs.Select((CurveBusinessLabelDto e) => e.Name).Concat(new string[2] { "_id", "记录时间" })).Distinct().From(ServiceUtils.GetTableName(curGroupId));
		if (!IsEmpty(whereJson))
		{
			query = query.WhereRaw(_aggregationQueryConditionConverter.GenerateQueryCondition(whereJson, null));
		}
		query = query.OrderByDesc("_id").Limit(EachRoundCount);
		await foreach (DataRow item in GetBusinessLabelDatasAsync(query, recursion: true, sqlDebugInfos))
		{
			yield return item;
		}
	}

	private async Task<DataRow?> QueryNextBLDataAsync(int curGroupId, long blId, SqlDebugInfos? sqlDebugInfos)
	{
		Query query = new Query().Select("_id", "记录时间").From(ServiceUtils.GetTableName(curGroupId)).Where("_id", ">", blId)
			.OrderBy("_id")
			.Limit(1);
		await using (IAsyncEnumerator<DataRow> asyncEnumerator = GetBusinessLabelDatasAsync(query, recursion: false, sqlDebugInfos).GetAsyncEnumerator())
		{
			if (await asyncEnumerator.MoveNextAsync())
			{
				return asyncEnumerator.Current;
			}
		}
		return null;
	}

	private async Task<DataRow?> QueryPreviousBLDataAsync(int curGroupId, string? whereJson, string? whereJsonDt, IEnumerable<CurveBusinessLabelDto> curveBLs, long? blId, SqlDebugInfos? sqlDebugInfos)
	{
		string text = null;
		if (!string.IsNullOrWhiteSpace(whereJson))
		{
			IEnumerable<JToken> enumerable = from ja in JArray.Parse(whereJson)
				where ja[0].ToString() != "记录时间"
				select ja;
			text = (enumerable.Any() ? JsonConvert.SerializeObject(enumerable) : null);
		}
		Query query = new Query().Select(curveBLs.Select((CurveBusinessLabelDto e) => e.Name).Concat(new string[2] { "_id", "记录时间" })).From(ServiceUtils.GetTableName(curGroupId)).OrderByDesc("_id")
			.Limit(1);
		if (!string.IsNullOrWhiteSpace(text))
		{
			query = query.WhereRaw(_aggregationQueryConditionConverter.GenerateQueryCondition(text, null));
		}
		if (blId.HasValue)
		{
			query = query.Where("_id", "<", blId);
		}
		else if (whereJsonDt != null)
		{
			_historyDataSetProviderHelper.GetHistoryWhereItems(whereJsonDt, out var _, out var _, out var leftTime, out var _, out var _, out var leftEquals, out var _);
			query = query.Where("记录时间", leftEquals ? "<" : "<=", $"{leftTime:yyyy-MM-dd HH:mm:ss}");
		}
		await using (IAsyncEnumerator<DataRow> asyncEnumerator = GetBusinessLabelDatasAsync(query, recursion: false, sqlDebugInfos).GetAsyncEnumerator())
		{
			if (await asyncEnumerator.MoveNextAsync())
			{
				return asyncEnumerator.Current;
			}
		}
		return null;
	}

	private async IAsyncEnumerable<DataRow> GetBusinessLabelDatasAsync(Query query, bool recursion, SqlDebugInfos? sqlDebugInfos)
	{
		QueryExecuteContext executeContext = new QueryExecuteContext();
		executeContext.SetDataConverter(new QueryDataRowConverter());
		using DbConnection dbc = await GetDbConnectionAsync();
		KataSQLQueryExecuter executer = new KataSQLQueryExecuter(dbc, _compiler, logger);
		Guid? tranId = sqlDebugInfos?.Start();
		IQueryResult queryResult = await executer.ExecuteAsync(query, executeContext);
		sqlDebugInfos?.Stop(tranId, queryResult.TranslateResult.QueryString, queryResult.TranslateResult.Args);
		while (queryResult.Count > 0)
		{
			DataRow last = null;
			foreach (DataRow item in queryResult)
			{
				last = item;
				yield return item;
			}
			if (recursion)
			{
				Query query2 = query.Clone().Where("_id", "<", last["_id"]);
				tranId = sqlDebugInfos?.Start();
				queryResult = await executer.ExecuteAsync(query2, executeContext);
				sqlDebugInfos?.Stop(tranId, queryResult.TranslateResult.QueryString, queryResult.TranslateResult.Args);
				continue;
			}
			break;
		}
	}

	private async Task<DbConnection> GetDbConnectionAsync()
	{
		IDataRuntimeConfig dataRuntimeConfig = _dataRuntimeConfig;
		return dataRuntimeConfig.GetDbConnection(await _projectAccessor.GetDBNameAsync());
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
}
