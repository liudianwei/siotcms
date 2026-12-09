using System.Collections.Generic;

namespace CMS.Plugin.Scripts.Models;

public class ScriptsStructInfo : ScriptsStructItem
{
	public List<ScriptsStructInfo>? Nexts { get; set; }
}
