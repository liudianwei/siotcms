using System;
using Ao.Stock.Kata;
using Ao.Stock.Querying;
using CMS.DataPersistence.Data;
using SqlKata;

namespace CMS.DataPersistence.SQL.Sqlkata;

public static class DataSourceProviderProxyExtensions
{
	public static DefaultMetadataVisitor<DefaultQueryContext> GetMetadataVisitor(this IDataSourceProvider proxy, Query query)
	{
		if (KnowsDbCode.IsMysql(proxy.Name) || KnowsDbCode.IsMariaDB(proxy.Name))
		{
			return KataMetadataVisitor.Mysql(query);
		}
		if (KnowsDbCode.IsSqlServer(proxy.Name))
		{
			return KataMetadataVisitor.SqlServer(query);
		}
		if (KnowsDbCode.IsSqlite(proxy.Name))
		{
			return KataMetadataVisitor.Sqlite(query);
		}
		if (KnowsDbCode.IsPostgreSql(proxy.Name))
		{
			return KataMetadataVisitor.PostgrSql(query);
		}
		throw new NotSupportedException(proxy.Name);
	}
}
