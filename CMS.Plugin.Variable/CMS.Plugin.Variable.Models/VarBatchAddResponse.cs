using System.Collections.Generic;

namespace CMS.Plugin.Variable.Models;

public class VarBatchAddResponse
{
	public IEnumerable<VarTagUpdateWithHistoricDTO>? Tags { get; set; }

	public IList<string> ConflictTagNames { get; set; } = new List<string>();
}
