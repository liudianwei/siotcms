using System;

namespace CMS.Unit.View.Models;

[Obsolete]
public class BlockChildren
{
	public BlockChildren[] children { get; set; }

	public string expression { get; set; }

	public Argument[] arguments { get; set; }
}
