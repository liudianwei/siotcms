using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Trend.Abstractions.CurveAnalysis;

public class CurveAnalysisUpdateDto : CurveAnalysisCreateDto
{
	[Required]
	[Range(1, int.MaxValue)]
	public int Id { get; set; }
}
