using System.Collections.Generic;
using System.Linq;

namespace CMS.HotPlug.Manager.Models;

public class DeleteInvalidateResult
{
	public IEnumerable<HotPlugDeleteInvalidateResult>? Results { get; set; }

	public bool AllSucceed => Results?.All((HotPlugDeleteInvalidateResult o) => o.AllSucceed) ?? true;
}
