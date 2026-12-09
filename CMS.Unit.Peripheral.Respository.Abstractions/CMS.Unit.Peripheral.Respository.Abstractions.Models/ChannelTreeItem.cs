using System.Collections.Generic;

namespace CMS.Unit.Peripheral.Respository.Abstractions.Models;

public class ChannelTreeItem
{
	public string? ChannelId { get; set; }

	public string? ChannelName { get; set; }

	public List<ChannelTreeCapability>? Capabilities { get; set; }
}
