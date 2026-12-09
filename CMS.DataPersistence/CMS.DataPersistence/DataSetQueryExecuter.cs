using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using CMS.DataPersistence.Internals;
using Microsoft.Extensions.Logging;

namespace CMS.DataPersistence;

public abstract class DataSetQueryExecuter<TQuery> : AdoNetQueryExecuter<TQuery>
{
	protected DataSetQueryExecuter(ILogger logger)
		: base(logger)
	{
	}

	protected override Task<IQueryResult> QueryFromReaderAsync(TQuery query, QueryExecuteContext context, DbDataReader reader, IQueryTranslateResult queryInfo)
	{
		using (DataPerisistenceActivity.source.StartActivity("QueryExportToDataSet"))
		{
			DataSet dataSet = new DataSet();
			DataSetQueryResult result = new DataSetQueryResult(dataSet);
			int num = 0;
			while (reader.NextResult())
			{
				DataTable dataTable = new DataTable();
				bool flag = true;
				while (reader.Read())
				{
					if (flag)
					{
						for (int i = 0; i < reader.FieldCount; i++)
						{
							dataTable.Columns.Add(reader.GetName(i), reader.GetFieldType(i));
						}
						flag = false;
					}
					DataRow dataRow = dataTable.NewRow();
					num++;
					for (int j = 0; j < reader.FieldCount; j++)
					{
						dataRow[j] = reader.GetValue(j);
					}
				}
				dataSet.Tables.Add(dataTable);
			}
			DataPerisistenceActivity.QueryExportToDataSetDone(Logger, num, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\DataSetQueryExecuter.cs", "QueryFromReaderAsync", 46);
			return Task.FromResult((IQueryResult)result);
		}
	}
}
