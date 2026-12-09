using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class GetDataRequest
{
	private Dictionary<string, string> cacheKeyNameMap;

	private Dictionary<DataFieldIdentity, DataFieldInfo> datafieldMap;

	public string DataSetId { get; set; }

	public string? SheetName { get; set; }

	public DimensionConfig[]? Dimensions { get; set; }

	public List<SaveDataConfigMeasure>? Measures { get; set; }

	public List<GetDataRequestFilters>? Filters { get; set; }

	public List<SortField>? SortFields { get; set; }

	public int? Limit { get; set; }

	public int? DataLimit { get; set; }

	public int? Skip { get; set; }

	public bool Total { get; set; }

	public int? PageSize { get; set; }

	public int? PageIndex { get; set; }

	public List<List<string>>? ControlStrings { get; set; }

	public string[]? InsertImages { get; set; }

	public bool ExportControl { get; set; }

	public bool ExportImage { get; set; }

	public bool ExportTable { get; set; }

	public bool IsExport { get; set; }

	public bool ReturnWithRepl { get; set; } = true;

	public bool IsCache { get; set; }

	public bool Explain { get; set; }

	public DateTime? HistoryStartTime { get; set; }

	public DateTime? HistoryEndtime { get; set; }

	public string? WhereJson { get; set; }

	public List<TimeRange>? HistoryTimeRanges { get; set; }

	public ExportAppend? ExcelData { get; set; }

	public bool HistoryRawData { get; set; }

	public bool HistoryUseWindow { get; set; }

	public int WindowValue { get; set; } = 1;

	public WindowUnits? WindowUnit { get; set; }

	public AggregationMode WindowMethod { get; set; }

	public bool WindowNoApplyAllMeasures { get; set; }

	public bool CreateEmptyWindow { get; set; }

	public bool IsRealTimeOrHistory
	{
		get
		{
			if (!SpecialDatasetName.IsRealTime(DataSetId))
			{
				return SpecialDatasetName.IsHistory(DataSetId);
			}
			return true;
		}
	}

	public bool Csv { get; set; }

	public JsonObject? TableConfig { get; set; }

	public bool NoAggregation { get; set; }

	public bool NoDimensions { get; set; }

	public void WindowApplyAllMeasure()
	{
		if (Measures == null)
		{
			return;
		}
		foreach (SaveDataConfigMeasure measure in Measures)
		{
			measure.WindowValue = WindowValue;
			measure.WindowUnit = WindowUnit;
			measure.WindowMethod = WindowMethod;
		}
	}

	public List<FieldSettings> GetFieldSettings()
	{
		List<FieldSettings> list = new List<FieldSettings>();
		if (Dimensions != null && !IsRealTimeOrHistory)
		{
			for (int i = 0; i < Dimensions.Length; i++)
			{
				DimensionConfig dimensionConfig = Dimensions[i];
				if (!dimensionConfig.IgnoreReturn)
				{
					FieldSettings item = new FieldSettings
					{
						Id = dimensionConfig.Id,
						Name = dimensionConfig.GetActualName(),
						ReplaceName = dimensionConfig.ReplaceId,
						Type = dimensionConfig.Type,
						IgnoreReturn = dimensionConfig.IgnoreReturn,
						TimeFormat = dimensionConfig.TimeFormat,
						IsGrouping = true
					};
					list.Add(item);
				}
			}
		}
		if (Measures != null)
		{
			for (int j = 0; j < Measures.Count; j++)
			{
				SaveDataConfigMeasure saveDataConfigMeasure = Measures[j];
				if (!saveDataConfigMeasure.IgnoreReturn)
				{
					FieldSettings fieldSettings = new FieldSettings
					{
						Id = saveDataConfigMeasure.Id,
						Name = (ReturnWithRepl ? saveDataConfigMeasure.ReplyName : saveDataConfigMeasure.GetActualName()),
						ReplaceName = saveDataConfigMeasure.ReplaceId,
						Type = saveDataConfigMeasure.Type,
						IgnoreReturn = saveDataConfigMeasure.IgnoreReturn,
						TimeFormat = saveDataConfigMeasure.TimeFormat,
						AliasName = saveDataConfigMeasure.AliasName,
						RawModeString = GetAggerateMode(saveDataConfigMeasure.Mode)
					};
					fieldSettings.SetDataFormats(saveDataConfigMeasure.DataFormat);
					fieldSettings.SetAggregationMode(saveDataConfigMeasure.Mode);
					list.Add(fieldSettings);
				}
			}
		}
		return list;
	}

	private static string GetAggerateMode(AggregationMode mode)
	{
		return mode switch
		{
			AggregationMode.Sum => "求和", 
			AggregationMode.Avg => "平均值", 
			AggregationMode.Min => "最小值", 
			AggregationMode.Max => "最大值", 
			AggregationMode.Count => "计数", 
			AggregationMode.DistintCount => "去重计数", 
			AggregationMode.First => "第一个", 
			AggregationMode.Last => "最后一个", 
			AggregationMode.None => "原值", 
			_ => string.Empty, 
		};
	}

	public void UpdateRange()
	{
		UpdateRange(ignoreTimestamp: false);
	}

	public void UpdateRange(bool ignoreTimestamp)
	{
		int num = 0;
		if ((!NoAggregation || !NoDimensions) && (Dimensions == null || Dimensions.Length == 0) && !ignoreTimestamp && !SpecialDatasetName.IsHistory(DataSetId) && !SpecialDatasetName.IsRealTime(DataSetId) && !IsConnectionDataSet(DataSetId))
		{
			Dimensions = new DimensionConfig[1]
			{
				new DimensionConfig
				{
					FieldName = "记录时间",
					AliasName = "记录时间",
					Sort = Sorts.Descending,
					ReplaceId = "记录时间",
					Type = typeof(DateTime?),
					IgnoreReturn = true
				}
			};
		}
		if (Dimensions != null)
		{
			for (int i = 0; i < Dimensions.Length; i++)
			{
				Dimensions[i].ReplaceId = "D" + i;
				Dimensions[i].Order = num++;
			}
		}
		if (Measures != null)
		{
			for (int j = 0; j < Measures.Count; j++)
			{
				Measures[j].ReplaceId = "M" + j;
				Measures[j].Order = num++;
			}
		}
		if (PageSize.HasValue && PageIndex.HasValue)
		{
			DataLimit = PageSize;
			Skip = Math.Max(0, ((PageIndex - 1) * PageSize).GetValueOrDefault());
		}
		if (!PageSize.HasValue && !PageIndex.HasValue)
		{
			DataLimit = Limit;
		}
		if (Measures != null)
		{
			foreach (SaveDataConfigMeasure measure in Measures)
			{
				measure.RawMode = measure.Mode;
			}
		}
		DimensionConfig[] dimensions;
		if (NoAggregation && !NoDimensions && !ignoreTimestamp)
		{
			if (Dimensions != null)
			{
				dimensions = Dimensions;
				foreach (DimensionConfig dimensionConfig in dimensions)
				{
					Measures.Add(new SaveDataConfigMeasure
					{
						FieldName = dimensionConfig.FieldName,
						AliasName = dimensionConfig.AliasName,
						RawMode = AggregationMode.None,
						Sort = Sorts.Default,
						TimeFormat = dimensionConfig.TimeFormat,
						ReplaceId = "_" + dimensionConfig.ReplaceId
					});
				}
			}
			if (Measures != null)
			{
				foreach (SaveDataConfigMeasure measure2 in Measures)
				{
					measure2.Mode = AggregationMode.None;
				}
			}
		}
		if (NoAggregation)
		{
			Dimensions = Array.Empty<DimensionConfig>();
		}
		dimensions = Dimensions;
		for (int k = 0; k < dimensions.Length; k++)
		{
			dimensions[k].NoAggregation = NoAggregation;
		}
		foreach (SaveDataConfigMeasure measure3 in Measures)
		{
			measure3.NoAggregation = NoAggregation;
		}
	}

	public Dictionary<DataFieldIdentity, DataFieldInfo> GetDataFieldInfoMap(Dictionary<string, string> keyNameMap, bool isRealyOrHistory)
	{
		if (cacheKeyNameMap != null && keyNameMap.Count == cacheKeyNameMap.Count)
		{
			HashSet<string> hashSet = new HashSet<string>(keyNameMap.Keys);
			bool flag = true;
			foreach (string key in cacheKeyNameMap.Keys)
			{
				if (!hashSet.Contains(key))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return datafieldMap;
			}
		}
		cacheKeyNameMap = keyNameMap;
		Dictionary<DataFieldIdentity, DataFieldInfo> dictionary = new Dictionary<DataFieldIdentity, DataFieldInfo>(Measures.Count + Dimensions.Length);
		foreach (SaveDataConfigMeasure item in Measures.Where((SaveDataConfigMeasure x) => !x.IgnoreReturn))
		{
			DataFieldInfo value = new DataFieldInfo
			{
				Id = (IsRealTimeOrHistory ? item.Id : (keyNameMap.FirstOrDefault((KeyValuePair<string, string> q) => q.Value == item.FieldName).Key ?? item.FieldName)),
				Method = (int)item.RawMode,
				Name = (ReturnWithRepl ? item.ReplyName : item.GetActualName()),
				AliasName = item.AliasName,
				FieldName = item.FieldName,
				TimeFormatter = item.TimeFormat
			};
			dictionary.Add(new DataFieldIdentity(item.GetActualName(), (int)item.RawMode, (int)item.MergeType), value);
		}
		foreach (DimensionConfig item2 in Dimensions.Where((DimensionConfig x) => !x.IgnoreReturn))
		{
			DataFieldInfo value2 = new DataFieldInfo
			{
				Id = (IsRealTimeOrHistory ? item2.Id : (keyNameMap.FirstOrDefault((KeyValuePair<string, string> q) => q.Value == item2.FieldName).Key ?? item2.FieldName)),
				Method = null,
				Name = item2.GetActualName(),
				AliasName = item2.AliasName,
				FieldName = item2.FieldName,
				TimeFormatter = item2.TimeFormat
			};
			dictionary.Add(new DataFieldIdentity(item2.GetActualName(), null, null), value2);
		}
		return datafieldMap = dictionary;
	}

	private bool IsConnectionDataSet(string dataSetId)
	{
		long result;
		return long.TryParse(dataSetId, out result);
	}
}
