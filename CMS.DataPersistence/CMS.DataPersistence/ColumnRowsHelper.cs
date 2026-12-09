using System.Collections.Generic;
using System.Linq;

namespace CMS.DataPersistence;

public static class ColumnRowsHelper
{
	public static List<IDictionary<string, object?>> CastToMap(IEnumerable<string> columns, IEnumerable<IEnumerable<object?>> values)
	{
		List<string> list = columns.ToList();
		List<IDictionary<string, object>> list2 = new List<IDictionary<string, object>>();
		foreach (IEnumerable<object> value in values)
		{
			_ = value;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (IEnumerable<object> value2 in values)
			{
				using IEnumerator<object> enumerator3 = value2.GetEnumerator();
				enumerator3.MoveNext();
				for (int i = 0; i < list.Count; i++)
				{
					dictionary[list[i]] = enumerator3.Current;
					enumerator3.MoveNext();
				}
			}
			list2.Add(dictionary);
		}
		return list2;
	}
}
