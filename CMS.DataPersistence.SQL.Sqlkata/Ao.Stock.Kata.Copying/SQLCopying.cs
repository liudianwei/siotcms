using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using DatabaseSchemaReader;
using DatabaseSchemaReader.Compare;
using DatabaseSchemaReader.DataSchema;

namespace Ao.Stock.Kata.Copying;

public class SQLCopying(ISQLDatabaseInfo source, ISQLDatabaseInfo destination) : SQLCopyingBase(source, destination)
{
	public bool SynchronousStructure { get; set; } = true;

	public bool WithDelete { get; set; } = true;

	public IEnumerable<string>? TableFilter { get; set; }

	public SqlSyncTypes SyncType { get; set; } = SqlSyncTypes.Tables;

	public int CommandTimeout { get; set; } = 300;

	public bool IsSqlserver { get; set; }

	protected override async Task OnRunningAsync(CancellationToken token = default(CancellationToken))
	{
		if (SynchronousStructure)
		{
			await SynchronousStructureAsync(token);
		}
		if (!WithDelete)
		{
			return;
		}
		foreach (string item in await GetTablesAsync(token))
		{
			string sql = GenerateDeleteSql(Destination, item);
			await Destination.DbConnection.ExecuteNonQueryAsync(sql, null, CommandTimeout, token);
		}
	}

	protected override async Task CopyAsync(DbConnection sourceConn, DbConnection destConn, IEnumerable<string> tables, CancellationToken token)
	{
		foreach (string table in tables)
		{
			token.ThrowIfCancellationRequested();
			using DbCommand sourceCommand = sourceConn.CreateCommand();
			sourceCommand.CommandText = Source.CreateQuerySql(table);
			using DbDataReader reader = sourceCommand.ExecuteReader();
			string named = Destination.MethodWrapper.Quto(table);
			await new InternalSQLMirrorCopy(reader, new QueryTranslateResult(sourceCommand.CommandText), new SQLMirrorTarget(destConn, named), Destination.MethodWrapper, BatchSize)
			{
				IsSqlServer = IsSqlserver
			}.CopyAsync();
		}
	}

	protected override Task<IEnumerable<string>> GetTablesAsync(CancellationToken token = default(CancellationToken))
	{
		IEnumerable<string> source = from x in new DatabaseReader(Source.DbConnection)
			{
				Owner = Source.Database
			}.TablesQuickView()
			select x.Name;
		if (TableFilter != null)
		{
			source = source.Where((string x) => TableFilter.Contains(x));
		}
		return Task.FromResult((IEnumerable<string>)source.ToList());
	}

	protected void ReadSync(DatabaseReader reader)
	{
		if ((SyncType & SqlSyncTypes.Tables) != 0)
		{
			reader.AllTables();
		}
		if ((SyncType & SqlSyncTypes.StoredProcedures) != 0)
		{
			reader.AllStoredProcedures();
		}
		if ((SyncType & SqlSyncTypes.Views) != 0)
		{
			reader.AllViews();
		}
		if ((SyncType & SqlSyncTypes.Users) != 0)
		{
			reader.AllUsers();
		}
		if ((SyncType & SqlSyncTypes.Schemas) != 0)
		{
			reader.AllSchemas();
		}
		DatabaseSchemaFixer.UpdateReferences(reader.DatabaseSchema);
	}

	private void CleanTriggers(IEnumerable<DatabaseTable> tables)
	{
		foreach (DatabaseTable table in tables)
		{
			table.Triggers.Clear();
		}
	}

	public virtual async Task SynchronousStructureAsync(CancellationToken token = default(CancellationToken))
	{
		DatabaseReader databaseReader = new DatabaseReader(Source.DbConnection)
		{
			Owner = Source.Database
		};
		DatabaseReader databaseReader2 = new DatabaseReader(Destination.DbConnection)
		{
			Owner = Destination.Database
		};
		ReadSync(databaseReader);
		ReadSync(databaseReader2);
		CleanTriggers(databaseReader.DatabaseSchema.Tables);
		CleanTriggers(databaseReader2.DatabaseSchema.Tables);
		if (TableFilter != null)
		{
			databaseReader.DatabaseSchema.Tables.RemoveAll((DatabaseTable x) => !TableFilter.Contains(x.Name));
		}
		foreach (DatabaseTable table in databaseReader.DatabaseSchema.Tables)
		{
			table.SchemaOwner = Destination.Database;
		}
		string text = new CompareSchemas(databaseReader2.DatabaseSchema, databaseReader.DatabaseSchema).Execute();
		if (!string.IsNullOrEmpty(text))
		{
			await Destination.DbConnection.ExecuteNonQueryAsync(text, null, CommandTimeout, token);
		}
	}
}
