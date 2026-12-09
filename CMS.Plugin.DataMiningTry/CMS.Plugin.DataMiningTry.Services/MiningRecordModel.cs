using System;
using System.Collections.Generic;

namespace CMS.Plugin.DataMiningTry.Services;

public class MiningRecordModel
{
	public string? Id { get; set; }

	public List<MiningRecorder>? Recorders { get; set; }

	public string[]? Variables { get; set; }

	public DateTime CreateTime { get; set; }

	public DateTime EndTime { get; set; }
}
