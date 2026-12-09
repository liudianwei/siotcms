using System.Collections.Generic;

namespace CMS.Unit.Spc.Models.Dtos;

public class XyAxisDto : ExecutionContextDto
{
	public List<double> XAxis { get; set; } = new List<double>();

	public List<string> YAxis { get; set; } = new List<string>();
}
