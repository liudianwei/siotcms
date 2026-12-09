using System;

namespace CMS.Unit.Trend.Abstractions;

public class CurveGroupUpdateDto : CurveGroupCreateDto
{
	public int Id { get; set; }

	public DateTime CreateTime { get; set; }
}
