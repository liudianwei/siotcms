using System.Collections.Generic;

namespace CMS.Unit.Peripheral.Respository.Abstractions.Models;

public class ChannelTree
{
	public int PeripheralId { get; set; }

	public string? PeripheralName { get; set; }

	public List<ChannelTreeItem>? Channels { get; set; }
}
