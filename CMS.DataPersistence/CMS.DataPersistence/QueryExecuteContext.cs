using System.Collections.Generic;
using Ao.Stock.Mirror;

namespace CMS.DataPersistence;

public class QueryExecuteContext : QueryRequest
{
	public bool QuerySingleColumn { get; set; }

	public object? QueryDataTranslation { get; set; }

	public bool HasConverter => QueryDataTranslation != null;

	public Dictionary<string, Dictionary<string, object>> MergeResults { get; set; }

	public IAsyncConverter<TInput, TOutput>? GetDataConverter<TInput, TOutput>()
	{
		return QueryDataTranslation as IAsyncConverter<TInput, TOutput>;
	}

	public void SetDataConverter<TInput, TOutput>(IAsyncConverter<TInput, TOutput> converter)
	{
		QueryDataTranslation = converter;
	}
}
