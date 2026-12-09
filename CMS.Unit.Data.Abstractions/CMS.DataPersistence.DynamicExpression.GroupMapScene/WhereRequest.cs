using System.Collections.Generic;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class WhereRequest
{
	public List<GetDataRequestFilters>? Filters { get; set; }

	public string? WhereJson { get; set; }

	public int? PageSize { get; set; }

	public int? PageIndex { get; set; }
}
