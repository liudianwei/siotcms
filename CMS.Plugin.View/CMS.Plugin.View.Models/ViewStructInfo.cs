using System.Collections.Generic;

namespace CMS.Plugin.View.Models;

public class ViewStructInfo : ViewStructItem
{
	public List<ViewStructInfo>? Nexts { get; set; }
}
