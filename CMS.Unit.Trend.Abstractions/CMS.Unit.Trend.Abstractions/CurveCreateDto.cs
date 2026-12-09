namespace CMS.Unit.Trend.Abstractions;

public class CurveCreateDto
{
	public int CurveGroupId { get; set; }

	public string? Name { get; set; }

	public string? Color { get; set; }

	public string? TagName { get; set; }

	public ushort Partition { get; set; } = 1;

	public ushort YAxis { get; set; } = 1;

	public double? YAxisMax { get; set; }

	public double? YAxisMin { get; set; }

	public int SortOrder { get; set; } = 1;
}
