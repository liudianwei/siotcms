using System.Collections.Generic;

namespace CMS.Unit.Peripheral.Models;

public class PeripheralForceRequest
{
	public int PeripheralId { get; set; }

	public bool AllChannel { get; set; }

	public bool AllCapabilities { get; set; }

	public List<string>? ForceChannelId { get; set; }

	public List<string>? ForceCapabilities { get; set; }

	public bool ContainsChannel(string channel)
	{
		if (AllChannel)
		{
			return true;
		}
		if (ForceChannelId == null || ForceChannelId.Count == 0)
		{
			return true;
		}
		return ForceChannelId.Contains(channel);
	}

	public bool ContainsCapablibity(string capability)
	{
		if (AllCapabilities)
		{
			return true;
		}
		if (ForceCapabilities == null)
		{
			return false;
		}
		return ForceCapabilities.Contains(capability);
	}
}
