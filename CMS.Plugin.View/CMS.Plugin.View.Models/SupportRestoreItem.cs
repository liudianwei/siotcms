using System.Collections.Generic;

namespace CMS.Plugin.View.Models;

public class SupportRestoreItem
{
	public string HandleId { get; set; }

	public List<string> Capabilities { get; set; }
}
