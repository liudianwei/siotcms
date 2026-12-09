namespace CMS.Unit.Spc.Models.Dtos;

public class CapabilityIntervalDto : ExecutionContextDto
{
	public IntervalChartItemDto WithinGroup { get; set; } = new IntervalChartItemDto();

	public IntervalChartItemDto Overall { get; set; } = new IntervalChartItemDto();
}
