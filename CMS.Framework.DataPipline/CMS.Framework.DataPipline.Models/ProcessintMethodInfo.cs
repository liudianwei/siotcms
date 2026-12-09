using System.Collections.Generic;

namespace CMS.Framework.DataPipline.Models;

public class ProcessintMethodInfo
{
	public string Name { get; set; }

	public string Descript { get; set; }

	public List<ProcessintParamterInfo> Paramters { get; set; }
}
