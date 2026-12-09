using System;

namespace CMS.Unit.View.Models;

[Obsolete]
public class EventDetail
{
	public string type { get; set; }

	public string expression { get; set; }

	public int condition { get; set; }

	public string name { get; set; }
}
