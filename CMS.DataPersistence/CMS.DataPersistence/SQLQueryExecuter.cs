using System;
using System.Data.Common;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using CMS.DataPersistence.Internals;
using Microsoft.Extensions.Logging;

namespace CMS.DataPersistence;

public abstract class SQLQueryExecuter<TQuery> : AdoNetQueryExecuter<TQuery>, IDisposable
{
	public DbConnection DbConnection { get; }

	protected SQLQueryExecuter(DbConnection dbConnection, ILogger logger)
		: base(logger)
	{
		DbConnection = dbConnection;
	}

	public void Dispose()
	{
		DbConnection?.Dispose();
		GC.SuppressFinalize(this);
	}

	protected override DbConnection GetDbConnection(TQuery query, QueryExecuteContext context)
	{
		return DbConnection;
	}

	protected override async Task<IQueryResult> QueryFromReaderAsync(TQuery query, QueryExecuteContext context, DbDataReader reader, IQueryTranslateResult queryInfo)
	{
		using (DataPerisistenceActivity.source.StartActivity("QueryConvert"))
		{
			if (context.HasConverter)
			{
				IAsyncConverter<ReaderWithTranslateResult, IQueryResult> dataConverter = context.GetDataConverter<ReaderWithTranslateResult, IQueryResult>();
				if (dataConverter != null)
				{
					using (dataConverter as IDisposable)
					{
						try
						{
							DataPerisistenceActivity.QueryConvertStart(dataConverter.GetType().FullName, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\SQLQueryExecuter.cs", "QueryFromReaderAsync", 52);
							return await dataConverter.ConvertAsync(new ReaderWithTranslateResult(reader, queryInfo));
						}
						catch (Exception ex)
						{
							DataPerisistenceActivity.QueryConvertFail(ex, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\SQLQueryExecuter.cs", "QueryFromReaderAsync", 57);
							throw;
						}
					}
				}
			}
			throw new InvalidOperationException("Must has converter");
		}
	}
}
