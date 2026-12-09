using System.Collections.Generic;

namespace CMS.Unit.Trend.Abstractions.CurveAnalysis;

public class CurveAnalysisCopyDto
{
	public int SourceCurveId { get; set; }

	public IList<int> TargetCurveIds { get; set; } = new List<int>();
}
