using System.Collections.Generic;
using System.Linq;

namespace CMS.Plugin.DataMiningTry.Services;

public class MiningRecorder
{
	public string? Variable { get; set; }

	public List<MiningRecord>? Records { get; set; }

	public List<MiningRecord> Sort()
	{
		return Records.OrderBy((MiningRecord x) => x.Time).ToList();
	}
}
