using System.Collections.Generic;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;

namespace CMS.Unit.Trend.Abstractions;

public class QueryHistoryRequest
{
	public List<int> CurveGroupIds { get; set; }

	public List<int> CurveIds { get; set; }

	public int ArchivingDataLimit { get; set; }

	public int BusinessLabelDataLimit { get; set; }

	public string? FilterJson { get; set; }

	public List<GetDataRequestFilters>? Filters { get; set; }

	public bool OnlyGetTimeRange { get; set; }
}
