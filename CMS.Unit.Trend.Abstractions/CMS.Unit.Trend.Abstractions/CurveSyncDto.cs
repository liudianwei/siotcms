using System.Collections.Generic;

namespace CMS.Unit.Trend.Abstractions;

public class CurveSyncDto
{
	public IEnumerable<CurveBusinessLabelDto>? CurveBusinessLabels { get; set; }

	public IEnumerable<int>? CurveGroupIds { get; set; }
}
