using System;

namespace CMS.Unit.View.Models;

[Obsolete]
public class Argument
{
	public string id { get; set; }

	public string name { get; set; }

	public string expression { get; set; }

	public string type { get; set; }

	public string view { get; set; }

	public string unit { get; set; }

	public int min { get; set; }

	public int max { get; set; }

	public int step { get; set; }

	public bool appendVariableEvent { get; set; }
}
