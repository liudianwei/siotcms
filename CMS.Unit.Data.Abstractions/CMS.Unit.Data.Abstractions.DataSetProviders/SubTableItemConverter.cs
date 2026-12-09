using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using CMS.DataPersistence;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.Data.Abstractions.DataSetProviders;

public readonly struct SubTableItemConverter(SelectRequest request, List<WebQueryMulityResultItem> result, MigratorTypeInfo info, bool isSqlite) : IAsyncConverter<ReaderWithTranslateResult, IQueryResult>
{
	public SelectRequest Request { get; } = request;

	public List<WebQueryMulityResultItem> Result { get; } = result;

	public MigratorTypeInfo Info { get; } = info;

	public bool IsSqlite { get; } = isSqlite;

	public Task<IQueryResult> ConvertAsync(ReaderWithTranslateResult input, CancellationToken token = default(CancellationToken))
	{
		while (input.DataReader.Read())
		{
			token.ThrowIfCancellationRequested();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			for (int i = 0; i < Request.Fields.Count; i++)
			{
				string text = Request.AliasFields[i];
				object obj = null;
				try
				{
					obj = input.DataReader[text];
				}
				catch (Exception)
				{
					int num = text.IndexOf('_');
					string name = text.Substring(num + 1);
					try
					{
						obj = input.DataReader[name];
					}
					catch (Exception)
					{
						obj = null;
					}
				}
				string text2 = Request.Fields[i];
				if (obj == DBNull.Value)
				{
					dictionary[text2] = null;
				}
				else if (Info.GetFieldTypeOrUnknow(text2) == FieldType.日期 && obj != null)
				{
					DateTime dateTime = default;
					dateTime = ((!IsSqlite) ? ((DateTime)obj) : DateTime.Parse(obj.ToString()));
					dictionary[text2] = Info.FormatTime(text2, dateTime);
				}
				else
				{
					dictionary[text2] = obj;
				}
			}
			Result.Add(new WebQueryMulityResultItem(dictionary));
		}
		return Task.FromResult((IQueryResult)new EmptyQueryResult(input.TranslateResult));
	}
}
