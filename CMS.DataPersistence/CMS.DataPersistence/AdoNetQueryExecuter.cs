using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using CMS.DataPersistence.Internals;
using Microsoft.Extensions.Logging;

namespace CMS.DataPersistence;

public abstract class AdoNetQueryExecuter<TQuery> : IUndefinedQueryExecuter<TQuery>
{
	private static readonly IReadOnlyDictionary<string, object> EmptyArgs = new Dictionary<string, object>(0);

	public ILogger Logger { get; }

	protected AdoNetQueryExecuter(ILogger logger)
	{
		Logger = logger;
	}

	protected abstract DbConnection GetDbConnection(TQuery query, QueryExecuteContext context);

	protected abstract string GetQueryString(TQuery query, QueryExecuteContext context);

	public virtual IQueryTranslateResult GetQueryInfo(TQuery query, QueryExecuteContext context)
	{
		QueryTranslateResult queryTranslateResult = new QueryTranslateResult(GetQueryString(query, context), EmptyArgs);
		DataPerisistenceActivity.CompiledQueryString(queryTranslateResult.QueryString, string.Join(",", queryTranslateResult.Args.Select((KeyValuePair<string, object> x) => $"{x.Key}={x.Value}")), default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\AdoNetQueryExecuter.cs", "GetQueryInfo", 41);
		return queryTranslateResult;
	}

	public virtual async Task<IQueryResult> ExecuteAsync(TQuery query, QueryExecuteContext context)
	{
		using Activity activity = DataPerisistenceActivity.source.StartActivity("AdoNet.Execute");
		IQueryTranslateResult queryInfo = GetQueryInfo(query, context);
		try
		{
			DbConnection dbc = GetDbConnection(query, context);
			DataPerisistenceActivity.StartExecute(dbc.Database, dbc.State, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\AdoNetQueryExecuter.cs", "ExecuteAsync", 52);
			if (dbc.State != ConnectionState.Open)
			{
				await dbc.OpenAsync();
			}
			using DbCommand command = dbc.CreateCommand(queryInfo.QueryString, queryInfo.Args);
			using DbDataReader reader = await command.ExecuteReaderAsync();
			return await QueryFromReaderAsync(query, context, reader, queryInfo);
		}
		catch (Exception ex)
		{
			activity?.SetStatus(ActivityStatusCode.Error);
			DataPerisistenceActivity.ExecuteFail(ex, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence\\AdoNetQueryExecuter.cs", "ExecuteAsync", 70);
			throw;
		}
	}

	protected abstract Task<IQueryResult> QueryFromReaderAsync(TQuery query, QueryExecuteContext context, DbDataReader reader, IQueryTranslateResult queryInfo);

	public abstract Task<long> CountAsync(TQuery query, QueryExecuteContext context);
}
