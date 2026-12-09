using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace FastBIRe;

public abstract class TableServiceBase
{
	public MigrationService Migration { get; }

	public TableServiceBase(MigrationService migration)
	{
		Migration = migration;
	}

	public Task<int> SyncIndexAsync(string destTable, SourceTableDefine tableDefine, CancellationToken token = default(CancellationToken))
	{
		return Migration.SyncIndexAutoAsync(destTable, tableDefine, null, null, null, token);
	}

	public Task<int> MigrationAsync(string tableName, IReadOnlyList<TableColumnDefine> news, CancellationToken token = default(CancellationToken))
	{
		SourceTableColumnBuilder columnBuilder = Migration.GetColumnBuilder();
		return MigrationAsync(tableName, news, columnBuilder.CloneWith(news, (TableColumnDefine x) =>
		{
			x.Id = x.Field;
			return x;
		}), token);
	}

	public Task<int> MigrationAsync(string destTable, SourceTableDefine tableDefine, bool syncSource, CancellationToken token = default(CancellationToken))
	{
		SourceTableColumnBuilder columnBuilder = Migration.GetColumnBuilder();
		return MigrationAsync(destTable, tableDefine, columnBuilder.CloneWith(tableDefine.Columns, (SourceTableColumnDefine x) =>
		{
			x.Id = x.Field;
			return x;
		}), syncSource, token);
	}

	public Task<int> MigrationAsync(string destTable, SourceTableDefine tableDefine, IEnumerable<TableColumnDefine> olds, bool syncSource, CancellationToken token = default(CancellationToken))
	{
		List<string> sqls = Migration.RunMigration(destTable, tableDefine, olds, syncSource);
		return Migration.ExecuteNonQueryAsync(sqls, token);
	}

	public Task<int> MigrationAsync(string tableName, IReadOnlyList<TableColumnDefine> news, IEnumerable<TableColumnDefine> olds, CancellationToken token = default(CancellationToken))
	{
		List<string> sqls = Migration.RunMigration(tableName, news, olds);
		return Migration.ExecuteNonQueryAsync(sqls, token);
	}

	public abstract Task<int> CreateTableIfNotExistsAsync(string tableName, CancellationToken token = default(CancellationToken));
}
