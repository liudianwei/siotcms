using System.Collections.Generic;

namespace CMS.DataPersistence.SQL.Sqlkata;

internal class DynamicUpdateInfo
{
	public IDictionary<string, object?>? Data { get; set; }

	public IDictionary<string, object?>? Origin { get; set; }
}
