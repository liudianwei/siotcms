using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.DataPersistence;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.DataPersistence.Export.NPOI;
using CMS.Unit.Data.Abstractions;
using CMS.Unit.Data.Abstractions.DataSetProviders;
using CMS.Unit.Data.Abstractions.DataSetProviders.Models;
using CMS.Unit.Data.Core.Services;
using CMS.Unit.Data.Models.DataSetProviders;
using CMS.Unit.Data.Services;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.MultipleLanguage.Abstractions;
using CMS.Unit.MultipleLanguage.Models;
using Microsoft.Extensions.Logging;
using NPOI.SS.UserModel;

namespace CMS.Unit.Data;

public class DataService : IDataService
{
	private readonly IDataSetProviderFactory _dataSetProviderFactory;

	private readonly IMultipleLanguageService _multipleLanguageService;

	private readonly IFilingTableService _filingTableService;

	private readonly IAggregateTableService _aggregateTableService;

	private readonly DBHelper _dbHelper;

	private readonly ILanguageRoot _languageRoot;

	private ILogger logger;

	public DataService(IDataSetProviderFactory dataSetProviderFactory, IMultipleLanguageService multipleLanguageService, IFilingTableService filingTableService, IAggregateTableService aggregateTableService, DBHelper dbHelper, ILanguageRoot languageRoot, ILogger<DataService> logger)
	{
		_dataSetProviderFactory = dataSetProviderFactory;
		_multipleLanguageService = multipleLanguageService;
		_filingTableService = filingTableService;
		_aggregateTableService = aggregateTableService;
		_dbHelper = dbHelper;
		_languageRoot = languageRoot;
		this.logger = logger;
	}

	public IEnumerable<DataSetProviderDto> GetProviderDtos()
	{
		return _dataSetProviderFactory.GetProviderDtos();
	}

	public async Task<IEnumerable<DataSetNode>> GetDataSetTreeAsync(string? key = null)
	{
		return await _dataSetProviderFactory.GetDataSetTreeAsync(key);
	}

	public async Task<IEnumerable<DataFieldDto>> GetDataFieldsAsync(string? key, string dataSetId)
	{
		return await _dataSetProviderFactory.GetDataFieldsAsync(key, dataSetId);
	}

	public async Task<MigratorTypeInfo> GetMigratorTypeInfoAsync(GetProviderDataRequest request)
	{
		return await _dataSetProviderFactory.GetMigratorTypeInfoAsync(request);
	}

	public async Task<IEnumerable<IDictionary<string, object?>>?> QueryOriginalAsync(GetOriginalDataRequest request)
	{
		return await _dataSetProviderFactory.QueryOriginalAsync(request.ProviderKey, request.DataSetId, request.Limit ?? 1000);
	}

	public async Task<GetDataResultBack?> QueryDataAsync(GetProviderDataRequest request, Utf8JsonWriter writer, string lang)
	{
		if (request.PageIndex <= 0)
		{
			request.PageIndex = 1;
		}
		request.UpdateRange();
		if (!request.WindowNoApplyAllMeasures)
		{
			request.WindowApplyAllMeasure();
		}
		return await _dataSetProviderFactory.QueryDataAsync(request, (MigratorTypeInfo opt, QueryExecuteContext ctx) =>
		{
			List<FieldSettings> fieldSettings = GetFieldSettings(request.GetFieldSettings(), opt.GetHandleTypeOrUnknow, opt.FormatTime);
			Stopwatch stopwatch = Stopwatch.StartNew();
			InitializeMultiLanguageSettings(request, fieldSettings);
			logger.LogInformation("多语言：" + stopwatch.ElapsedMilliseconds);
			if (request.IsRealTimeOrHistory)
			{
				if (request.Dimensions.Length != 0)
				{
					request.Dimensions[0].Id = "_time";
					request.Dimensions[0].FieldName = "_time";
				}
				fieldSettings.Add(new FieldSettings
				{
					Id = "_time",
					Name = "记录时间",
					ReplaceName = "_time",
					TimeFormat = request.Dimensions.FirstOrDefault()?.TimeFormat,
					HandleType = GetHandle(request.Dimensions.FirstOrDefault()?.TimeFormat),
					DateTimeFormat = FieldSettings.GetDateTimeFormatter(GetHandle(request.Dimensions.FirstOrDefault()?.TimeFormat))
				});
			}
			ctx.SetDataConverter(new QueryJsonConverter(writer, request, fieldSettings, _multipleLanguageService, lang)
			{
				IsHistory = request.IsRealTimeOrHistory
			});
		});
	}

