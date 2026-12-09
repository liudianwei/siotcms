namespace CMS.Unit.Trend.Abstractions.CurveAnalysis;

public class CurveAnalysisDto : BaseDto
{
	public int CurveId { get; set; }

	public string Name { get; set; }

	public string Configuration { get; set; }

	public int SortOrder { get; set; } = 1;
}
