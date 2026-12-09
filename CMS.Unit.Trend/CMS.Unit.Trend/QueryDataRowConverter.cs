using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using CMS.DataPersistence;

namespace CMS.Unit.Trend;

public class QueryDataRowConverter : IAsyncConverter<ReaderWithTranslateResult, IQueryResult>
{
	public Task<IQueryResult> ConvertAsync(ReaderWithTranslateResult input, CancellationToken token = default(CancellationToken))
	{
		DataSet dataSet = new DataSet();
		DataSetQueryResult result = new DataSetQueryResult(dataSet)
		{
			TranslateResult = input.TranslateResult
		};
		DataTable dataTable = new DataTable();
		bool flag = true;
		while (!token.IsCancellationRequested && input.DataReader.Read())
		{
			if (flag)
			{
				for (int i = 0; i < input.DataReader.FieldCount; i++)
				{
					dataTable.Columns.Add(input.DataReader.GetName(i), input.DataReader.GetFieldType(i));
				}
				flag = false;
			}
			DataRow dataRow = dataTable.NewRow();
			for (int j = 0; j < input.DataReader.FieldCount; j++)
			{
				dataRow[j] = input.DataReader.GetValue(j);
			}
			dataTable.Rows.Add(dataRow);
		}
		dataSet.Tables.Add(dataTable);
		return Task.FromResult((IQueryResult)result);
	}
}
