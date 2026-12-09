using System.Collections.Generic;
using System.Linq;

namespace CMS.Data.Stressing;

public class UnpackResult
{
	public IList<RestoreResultItem> Items { get; }

	public bool AllSucceed
	{
		get
		{
			if (Items.Count == 0)
			{
				return true;
			}
			return Items.All((RestoreResultItem x) => x.Operators.All((IRestoreResult y) => y.FailOperatorCount == 0));
		}
	}

	public List<string> NoSucceedTableNames
	{
		get
		{
			List<string> list = new List<string>();
			foreach (IRestoreResult item in Items.SelectMany((RestoreResultItem x) => x.Operators))
			{
				if (item is RestoreTablesOperator restoreTablesOperator)
				{
					list.AddRange(restoreTablesOperator.FailTableNames);
				}
				else if (item is RestoreOneOperator { Succeed: false } restoreOneOperator)
				{
					list.Add(restoreOneOperator.OperatorName);
				}
			}
			return list;
		}
	}

	public UnpackResult(IList<RestoreResultItem> items)
	{
		Items = items;
	}
}
