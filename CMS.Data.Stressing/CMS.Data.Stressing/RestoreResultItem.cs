using System.Collections.Generic;

namespace CMS.Data.Stressing;

public class RestoreResultItem
{
	public string Id { get; set; }

	public List<IRestoreResult> Operators { get; set; } = new List<IRestoreResult>();
}
