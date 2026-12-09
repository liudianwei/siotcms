using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using CMS.DataPersistence;

namespace CMS.Unit.Spc.Services;

public class QueryDictionaryListConverter : IAsyncConverter<ReaderWithTranslateResult, IQueryResult>
{
	private readonly string[] _measureNames;

	public QueryDictionaryListConverter(string[] measureNames)
	{
		_measureNames = measureNames;
	}

	public async Task<IQueryResult> ConvertAsync(ReaderWithTranslateResult input, CancellationToken token = default(CancellationToken))
	{
		List<IDictionary<string, object>> list = new List<IDictionary<string, object>>();
		IDataReader dataReader = input.DataReader;
		while (dataReader.Read())
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			for (int i = 0; i < _measureNames.Length; i++)
			{
				dictionary[_measureNames[i]] = dataReader.GetValue(i);
			}
			list.Add(dictionary);
		}
		return new DictionaryListQueryResult(list);
	}
}
