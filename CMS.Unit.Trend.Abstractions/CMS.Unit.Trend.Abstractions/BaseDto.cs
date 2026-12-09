using System;

namespace CMS.Unit.Trend.Abstractions;

public class BaseDto
{
	public int Id { get; set; }

	public DateTime CreateTime { get; set; }

	public DateTime UpdateTime { get; set; }
}
