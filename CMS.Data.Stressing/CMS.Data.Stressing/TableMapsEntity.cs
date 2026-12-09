using System.Collections.Generic;

namespace CMS.Data.Stressing;

public class TableMapsEntity
{
	public string LogId { get; set; }

	public Dictionary<string, List<TableIdentity>> TableIdentities { get; set; }
}
