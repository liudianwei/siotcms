using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using Ao.Stock.Mirror;

namespace Ao.Stock.Kata.Copying;

public class SQLCognateCopying : SQLCopying
{
	public SQLCognateCopying(ISQLDatabaseInfo source, ISQLDatabaseInfo destination)
		: base(source, destination)
	{
	}

	protected virtual string GenerateQuerySql(ISQLDatabaseInfo info, string tableName)
	{
		return "SELECT * FROM " + info.CreateFullName(tableName);
	}

	protected override async Task CopyAsync(DbConnection sourceConn, DbConnection destConn, IEnumerable<string> tables, CancellationToken token)
	{
		foreach (string table in tables)
		{
			token.ThrowIfCancellationRequested();
			string sourceSql = GenerateQuerySql(Source, table);
			await new SQLCognateMirrorCopy(destConn, sourceSql, Destination.CreateFullName(table))
			{
				CommandTimeout = CommandTimeout
			}.CopyAsync();
		}
	}
}
