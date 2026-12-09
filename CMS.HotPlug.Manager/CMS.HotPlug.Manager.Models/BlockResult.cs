using System.Collections.Generic;
using System.Linq;

namespace CMS.HotPlug.Manager.Models;

public class BlockResult
{
	public IEnumerable<HotPlugBlockResult>? Results { get; set; }

	public bool AllSucceed => Results?.All((HotPlugBlockResult o) => o.AllSucceed) ?? true;
}
