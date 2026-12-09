using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using CMS.DataPersistence.Internals;
using Microsoft.Extensions.Logging;
using SqlKata;
using SqlKata.Compilers;

namespace CMS.DataPersistence.SQL.Sqlkata;

public class KataSQLQueryExecuter : SQLQueryExecuter<Query>
{
	public Compiler Compiler { get; }

	public int? FieldCount { get; set; }

	public KataSQLQueryExecuter(DbConnection dbConnection, Compiler compiler, ILogger logger)
		: base(dbConnection, logger)
	{
		Compiler = compiler;
	}

	public KataSQLQueryExecuter(DbConnection dbConnection, Compiler compiler, int fieldCount, ILogger logger)
		: base(dbConnection, logger)
	{
		Compiler = compiler;
		FieldCount = fieldCount;
	}

	public override async Task<long> CountAsync(Query query, QueryExecuteContext context)
	{
		using (DataPerisistenceActivity.source.StartActivity("Kata.Count"))
		{
			SqlResult sqlResult = Compiler.Compile(query);
			DbConnection dbConnection = GetDbConnection(query, context);
			using DbCommand command = dbConnection.CreateCommand(sqlResult.Sql, sqlResult.NamedBindings);
			using DbDataReader dbDataReader = await command.ExecuteReaderAsync();
			int num = 0;
			while (dbDataReader.Read())
			{
				num += dbDataReader.GetInt32(0);
			}
			DataPerisistenceActivity.KataCountResult(Logger, num, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence.SQL.SqlKata\\KataSQLQueryExecuter.cs", "CountAsync", 43);
			return num;
		}
	}

	public override IQueryTranslateResult GetQueryInfo(Query query, QueryExecuteContext context)
	{
		SqlResult sqlResult = Compiler.Compile(query);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		for (int i = 0; i < sqlResult.Bindings.Count; i++)
		{
			dictionary["@p" + i] = sqlResult.Bindings[i];
		}
		DataPerisistenceActivity.CompiledQueryString(sqlResult.Sql, string.Join(",", sqlResult.NamedBindings.Select((KeyValuePair<string, object> x) => $"{x.Key}={x.Value}")), default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\BuildingBlocks\\DataPersistence\\CMS.DataPersistence.SQL.SqlKata\\KataSQLQueryExecuter.cs", "GetQueryInfo", 57);
		return new QueryTranslateResult(sqlResult.Sql, dictionary);
	}

	protected override string GetQueryString(Query query, QueryExecuteContext context)
	{
		return Compiler.Compile(query).RawSql;
	}
}
