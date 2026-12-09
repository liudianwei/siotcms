using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Unit.Data.Abstractions.DataSetProviders;
using CMS.Unit.RuntimeValue.Abstractions;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public static class DataOperationHelper
{
	public static async Task<GetProviderDataRequest> ToDataRequest(DataOperationConfig config, IExpressionExecutor expressionExecutor)
	{
		GetProviderDataRequest result = new GetProviderDataRequest
		{
			DataSetId = config.Sheet.Id,
			NoAggregation = true
		};
		result.Measures = ToMeasures(config.FieldList);
		GetProviderDataRequest getProviderDataRequest = result;
		getProviderDataRequest.Filters = await ToFilters(config.FilterList, expressionExecutor);
		result.SortFields = config.SortList.ConvertAll((SortField e) => new CMS.DataPersistence.DynamicExpression.GroupMapScene.SortField
		{
			FieldName = e.FieldName,
			Sort = (Sorts)e.Sort
		});
		if (config.CountChecked)
		{
			result.Limit = config.Count;
		}
		return result;
	}

	private static List<SaveDataConfigMeasure> ToMeasures(List<Field> fields)
	{
		List<SaveDataConfigMeasure> list = new List<SaveDataConfigMeasure>();
		foreach (Field field in fields)
		{
			SaveDataConfigMeasure item = new SaveDataConfigMeasure
			{
				FieldName = field.Id,
				AliasName = string.Empty,
				DataFormat = DataFormats.Auto,
				MergeType = MultipleMergeTypes.None,
				Mode = AggregationMode.None,
				Sort = Sorts.Default
			};
			list.Add(item);
		}
		return list;
	}

	private static async Task<List<GetDataRequestFilters>> ToFilters(List<FilterField> filterFields, IExpressionExecutor expressionExecutor)
	{
		List<GetDataRequestFilters> result = new List<GetDataRequestFilters>();
		foreach (FilterField filter in filterFields)
		{
			object item = await expressionExecutor.ExecuteAsync(filter.Value);
			GetDataRequestFilters item2 = new GetDataRequestFilters
			{
				FieldName = filter.Id,
				Control = (GetDataRequestFilterControls)filter.ConditionInfo.Control,
				Combine = GetDataRequestFilterCombine.None,
				Values = new List<object> { item }
			};
			result.Add(item2);
		}
		return result;
	}
}
