using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Ao.Stock.Mirror;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class UnwindGetDataResponse : UnwindGetDataResponse<IQueryResult>
{
	public static UnwindGetDataResponse Unwind(GetDataResultBack back, GetDataRequest request)
	{
		UnwindGetDataResponse unwindGetDataResponse = new UnwindGetDataResponse();
		if (back != null)
		{
			unwindGetDataResponse.Mapping = request.GetDataFieldInfoMap(back.KeyNameMap, request.IsRealTimeOrHistory).Values.ToList();
			unwindGetDataResponse.Values = back.Result;
			unwindGetDataResponse.QueryTranslateResults = back.QueryTranslateResults;
			unwindGetDataResponse.Total = back.Total;
			unwindGetDataResponse.ExplainResults = back.ExplainResults;
			unwindGetDataResponse.CC = back.CC;
			unwindGetDataResponse.MergeData = back.MergeData;
			unwindGetDataResponse.QC = back.QC;
		}
		return unwindGetDataResponse;
	}

	public void Dispose()
	{
	}
}
public class UnwindGetDataResponse<TValues>
{
	public TValues Values;

	public IList<DataFieldInfo> Mapping;

	public IDictionary<string, Dictionary<string, object>> MergeData;

	public IReadOnlyList<IQueryTranslateResult> QueryTranslateResults;

	public IList ExplainResults;

	public double? CC;

	public IList<double> QC;

	public long? Total;
}
