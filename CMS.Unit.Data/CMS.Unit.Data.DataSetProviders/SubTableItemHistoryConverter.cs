using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using CMS.DataPersistence;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;

namespace CMS.Unit.Data.DataSetProviders;

internal readonly struct SubTableItemHistoryConverter(SelectRequest request, List<WebQueryMulityResultItem> result) : IAsyncConverter<ReaderWithTranslateResult, IQueryResult>
{
	public SelectRequest Request { get; } = request;

	public List<WebQueryMulityResultItem> Result { get; } = result;

	public Task<IQueryResult> ConvertAsync(ReaderWithTranslateResult input, CancellationToken token = default(CancellationToken))
	{
		while (input.DataReader.Read())
		{
			token.ThrowIfCancellationRequested();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			for (int i = 0; i < Request.Fields.Count; i++)
			{
				string name = Request.AliasFields[i];
				object obj = null;
				if (input.DataReader.GetOrdinal(name) != -1)
				{
					obj = input.DataReader[name];
				}
				string key = Request.Fields[i];
				if (obj == DBNull.Value)
				{
					dictionary[key] = null;
				}
				else if (obj is DateTime dateTime)
				{
					dictionary[key] = dateTime.ToString("yyyy-MM-dd HH:mm:ss");
				}
				else
				{
					dictionary[key] = obj;
				}
			}
			Result.Add(new WebQueryMulityResultItem(dictionary));
		}
		return Task.FromResult((IQueryResult)new EmptyQueryResult(input.TranslateResult));
	}
}
