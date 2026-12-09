using System;

namespace CMS.Unit.Trend.Abstractions;

public class BLDataTimeRangeDto
{
	public long? MaxId { get; set; }

	public long MinId { get; set; }

	public string? Data { get; set; }

	public DateTime From { get; set; }

	public DateTime? To { get; set; }
}
