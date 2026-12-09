using System;

namespace CMS.Unit.View.Models;

[Obsolete]
public class Childnode
{
	public string id { get; set; }

	public string name { get; set; }

	public Style style { get; set; }

	public string _is { get; set; }

	public object props { get; set; }

	public Block[] blocks { get; set; }

	public Childnode[] childNodes { get; set; }

	public bool permission { get; set; }

	public bool locked { get; set; }

	public Childnode parentNode { get; set; }
}
