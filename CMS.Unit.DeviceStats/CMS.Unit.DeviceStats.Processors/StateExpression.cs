using System;

namespace CMS.Unit.DeviceStats.Processors;

public class StateExpression
{
	public Guid DeviceId { get; set; }

	public string State { get; set; } = string.Empty;

	public string Expression { get; set; } = string.Empty;

	public string[] Variables { get; set; }
}
