using System.Collections.Generic;

namespace CMS.DataPersistence;

public class UpdateResult
{
	public IDictionary<string, object?> Datas { get; set; } = new Dictionary<string, object>();
}
