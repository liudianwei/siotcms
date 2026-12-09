using System.Collections.Generic;
using System.Linq;

namespace CMS.HotPlug.Manager.Models;

public class InstallResult
{
	public bool CancelInstallation { get; set; }

	public IEnumerable<HotPlugInstallResult>? Results { get; set; }

	public bool AllSucceed => Results?.All((HotPlugInstallResult o) => o.AllSucceed) ?? true;

	public bool IsUpgrade { get; set; }
}
