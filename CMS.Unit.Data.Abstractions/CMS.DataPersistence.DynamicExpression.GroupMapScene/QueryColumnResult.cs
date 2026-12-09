using System.Collections.Generic;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class QueryColumnResult
{
	public string DataSetId { get; set; }

	public List<object> Values { get; set; }

	public bool IsMultipleLanguage { get; set; }
}
