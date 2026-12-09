using System.Collections.Generic;
using System.Linq;

namespace CMS.HotPlug.Manager.Models;

public class InvalidateResult
{
	public IEnumerable<HotPlugInvalidateResult>? Results { get; set; }

	public bool AllSucceed => Results?.All((HotPlugInvalidateResult o) => o.AllSucceed) ?? true;
}