	public async Task<WebQueryMulityResult> QueryMulityAsync(ProviderMultipleQueryRequest multipleQuery)
	{
		return await _dataSetProviderFactory.QueryMulityAsync(multipleQuery);
	}

	public async Task<QueryColumnResult?> QueryColumnAsync(string? key, string tableId, string fieldName, int? limit, bool distinct)
	{
		QueryColumnResult result = await _dataSetProviderFactory.QueryColumnAsync(key, tableId, fieldName, limit, distinct);
		QueryColumnResult queryColumnResult = result;
		queryColumnResult.IsMultipleLanguage = await IsMultipleLanguageFieldAsync(tableId, fieldName);
		return result;
	}

	public async Task<IEnumerable<IDictionary<string, string?>>> SelectAsync(GetProviderDataRequest request)
	{
		return await _dataSetProviderFactory.SelectAsync(request);
	}

	public async Task<int> InsertAsync(string? key, string dataSetId, IDictionary<string, string?> data)
	{
		return await _dataSetProviderFactory.InsertAsync(key, dataSetId, data);
	}

	public async Task<int> UpdateAsync(UpdateProviderRequest request)
	{
		return await _dataSetProviderFactory.UpdateAsync(request);
	}

	public async Task<int> DeleteAsync(GetProviderDataRequest request)
	{
		return await _dataSetProviderFactory.DeleteAsync(request);
	}

	public async Task ExportQueryAsync(GetProviderDataRequest request, TextWriter writer)
	{
		IEnumerable<IDictionary<string, string?>> data = await SelectAsync(request);
		List<MigratorFieldInfo> fields = (await _dataSetProviderFactory.GetDataFieldsAsync(request.ProviderKey, request.DataSetId)).Select((DataFieldDto o) => new MigratorFieldInfo(o.Id, o.Name, o.FieldType, HandleType.Unknow)).ToList();
		await _dbHelper.ExportQueryAsync(data, fields, writer);
	}

