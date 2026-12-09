using System.Collections.Generic;

namespace CMS.Unit.Data.Services;

public class ModifyRequest
{
	public int[]? Deletes { get; set; }

	public Dictionary<string, Dictionary<string, string>>? Updates { get; set; }

	public Dictionary<string, string>[] Inserts { get; set; }
}
