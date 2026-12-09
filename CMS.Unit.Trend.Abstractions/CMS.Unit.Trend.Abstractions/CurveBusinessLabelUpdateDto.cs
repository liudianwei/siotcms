using System;

namespace CMS.Unit.Trend.Abstractions;

public class CurveBusinessLabelUpdateDto : CurveBusinessLabelCreateDto
{
	public int Id { get; set; }

	public DateTime CreateTime { get; set; }
}
