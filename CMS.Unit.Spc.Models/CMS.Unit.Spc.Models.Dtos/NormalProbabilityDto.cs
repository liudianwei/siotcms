using System.Collections.Generic;

namespace CMS.Unit.Spc.Models.Dtos;

public class NormalProbabilityDto : XyAxisDto
{
	public double AD { get; set; }

	public double P { get; set; }

	public List<double> TheoryXAxis { get; set; } = new List<double>();

	public List<double> LowerXAxis { get; set; } = new List<double>();

	public List<double> UpperXAxis { get; set; } = new List<double>();
}
