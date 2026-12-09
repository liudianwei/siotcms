using System.Collections.Generic;

namespace CMS.Unit.Spc.Models.Dtos;

public class SPCDataDto : ExecutionContextDto
{
	public List<double> Datas { get; set; } = new List<double>();
}