	public async Task<QueryExcelResultBase> QueryExcelAsync(object input, GetProviderDataRequest[] requests, ToExcelMode mode, string lang)
	{
		List<ViewText> multipleLanguages = await _multipleLanguageService.GetMultipleLanguagesAsync(lang, true);
		switch (mode)
		{
		case ToExcelMode.MiniExcel:
		{
			DataSet ds2 = (DataSet)input;
			List<GetDataResultBack?> backs = new List<GetDataResultBack>(requests.Length);
			foreach (GetProviderDataRequest request3 in requests)
			{
				List<GetDataResultBack?> list = backs;
				list.Add(await _dataSetProviderFactory.QueryDataAsync(request3, (MigratorTypeInfo opt, QueryExecuteContext ctx) =>
				{
					if (_dataSetProviderFactory.GetProvider(request3.ProviderKey, request3.DataSetId).Key == "history" && !request3.NoDimensions)
					{
						request3.Measures.Insert(0, new SaveDataConfigMeasure
						{
							Id = "_time",
							FieldName = "记录时间",
							ReplaceId = "_time"
						});
					}
					int startIndex = 0;
					if (request3.Dimensions.All((DimensionConfig x) => x.IgnoreReturn))
					{
						startIndex = 1;
					}
					List<FieldSettings> fieldSettings = GetFieldSettings(request3.GetFieldSettings(), opt.GetHandleTypeOrUnknow, opt.FormatTime);
					InitializeMultiLanguageSettings(request3, fieldSettings);
					ctx.SetDataConverter(new DataSetQueryDataTranslationConverter(request3.SheetName, fieldSettings, ds2, multipleLanguages)
					{
						StartIndex = startIndex,
						UseReplaceName = request3.IsRealTimeOrHistory
					});
				}, ReplyNameModes.FieldNameOrAlias));
			}
			return new QueryExcelResult((from x in requests
				where !x.IsRealTimeOrHistory
				select x.SheetName).ToList(), backs, ds2);
		}
		case ToExcelMode.NPOI:
		{
			QueryExcelInput ds = (QueryExcelInput)input;
			List<GetDataResultBack?> backs = new List<GetDataResultBack>(requests.Length);
			foreach (GetProviderDataRequest request2 in requests)
			{
				List<GetDataResultBack?> list = backs;
				list.Add(await _dataSetProviderFactory.QueryDataAsync(request2, (MigratorTypeInfo opt, QueryExecuteContext ctx) =>
				{
					if (_dataSetProviderFactory.GetProvider(request2.ProviderKey, request2.DataSetId).Key == "history" && !request2.NoDimensions)
					{
						request2.Measures.Insert(0, new SaveDataConfigMeasure
						{
							Id = "_time",
							FieldName = "记录时间",
							ReplaceId = "_time"
						});
					}
					List<FieldSettings> fieldSettings = GetFieldSettings(request2.GetFieldSettings(), opt.GetHandleTypeOrUnknow, opt.FormatTime);
					InitializeMultiLanguageSettings(request2, fieldSettings);
					ISheet sheet = ds.Workbook.GetSheet(request2.SheetName);
					if (sheet == null)
					{
						sheet = ds.Workbook.CreateSheet(request2.SheetName);
					}
					ds.StartRowMap.TryGetValue(request2.SheetName, out var value);
					CMSTableOptions options = null;
					if (request2.TableConfig != null)
					{
						options = CMSTableOptions.FromWebJson(request2.TableConfig);
					}
					NPOIDataTranslationConverter nPOIDataTranslationConverter = new NPOIDataTranslationConverter(ds.Workbook, sheet, value + 1, fieldSettings, multipleLanguages, _languageRoot)
					{
						Options = options,
						MergeResults = ctx.MergeResults,
						Request = request2
					};
					nPOIDataTranslationConverter.UseReplaceName = request2.IsRealTimeOrHistory;
					ctx.SetDataConverter(nPOIDataTranslationConverter);
				}, ReplyNameModes.FieldNameOrAlias));
			}
			return new NPOIQueryExcelResult(backs, ds.Workbook);
		}
		case ToExcelMode.Csv:
		{
			List<GetDataResultBack?> backs = new List<GetDataResultBack>(requests.Length);
			CsvQueryExcelResult res = new CsvQueryExcelResult(backs);
			foreach (GetProviderDataRequest request in requests)
			{
				List<GetDataResultBack?> list = backs;
				list.Add(await _dataSetProviderFactory.QueryDataAsync(request, (MigratorTypeInfo opt, QueryExecuteContext ctx) =>
				{
					if (request.IsRealTimeOrHistory && !request.NoDimensions)
					{
						request.Measures.Insert(0, new SaveDataConfigMeasure
						{
							Id = "_time",
							FieldName = "记录时间",
							ReplaceId = "_time"
						});
					}
					int startRow = 0;
					if (request.Dimensions.All((DimensionConfig x) => x.IgnoreReturn))
					{
						startRow = 1;
					}
					List<FieldSettings> fieldSettings = GetFieldSettings(request.GetFieldSettings(), opt.GetHandleTypeOrUnknow, opt.FormatTime);
					InitializeMultiLanguageSettings(request, fieldSettings);
					ctx.SetDataConverter(new CsvDataTranslationConverter(res.Writer, startRow, fieldSettings, multipleLanguages)
					{
						UseReplaceName = request.IsRealTimeOrHistory
					});
				}, ReplyNameModes.FieldNameOrAlias));
			}
			return res;
		}
		default:
			throw new NotSupportedException();
		}
	}

	private List<FieldSettings> GetFieldSettings(List<FieldSettings> settings, Func<string, HandleType> handleTypeFetcher, Func<string, DateTime, string> dateTimeFormat)
	{
		foreach (FieldSettings item in settings)
		{
			HandleType handleType = handleTypeFetcher(item.Name);
			item.TimeFormatFetcher = dateTimeFormat;
			if (!string.IsNullOrEmpty(item.TimeFormat))
			{
				item.DateTimeFormat = (Utf8JsonWriter writer, string name, DateTime dt) =>
				{
					string value = dt.ToString(item.TimeFormat);
					writer.WriteString(name, value);
				};
				continue;
			}
			switch (handleType)
			{
			case HandleType.按年:
				item.HandleType = TimePartHandleType.Year;
				break;
			case HandleType.按月:
				item.HandleType = TimePartHandleType.YearToMonth;
				break;
			case HandleType.按日:
				item.HandleType = TimePartHandleType.YearToDay;
				break;
			case HandleType.按时:
				item.HandleType = TimePartHandleType.YearToHour;
				break;
			case HandleType.按分:
				item.HandleType = TimePartHandleType.YearToMinute;
				break;
			case HandleType.按周:
				item.HandleType = TimePartHandleType.YearToMinute;
				break;
			case HandleType.按季:
				item.HandleType = TimePartHandleType.YearToMinute;
				break;
			default:
				item.HandleType = GetHandle(item.TimeFormat);
				break;
			}
			item.DateTimeFormat = FieldSettings.GetDateTimeFormatter(item.HandleType);
		}
		return settings;
	}

