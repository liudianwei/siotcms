using System.Collections.Generic;

namespace CMS.Unit.Log.Models;

public class ModuleLogAddDTO : LoginLogAddDTO
{
	public string ModuleKey { get; set; }

	public string Target { get; set; }

	public List<ModuleLogDynamicParam> DynamicParamList { get; set; }
}
