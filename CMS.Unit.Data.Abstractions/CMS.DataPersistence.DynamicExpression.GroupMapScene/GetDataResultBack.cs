using System.Collections;
using System.Collections.Generic;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class GetDataResultBack : GetDataBack
{
	public IQueryResult Result;

	public IList ExplainResults;

	public IList<double> QC;

	public double? CC;

	public long? Total;

	public Dictionary<string, Dictionary<string, object>> MergeData;

	public override void Dispose()
	{
		Result?.Dispose();
	}
}
