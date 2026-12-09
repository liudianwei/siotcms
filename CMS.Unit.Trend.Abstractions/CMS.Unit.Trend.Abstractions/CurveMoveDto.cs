using System.Collections.Generic;

namespace CMS.Unit.Trend.Abstractions;

public class CurveMoveDto
{
	public IEnumerable<int>? CurveIds { get; set; }

	public int? CurveGroupId { get; set; }
}
