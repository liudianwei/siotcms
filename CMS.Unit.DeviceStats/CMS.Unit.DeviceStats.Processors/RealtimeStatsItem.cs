using System;

namespace CMS.Unit.DeviceStats.Processors;

public class RealtimeStatsItem : StatsItem
{
	public decimal? Output { get; set; }

	public decimal? Defect { get; set; }

	public decimal? OutputValue { get; set; }

	public decimal? DefectValue { get; set; }

	public DateTime? LastSaveTime { get; set; }
}
