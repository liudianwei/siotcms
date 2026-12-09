using System.Collections.Generic;

namespace CMS.Unit.Spc.Models.Dtos;

public class CapabilityHistogramDto : XyAxisDto
{
	public double? USL { get; set; }

	public double? TargetValue { get; set; }

	public double? LSL { get; set; }

	public double XInterval { get; set; }

	public List<double> DottedLineYAxis { get; set; } = new List<double>();

	public List<double> SolidLineYAxis { get; set; } = new List<double>();
}
