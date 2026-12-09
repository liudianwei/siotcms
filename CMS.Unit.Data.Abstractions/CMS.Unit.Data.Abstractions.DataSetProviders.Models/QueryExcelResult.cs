using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using MiniExcelLibs;

namespace CMS.Unit.Data.Abstractions.DataSetProviders.Models;

public class QueryExcelResult : QueryExcelResultBase
{
	public IEnumerable<string> AggerSet { get; }

	public DataSet DataSet { get; }

	public QueryExcelResult(IEnumerable<string> aggerSet, IList<GetDataResultBack?> backs, DataSet dataSet)
		: base(backs)
	{
		DataSet = dataSet;
		AggerSet = aggerSet;
	}

	protected override void OnToExceling()
	{
		if (DataSet == null)
		{
			return;
		}
		HashSet<string> constNames = new HashSet<string>(2);
		constNames.Add("_id");
		foreach (DataTable table in DataSet.Tables)
		{
			if (AggerSet != null && !AggerSet.Contains(table.TableName))
			{
				continue;
			}
			List<DataColumn> list = (from x in table.Columns.OfType<DataColumn>()
				where constNames.Contains(x.ColumnName)
				select x).ToList();
			if (list.Count == 0)
			{
				continue;
			}
			foreach (DataColumn item in list)
			{
				table.Columns.Remove(item);
			}
		}
	}

	public override bool ToExcel(Stream stream)
	{
		if (DataSet != null)
		{
			stream.SaveAs(DataSet);
			return true;
		}
		return false;
	}

	protected override void OnDisposed()
	{
		DataSet?.Dispose();
	}
}
