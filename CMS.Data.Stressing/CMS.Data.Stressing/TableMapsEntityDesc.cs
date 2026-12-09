using System.Collections.Generic;

namespace CMS.Data.Stressing;

public class TableMapsEntityDesc
{
	public string LogId { get; set; }

	public Dictionary<string, List<TableIdentityDesc>> TableIdentities { get; set; }
}