	private TimePartHandleType GetHandle(string formatter)
	{
		return formatter switch
		{
			"yyyy" => TimePartHandleType.Year, 
			"yyyy-MM" => TimePartHandleType.YearToMonth, 
			"yyyy-MM-dd" => TimePartHandleType.YearToDay, 
			"yyyy-MM-dd HH" => TimePartHandleType.YearToHour, 
			"yyyy-MM-dd HH:mm" => TimePartHandleType.YearToMinute, 
			"yyyy-MM-dd HH:mm:ss" => TimePartHandleType.YearToSecond, 
			"yyyy-MM-dd HH:mm:ss.fff" => TimePartHandleType.YearToMillisecond, 
			"MM" => TimePartHandleType.Month, 
			"MM-dd" => TimePartHandleType.MonthToDay, 
			"dd" => TimePartHandleType.Day, 
			"HH" => TimePartHandleType.Hour, 
			"HH:mm" => TimePartHandleType.HourToMinute, 
			"HH:mm:ss" => TimePartHandleType.HourToSecond, 
			"HH:mm:ss.fff" => TimePartHandleType.HourToMillisecond, 
			"mm" => TimePartHandleType.Minute, 
			"mm:ss" => TimePartHandleType.MinuteToSecond, 
			"mm:ss.fff" => TimePartHandleType.MinuteToMillisecond, 
			"ss" => TimePartHandleType.Second, 
			"ss.fff" => TimePartHandleType.SecondToMillisecond, 
			"fff" => TimePartHandleType.Millisecond, 
			_ => TimePartHandleType.YearToSecond, 
		};
	}

	private void InitializeMultiLanguageSettings(GetDataRequest request, List<FieldSettings> settings)
	{
		if (!Guid.TryParse(request.DataSetId, out var result))
		{
			return;
		}
		try
		{
			List<FilingTableField> result2 = _filingTableService.GetFilingTableFieldsAsync(result, queryHeader: false, throwEx: false).GetAwaiter().GetResult();
			if (result2 != null)
			{
				foreach (FieldSettings setting in settings)
				{
					FilingTableField filingTableField = result2?.FirstOrDefault((FilingTableField x) => x.FieldName == setting.Name || x.Id == setting.Id);
					if (filingTableField != null)
					{
						setting.IsMultipleLanguage = filingTableField.IsMultipleLanguage;
					}
				}
				return;
			}
		}
		catch (Exception)
		{
		}
		List<AggregateTableField> result3 = _aggregateTableService.GetAggregateTableFieldsAsync(result, queryHeader: false).GetAwaiter().GetResult();
		foreach (FieldSettings setting2 in settings)
		{
			AggregateTableField aggregateTableField = result3.FirstOrDefault((AggregateTableField x) => x.FieldName == setting2.Name || x.Id == setting2.Id);
			if (aggregateTableField != null)
			{
				setting2.IsMultipleLanguage = aggregateTableField.IsMultipleLanguage;
			}
		}
	}

	private async Task<bool> IsMultipleLanguageFieldAsync(string tableId, string fieldName)
	{
		if (!Guid.TryParse(tableId, out var guid))
		{
			return false;
		}
		try
		{
			return (await _filingTableService.GetFilingTableFieldsAsync(guid, queryHeader: false)).FirstOrDefault((FilingTableField x) => x.FieldName == fieldName || x.Id == fieldName)?.IsMultipleLanguage ?? false;
		}
		catch (Exception)
		{
		}
		return (await _aggregateTableService.GetAggregateTableFieldsAsync(guid, queryHeader: false)).FirstOrDefault((AggregateTableField x) => x.FieldName == fieldName || x.Id == fieldName)?.IsMultipleLanguage ?? false;
	}
}
