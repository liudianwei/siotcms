using System.Collections.Generic;

namespace CMS.Data.Stressing;

internal class MigrationInfo
{
	public string ProviderName { get; set; }

	public string TableName { get; set; }

	public IList<EFMigrationItem> Items { get; set; }

	public bool HasException { get; set; }
}
