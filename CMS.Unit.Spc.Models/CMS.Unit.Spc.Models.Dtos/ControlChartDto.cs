using System.Collections.Generic;

namespace CMS.Unit.Spc.Models.Dtos;

public class ControlChartDto : ExecutionContextDto
{
	public double UCL { get; set; }

	public double CL { get; set; }

	public double LCL { get; set; }

	public List<double> XAxis { get; set; } = new List<double>();

	public List<string?> YAxis { get; set; } = new List<string>();
}
