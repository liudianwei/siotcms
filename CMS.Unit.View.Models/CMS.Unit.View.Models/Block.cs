using System;

namespace CMS.Unit.View.Models;

[Obsolete]
public class Block
{
	public BlockChildren[] children { get; set; }

	public BlockEvent @event { get; set; }
}
