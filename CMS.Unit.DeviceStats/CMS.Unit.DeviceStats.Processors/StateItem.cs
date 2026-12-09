using System;

namespace CMS.Unit.DeviceStats.Processors;

public class StateItem
{
	public Guid DeviceId { get; set; }

	public string DeviceName { get; set; }

	public string State { get; set; } = string.Empty;

	public DateTime StateTime { get; set; }

	public DateTime LastSaveTime { get; set; }
}
