using System.Collections.Generic;
using System.Linq;

namespace CMS.HotPlug.Manager.Models;

public class ExportResult
{
	public string? PackageFullName { get; set; }

	public IEnumerable<HotPlugExportResult>? Results { get; set; }

	public bool AllSucceed => Results?.All((HotPlugExportResult o) => o.AllSucceed) ?? true;
}
