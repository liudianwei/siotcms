using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using CMS.DataPersistence;

namespace CMS.Unit.Spc.Services;

public class QuerySingleListConverter : IAsyncConverter<ReaderWithTranslateResult, IQueryResult>
{
	public async Task<IQueryResult> ConvertAsync(ReaderWithTranslateResult input, CancellationToken token = default(CancellationToken))
	{
		List<object> list = new List<object>();
		IDataReader dataReader = input.DataReader;
		while (dataReader.Read())
		{
			list.Add(dataReader.GetValue(0));
		}
		return new ListQueryResult(list)
		{
			TranslateResult = input.TranslateResult
		};
	}
}
