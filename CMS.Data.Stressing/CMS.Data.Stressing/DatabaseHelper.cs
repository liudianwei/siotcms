using System.Collections.Generic;
using System.Linq;
using DatabaseSchemaReader.DataSchema;

namespace CMS.Data.Stressing;

public static class DatabaseHelper
{
	public static IList<TableRef> SortTable(IList<DatabaseTable> tables)
	{
		List<TableRef> list = TableRef.CreateRange(tables);
		List<TableRef> creating = new List<TableRef>();
		while (list.Count != creating.Count)
		{
			IEnumerable<TableRef> collection = from x in list.Except(creating)
				where x.TableRefs.Count == 0 || x.TableRefs.All((TableRef y) => creating.Contains(y))
				select x;
			creating.AddRange(collection);
		}
		return creating;
	}
}
