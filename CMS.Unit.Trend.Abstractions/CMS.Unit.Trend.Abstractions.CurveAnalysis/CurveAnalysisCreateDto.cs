using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Trend.Abstractions.CurveAnalysis;

public class CurveAnalysisCreateDto
{
	[Required]
	[Range(1, int.MaxValue)]
	public int CurveId { get; set; }

	[Required]
	[MaxLength(50)]
	public string Name { get; set; }

	[Required]
	public string Configuration { get; set; }

	public int SortOrder { get; set; } = 1;
}
