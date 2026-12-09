using System.Collections.Generic;
using System.Linq;

namespace CMS.HotPlug.Manager.Models;

public class RestoreInvalidateResult
{
	public IEnumerable<HotPlugRestoreInvalidateResult>? Results { get; set; }

	public IEnumerable<HotPlugDeleteInstallResult>? DeleteResults { get; set; }

	public bool AllSucceed => Results?.All((HotPlugRestoreInvalidateResult o) => o.AllSucceed) ?? true;
}
