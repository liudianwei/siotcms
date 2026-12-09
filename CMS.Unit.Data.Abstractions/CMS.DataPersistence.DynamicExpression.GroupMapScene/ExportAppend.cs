using System.Collections.Generic;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class ExportAppend
{
	public List<string> Headers { get; set; }

	public List<Dictionary<string, object>> Rows { get; set; }
}
