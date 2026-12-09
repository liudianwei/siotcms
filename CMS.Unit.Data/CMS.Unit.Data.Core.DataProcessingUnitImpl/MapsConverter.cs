using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using CMS.DataPersistence;
using Collections.Pooled;

namespace CMS.Unit.Data.Core.DataProcessingUnitImpl;

internal class MapsConverter : IAsyncConverter<ReaderWithTranslateResult, IQueryResult>
{
	public IList<IDictionary<string, object?>> Maps { get; }

	public MapsConverter(IList<IDictionary<string, object?>> maps)
	{
		Maps = maps;
	}

	public Task<IQueryResult> ConvertAsync(ReaderWithTranslateResult input, CancellationToken token = default(CancellationToken))
	{
		string[] array = null;
		while (input.DataReader.Read())
		{
			if (array == null)
			{
				array = input.DataReader.GetNames();
			}
			PooledDictionary<string, object> pooledDictionary = new PooledDictionary<string, object>(input.DataReader.FieldCount, ClearMode.Auto);
			Maps.Add(pooledDictionary);
			for (int i = 0; i < input.DataReader.FieldCount; i++)
			{
				object obj = input.DataReader[i];
				if (obj == DBNull.Value)
				{
					pooledDictionary[array[i]] = null;
				}
				else
				{
					pooledDictionary[array[i]] = obj;
				}
			}
		}
		return Task.FromResult((IQueryResult)new EmptyQueryResult(input.TranslateResult));
	}

	public void Dispose()
	{
	}
}
