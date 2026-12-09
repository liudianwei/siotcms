using System.Collections.Generic;
using Ao.Stock.Mirror;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class WebQueryMulityResult
{
	public QueryMulityResultTypes Type { get; set; }

	public string NoDataSetId { get; set; }

	public List<double> QCs { get; set; }

	public List<IQueryTranslateResult> TranslateResults { get; set; }

	public List<WebQueryMulityResultItem> Data { get; set; }

	public int PageIndex { get; set; }

	public int PageSize { get; set; }

	public int PageCount { get; set; }

	public int Total { get; set; }

	public IEnumerable<string> NotFoundFields { get; set; }

	public Dictionary<string, Dictionary<string, object>> MergeResults { get; set; }
}
