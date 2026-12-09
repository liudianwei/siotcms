using System.Collections.Generic;
using Diagnostics.Helpers.Models;

namespace CMS.Framework.Diagnostics;

internal class ProcessSnapShot
{
	public double CpuUsaged { get; set; }

	public RuntimeSnapshot RuntimeSnapshot { get; set; }

	public IReadOnlyDictionary<string, double>? ThreadUserTime { get; set; }
}
