using System;
using System.Collections.Generic;

namespace CMS.Data.Stressing;

public class DataDatabaseTableExcluder : HashSet<string>
{
	public DataDatabaseTableExcluder()
		: base((IEqualityComparer<string>?)StringComparer.OrdinalIgnoreCase)
	{
	}
}
