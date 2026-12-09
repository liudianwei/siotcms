using System;

namespace CMS.Unit.Trend.Abstractions;

public class CurveUpdateDto : CurveCreateDto
{
	public int Id { get; set; }

	public DateTime CreateTime { get; set; }
}
