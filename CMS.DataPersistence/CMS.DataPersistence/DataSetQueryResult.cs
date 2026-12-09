using System;
using System.Collections;
using System.Data;
using Ao.Stock.Mirror;

namespace CMS.DataPersistence;

public class DataSetQueryResult : IQueryResult, IDisposable, IEnumerable, IQueryPathObtained
{
	private class Enumerator : IEnumerator
	{
		private readonly DataSet set;

		private int tableIndex;

		private int rowIndex;

		public object Current => set.Tables[tableIndex].Rows[rowIndex];

		public Enumerator(DataSet set)
		{
			this.set = set;
			Reset();
		}

		public bool MoveNext()
		{
			rowIndex++;
			if (rowIndex > set.Tables[tableIndex].Rows.Count)
			{
				tableIndex++;
				rowIndex = 0;
			}
			if (tableIndex < set.Tables.Count)
			{
				return rowIndex < set.Tables[tableIndex].Rows.Count;
			}
			return false;
		}

		public void Reset()
		{
			tableIndex = 0;
			rowIndex = -1;
		}
	}

	public bool SupportCount => true;

	public int Count
	{
		get
		{
			int num = 0;
			for (int i = 0; i < DataSet.Tables.Count; i++)
			{
				num += DataSet.Tables[i].Rows.Count;
			}
			return num;
		}
	}

	public IQueryTranslateResult? TranslateResult { get; set; }

	public DataSet DataSet { get; }

	public DataSetQueryResult(DataSet dataSet)
	{
		DataSet = dataSet;
	}

	public virtual void Dispose()
	{
		DataSet.Dispose();
		GC.SuppressFinalize(this);
	}

	public IEnumerator GetEnumerator()
	{
		return new Enumerator(DataSet);
	}
}
