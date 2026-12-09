using System.Collections.Generic;
using System.Linq;

namespace CMS.HotPlug.Manager.Models;

public class UninstallResult
{
	public IEnumerable<HotPlugUninstallResult>? Results { get; set; }

	public bool AllSucceed => Results?.All((HotPlugUninstallResult o) => o.AllSucceed) ?? true;
}
