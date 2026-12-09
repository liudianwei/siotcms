using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.DataPersistence;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Framework.Variable;
using CMS.Unit.Data.Core.Services;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.Variable.Repository.Abstractions;

namespace CMS.Unit.Data.DataSetProviders;

public class RealtimeDataSetProvider : VariableDataSetProvider
{
	private readonly IVariableTypeDeterminer _variableTypeDeterminer;

	private readonly IVariableDataCache _variableDataCache;

	public override string Key => "realtime";

	public override string Name => "变量当前值";

	public override int Order { get; set; } = -2147483348;

	public override IEnumerable<ProviderOperationType> Operations => new ProviderOperationType[1];

	public RealtimeDataSetProvider(IVariableTypeDeterminer variableTypeDeterminer, IVarTagRepository tagRepository, IVariableDataCache variableDataCache)
		: base(tagRepository)
	{
		_variableTypeDeterminer = variableTypeDeterminer;
		_variableDataCache = variableDataCache;
	}

	public override async Task<GetDataResultBack?> QueryDataAsync(GetDataRequest request, Action<MigratorTypeInfo, QueryExecuteContext>? action = null, ReplyNameModes replyNameMode = ReplyNameModes.ReplaceId)
	{
		ReplaceName(request);
		request.Dimensions = new DimensionConfig[0];
		MigratorTypeInfo opt = await GetMigratorTypeInfoFromHistoryAsync(request);
		List<string> variables = request.Measures.Select((SaveDataConfigMeasure x) => x.Id).Distinct().ToList();
		for (int i = 0; i < variables.Count; i++)
		{
			VariableInfo variableInfo = await FindTagAsync(int.Parse(variables[i]));
			if (variableInfo != null)
			{
				variables[i] = variableInfo.Name;
			}
		}
		ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await _variableTypeDeterminer.ReadVariableAsync(variables);
		Dictionary<string, IVariableValue?> result = new Dictionary<string, IVariableValue>();
		foreach (KeyValuePair<string, IVariableValue> item in readWriteResult.Content)
		{
			VariableInfo tag = _variableTypeDeterminer.GetTag(item.Key);
			SaveDataConfigMeasure saveDataConfigMeasure = request.Measures.First((SaveDataConfigMeasure x) => x.Id == tag?.Id.ToString());
			result[saveDataConfigMeasure.ReplaceId] = item.Value;
		}
		foreach (string item2 in request.Measures.Select((SaveDataConfigMeasure x) => x.ReplaceId).Except(result.Keys).ToList())
		{
			result[item2] = null;
		}
		result["_time"] = new VariableValue
		{
			Value = DateTime.Now
		};
		VariableValueDbDataReader dataReader = new VariableValueDbDataReader(result);
		QueryExecuteContext queryExecuteContext = new QueryExecuteContext();
		action?.Invoke(opt, queryExecuteContext);
		IQueryResult result2 = await queryExecuteContext.GetDataConverter<ReaderWithTranslateResult, IQueryResult>().ConvertAsync(new ReaderWithTranslateResult(dataReader, null));
		Dictionary<string, Dictionary<string, object>> mergeData = new Dictionary<string, Dictionary<string, object>> { ["realtime"] = result.ToDictionary((KeyValuePair<string, IVariableValue> x) => x.Key, (KeyValuePair<string, IVariableValue> x) => x.Value?.Value) };
		return new GetDataResultBack
		{
			Result = result2,
			KeyNameMap = opt.IdNameMap,
			QueryTranslateResults = null,
			Total = 1L,
			MergeData = mergeData
		};
	}

	public override async Task<WebQueryMulityResult> QueryMulityAsync(MultipleQueryRequest multipleQuery)
	{
		multipleQuery.Prepare();
		SelectRequest variables = multipleQuery.Selects[0];
		ValueStopwatch sw = ValueStopwatch.StartNew();
		ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await _variableTypeDeterminer.ReadVariableAsync(variables.Fields);
		double totalMilliseconds = sw.GetElapsedTime().TotalMilliseconds;
		Dictionary<string, IVariableValue> dictionary = new Dictionary<string, IVariableValue>();
		foreach (KeyValuePair<string, IVariableValue> item in readWriteResult.Content)
		{
			dictionary[item.Key] = item.Value;
		}
		foreach (string item2 in variables.Fields.Except(dictionary.Keys).ToList())
		{
			dictionary[item2] = null;
		}
		List<WebQueryMulityResultItem> list = new List<WebQueryMulityResultItem>();
		list.Add(new WebQueryMulityResultItem(dictionary.ToDictionary((KeyValuePair<string, IVariableValue> x) => x.Key, (KeyValuePair<string, IVariableValue> x) => x.Value?.Value)));
		return new WebQueryMulityResult
		{
			Data = list,
			PageIndex = multipleQuery.PageIndex.GetValueOrDefault(),
			PageSize = multipleQuery.PageSize.GetValueOrDefault(),
			PageCount = 1,
			QCs = new List<double> { totalMilliseconds },
			Total = 1
		};
	}

	public override async Task<QueryColumnResult?> QueryColumnAsync(string dataSetId, string fieldName, int? limit, bool distinct)
	{
		QueryColumnResult queryColumnResult = new QueryColumnResult
		{
			DataSetId = dataSetId,
			Values = new List<object>()
		};
		if (_variableDataCache.Raws.TryGetValue(fieldName, out IVariableValue value))
		{
			queryColumnResult.Values.Add(value?.Tag?.ToDisplayObject(value.Value) ?? value?.Value);
		}
		return queryColumnResult;
	}
}
