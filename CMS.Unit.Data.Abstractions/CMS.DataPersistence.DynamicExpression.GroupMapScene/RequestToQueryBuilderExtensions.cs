using System;
using System.Collections.Generic;
using System.Linq;
using Ao.Stock.Querying;
using CMS.Unit.DataConfig.Abstractions;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public static class RequestToQueryBuilderExtensions
{
	private static bool CheckIsNoSort(GetDataRequest request)
	{
		if (request.SortFields != null && request.SortFields.Any())
		{
			return false;
		}
		if (request.Measures != null)
		{
			foreach (SaveDataConfigMeasure measure in request.Measures)
			{
				if (measure.Sort != Sorts.Default)
				{
					return false;
				}
			}
		}
		if (request.Dimensions != null)
		{
			DimensionConfig[] dimensions = request.Dimensions;
			for (int i = 0; i < dimensions.Length; i++)
			{
				if (dimensions[i].Sort != Sorts.Default)
				{
					return false;
				}
			}
		}
		return true;
	}

	public static HashSet<string> ReplaceNames(this MultipleQueryRequest request, Dictionary<string, string> idNameMap)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (SelectRequest select in request.Selects)
		{
			for (int i = 0; i < select.Fields.Count; i++)
			{
				string text = select.Fields[i];
				if (idNameMap.TryGetValue(text, out string value))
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
				if (idNameMap.TryGetValue(foreginKeyRequest.SourceField, out string value2))
				{
					foreginKeyRequest.SourceField = value2;
				}
				else if (string.IsNullOrEmpty(foreginKeyRequest.SourceFieldFunc))
				{
					hashSet.Add(foreginKeyRequest.SourceField);
				}
				if (idNameMap.TryGetValue(foreginKeyRequest.DestinationField, out string value3))
				{
					foreginKeyRequest.DestinationField = value3;
				}
				else if (string.IsNullOrEmpty(foreginKeyRequest.SourceFieldFunc))
				{
					hashSet.Add(foreginKeyRequest.DestinationField);
				}
			}
		}
		ReplaceFilter(idNameMap, request.Filters, hashSet);
		return hashSet;
	}

	public static void ReplaceNames(this GetDataRequest request, MigratorTypeInfo info, bool noAgger, bool ignoreDefaultTimeSelect = false)
	{
		if (CheckIsNoSort(request) && !noAgger && !ignoreDefaultTimeSelect && !request.Measures.Any((SaveDataConfigMeasure x) => x.FieldName == "记录时间"))
		{
			request.Measures.Add(new SaveDataConfigMeasure
			{
				FieldName = "记录时间",
				AliasName = "记录时间",
				Sort = Sorts.Descending,
				Mode = ((request.Dimensions != null && request.Dimensions.Any((DimensionConfig x) => x.FieldName == "记录时间")) ? AggregationMode.None : AggregationMode.Max),
				ReplaceId = "记录时间",
				Type = typeof(DateTime?),
				IgnoreReturn = true
			});
		}
		foreach (SaveDataConfigMeasure measure in request.Measures)
		{
			if (info.IdNameMap.TryGetValue(measure.FieldName, out string value))
			{
				measure.Id = measure.FieldName;
				measure.FieldName = value;
			}
			SaveDataConfigMeasure saveDataConfigMeasure = measure;
			if ((object)saveDataConfigMeasure.Type == null)
			{
				Type type = (saveDataConfigMeasure.Type = info.GetFieldType(measure.FieldName));
			}
		}
		DimensionConfig[] dimensions = request.Dimensions;
		foreach (DimensionConfig dimensionConfig in dimensions)
		{
			if (info.IdNameMap.TryGetValue(dimensionConfig.FieldName, out string value2))
			{
				dimensionConfig.Id = dimensionConfig.FieldName;
				dimensionConfig.FieldName = value2;
			}
			DimensionConfig dimensionConfig2 = dimensionConfig;
			if ((object)dimensionConfig2.Type == null)
			{
				Type type = (dimensionConfig2.Type = info.GetFieldType(dimensionConfig.FieldName));
			}
		}
		ReplaceFilter(info.IdNameMap, request.Filters);
		ReplaceSorts(info.IdNameMap, request.SortFields);
	}

	private static void ReplaceFilter(Dictionary<string, string> idNameMap, List<GetDataRequestFilters> filters, HashSet<string> notFoundSet = null)
	{
		if (filters == null)
		{
			return;
		}
		foreach (GetDataRequestFilters filter in filters)
		{
			if (idNameMap.TryGetValue(filter.FieldName, out string value))
			{
				filter.FieldName = value;
			}
			else
			{
				notFoundSet?.Add(filter.FieldName);
			}
			if (filter.InnerFilters != null)
			{
				ReplaceFilter(idNameMap, filter.InnerFilters);
			}
		}
	}

	private static void ReplaceSorts(Dictionary<string, string> idNameMap, List<SortField> fields, HashSet<string> notFoundSet = null)
	{
		if (fields == null)
		{
			return;
		}
		foreach (SortField field in fields)
		{
			if (idNameMap.TryGetValue(field.FieldName, out string value))
			{
				field.FieldName = value;
			}
			else
			{
				notFoundSet?.Add(field.FieldName);
			}
		}
	}

	public static void AddQuery(this GetDataRequest request, MultipleQueryMetadata metadata, MigratorTypeInfo info, IMethodWrapper wrapper, AggregationQueryConditionConverter aggregationQueryConditionConverter, ReplyNameModes replyNameMode = ReplyNameModes.ReplyName, bool notSelect = false, bool noFilter = false, IEnumerable<string> onlyMeasure = null, bool hasTimestamp = false)
	{
		if (!noFilter)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(request.WhereJson))
			{
				request.WhereJson = request.WhereJson.Replace("[\"数据ID\",", "[\"_id\",");
				text = aggregationQueryConditionConverter.GenerateQueryCondition(request.WhereJson, info);
			}
			if (request.Filters != null && request.Filters.Count != 0)
			{
				foreach (GetDataRequestFilters filter in request.Filters)
				{
					metadata.Add(filter.AsDataFilter((string s) => info.GetFieldType(s), wrapper));
				}
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				metadata.Add(new FilterMetadata(new RawMetadata(text)));
			}
		}
		IQueryMetadata[] array = request.Dimensions.Select((DimensionConfig x) => ToFieldMetadata(x.FieldName, x.Type, wrapper)).ToArray();
		IQueryMetadata[] array2 = new IQueryMetadata[request.Measures.Count];
		for (int num = 0; num < array2.Length; num++)
		{
			SaveDataConfigMeasure item = request.Measures[num];
			array2[num] = ToQueryMetadata(item, wrapper);
		}
		List<SortMetadata> list = new List<SortMetadata>();
		if (request.SortFields != null && request.SortFields.Count != 0)
		{
			foreach (SortField sortField in request.SortFields)
			{
				list.Add(ToSortMetadata(sortField, request, info, wrapper));
			}
		}
		List<IQueryMetadata> list2 = new List<IQueryMetadata>();
		List<IQueryMetadata> list3 = new List<IQueryMetadata>();
		if (request.Dimensions != null)
		{
			for (int num2 = 0; num2 < request.Dimensions.Length; num2++)
			{
				DimensionConfig dimensionConfig = request.Dimensions[num2];
				IQueryMetadata queryMetadata = array[num2];
				string alias = ((dimensionConfig.FieldName == "数据ID") ? "_id" : dimensionConfig.FieldName);
				switch (replyNameMode)
				{
				case ReplyNameModes.FieldName:
					alias = dimensionConfig.FieldName;
					break;
				case ReplyNameModes.FieldNameOrAlias:
					alias = dimensionConfig.GetActualName();
					break;
				case ReplyNameModes.Alias:
					alias = dimensionConfig.AliasName;
					break;
				case ReplyNameModes.ReplaceId:
					alias = dimensionConfig.ReplaceId;
					break;
				}
				if (dimensionConfig.Sort == Sorts.Descending)
				{
					AddSortIfNotExists(list, new SortMetadata(SortMode.Desc, queryMetadata));
				}
				else if (dimensionConfig.Sort == Sorts.Ascending)
				{
					AddSortIfNotExists(list, new SortMetadata(SortMode.Asc, queryMetadata));
				}
				list3.Add(new AliasMetadata(queryMetadata, alias));
				list2.Add(queryMetadata);
			}
		}
		if (list.Count > 0 && list2.Count > 0)
		{
			foreach (SortMetadata item3 in list)
			{
				if (ShouldAddSortTargetToGroup(item3.Target) && !list2.Contains(item3.Target))
				{
					list2.Add(item3.Target);
				}
			}
		}
		if (list2.Count != 0)
		{
			metadata.Add(new GroupMetadata(list2));
		}
		if (!notSelect && request.Measures != null)
		{
			for (int num3 = 0; num3 < request.Measures.Count; num3++)
			{
				SaveDataConfigMeasure saveDataConfigMeasure = request.Measures[num3];
				if (onlyMeasure == null || onlyMeasure.Contains(saveDataConfigMeasure.FieldName))
				{
					string alias2 = saveDataConfigMeasure.ReplyName;
					switch (replyNameMode)
					{
					case ReplyNameModes.FieldName:
						alias2 = ((saveDataConfigMeasure.FieldName == "数据ID") ? "_id" : saveDataConfigMeasure.FieldName);
						break;
					case ReplyNameModes.FieldNameOrAlias:
						alias2 = saveDataConfigMeasure.GetActualName();
						break;
					case ReplyNameModes.Alias:
						alias2 = saveDataConfigMeasure.AliasName;
						break;
					case ReplyNameModes.ReplaceId:
						alias2 = saveDataConfigMeasure.ReplaceId;
						break;
					}
					IQueryMetadata target = array2[num3];
					AliasMetadata item2 = new AliasMetadata(target, alias2);
					list3.Add(item2);
					if (saveDataConfigMeasure.Sort == Sorts.Descending)
					{
						AddSortIfNotExists(list, new SortMetadata(SortMode.Desc, target));
					}
					else if (saveDataConfigMeasure.Sort == Sorts.Ascending)
					{
						AddSortIfNotExists(list, new SortMetadata(SortMode.Asc, target));
					}
				}
			}
		}
		if (!notSelect)
		{
			metadata.Add(new SelectMetadata(list3));
		}
		if (list.Count == 0)
		{
			return;
		}
		foreach (SortMetadata item4 in list)
		{
			metadata.Add(item4);
		}
	}

	private static IQueryMetadata ToQueryMetadata(SaveDataConfigMeasure item, IMethodWrapper wrapper)
	{
		IQueryMetadata queryMetadata = ToFieldMetadata((item.FieldName == "数据ID") ? "_id" : item.FieldName, item.Type, wrapper);
		switch (item.Mode)
		{
		case AggregationMode.Avg:
			queryMetadata = new MethodMetadata("avg", queryMetadata);
			break;
		case AggregationMode.Min:
			queryMetadata = new MethodMetadata("min", queryMetadata);
			break;
		case AggregationMode.Max:
			queryMetadata = new MethodMetadata("max", queryMetadata);
			break;
		case AggregationMode.Sum:
			queryMetadata = new MethodMetadata("sum", queryMetadata);
			break;
		case AggregationMode.Count:
			queryMetadata = new MethodMetadata("count", queryMetadata);
			break;
		case AggregationMode.DistintCount:
			queryMetadata = new MethodMetadata("distinctcount", queryMetadata);
			break;
		}
		return queryMetadata;
	}

	private static SortMetadata ToSortMetadata(SortField field, GetDataRequest request, MigratorTypeInfo info, IMethodWrapper wrapper)
	{
		SortMode sortMode = ((field.Sort == Sorts.Descending) ? SortMode.Desc : SortMode.Asc);
		if (request.Measures != null && request.Measures.Count > 0)
		{
			SaveDataConfigMeasure saveDataConfigMeasure = request.Measures.FirstOrDefault((SaveDataConfigMeasure x) => x.FieldName == field.FieldName);
			if (saveDataConfigMeasure != null)
			{
				SaveDataConfigMeasure saveDataConfigMeasure2 = saveDataConfigMeasure;
				if ((object)saveDataConfigMeasure2.Type == null)
				{
					Type type = (saveDataConfigMeasure2.Type = info.GetFieldType(saveDataConfigMeasure.FieldName));
				}
				return new SortMetadata(sortMode, ToQueryMetadata(saveDataConfigMeasure, wrapper));
			}
		}
		if (request.Dimensions != null && request.Dimensions.Length != 0)
		{
			DimensionConfig dimensionConfig = request.Dimensions.FirstOrDefault((DimensionConfig x) => x.FieldName == field.FieldName);
			if (dimensionConfig != null)
			{
				DimensionConfig dimensionConfig2 = dimensionConfig;
				if ((object)dimensionConfig2.Type == null)
				{
					Type type = (dimensionConfig2.Type = info.GetFieldType(dimensionConfig.FieldName));
				}
				return new SortMetadata(sortMode, ToFieldMetadata(dimensionConfig.FieldName, dimensionConfig.Type, wrapper));
			}
		}
		return new SortMetadata(sortMode, ToFieldMetadata(field.FieldName, info.GetFieldType(field.FieldName), wrapper));
	}

	private static void AddSortIfNotExists(List<SortMetadata> sorts, SortMetadata sortMetadata)
	{
		if (!sorts.Any((SortMetadata x) => x.Target.Equals(sortMetadata.Target)))
		{
			sorts.Add(sortMetadata);
		}
	}

	private static IQueryMetadata ToFieldMetadata(string fieldName, Type? type, IMethodWrapper wrapper)
	{
		string text = ((fieldName == "数据ID") ? "_id" : fieldName);
		if (wrapper == DefaultMethodWrapper.SqlServer && type == typeof(string))
		{
			return new RawMetadata("CAST(" + wrapper.Quto(text) + " AS NVARCHAR(MAX))");
		}
		return new ValueMetadata(text, quto: true);
	}

	private static bool ShouldAddSortTargetToGroup(IQueryMetadata target)
	{
		if (!(target is ValueMetadata))
		{
			return target is RawMetadata;
		}
		return true;
	}
}
