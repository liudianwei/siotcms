using CMS.Unit.Spc.Models.Enums;

namespace CMS.Unit.Spc.Models.Dtos;

public class SpcParameters
{
	public double? LSL { get; set; }

	public double? USL { get; set; }

	public double? TargetValue { get; set; }

	public int? SubGroupCapacity { get; set; }

	public ControlChartType? ControlChartType { get; set; }
}
