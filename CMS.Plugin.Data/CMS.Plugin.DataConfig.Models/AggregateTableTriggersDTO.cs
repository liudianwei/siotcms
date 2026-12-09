using System.Collections.Generic;

namespace CMS.Plugin.DataConfig.Models;

public class AggregateTableTriggersDTO
{
	public bool RealTime { get; set; }

	public List<FilingTableTriggersDTO> Triggers { get; set; } = new List<FilingTableTriggersDTO>();
}
