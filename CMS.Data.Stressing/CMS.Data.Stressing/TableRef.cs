using System.Collections.Generic;
using System.Linq;
using DatabaseSchemaReader.DataSchema;

namespace CMS.Data.Stressing;

public class TableRef
{
	public DatabaseTable Table { get; }

	public List<TableRef> TableRefs { get; }

	public TableRef(DatabaseTable table)
	{
		Table = table;
		TableRefs = new List<TableRef>();
	}

	public bool RefsNoRefs()
	{
		return TableRefs.All((TableRef x) => x.TableRefs.Count == 0);
	}

	public static List<TableRef> CreateRange(IList<DatabaseTable> tables)
	{
		List<TableRef> list = tables.Select((DatabaseTable x) => new TableRef(x)).ToList();
		foreach (TableRef item in list)
		{
			Create(item, list);
		}
		return list;
	}

	public static void Create(TableRef refs, List<TableRef> tableRefs)
	{
		foreach (DatabaseConstraint item in refs.Table.ForeignKeys)
		{
			TableRef tableRef = tableRefs.FirstOrDefault((TableRef x) => x.Table.Name == item.RefersToTable);
			if (tableRef != null)
			{
				refs.TableRefs.Add(tableRef);
			}
		}
	}

	public override string ToString()
	{
		return Table.Name + "[" + string.Join(",", Table.ForeignKeys.Select((DatabaseConstraint x) => x.Name + "(" + string.Join(",", x.Columns.Select((string y) => x.RefersToTable + "." + y)) + ")")) + "]";
	}
}
