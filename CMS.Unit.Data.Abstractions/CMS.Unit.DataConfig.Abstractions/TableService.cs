using System.Data;
using System.Threading;
using System.Threading.Tasks;
using DatabaseSchemaReader.DataSchema;
using DatabaseSchemaReader.SqlGen;
using FastBIRe;

namespace CMS.Unit.DataConfig.Abstractions;

internal class TableService : TableServiceBase
{
	public TableService(MigrationService migration)
		: base(migration)
	{
	}

	public override async Task<int> CreateTableIfNotExistsAsync(string tableName, CancellationToken token = default(CancellationToken))
	{
		if (Migration.Reader.TableExists(tableName))
		{
			return 0;
		}
		IMigrationGenerator migrationGenerator = Migration.DdlGeneratorFactory.MigrationGenerator();
		DatabaseTable databaseTable = new DatabaseTable
		{
			Name = tableName
		};
		if (Migration.Reader.SqlType == SqlType.PostgreSql)
		{
			databaseTable.AddColumn("_id", "bigserial", (DatabaseColumn x) =>
			{
				x.AddPrimaryKey("PK_" + tableName + "_id");
			});
		}
		else
		{
			databaseTable.AddColumn("_id", DbType.Int64, (DatabaseColumn x) =>
			{
				x.AddIdentity().AddPrimaryKey("PK_" + tableName + "_id");
			});
		}
		databaseTable.AddColumn("记录时间", DbType.DateTime, (DatabaseColumn x) =>
		{
			x.Nullable = false;
			if (Migration.SqlType != SqlType.SQLite)
			{
				x.AddIndex("IDX_" + tableName + "_记录时间");
			}
		});
		string sql = migrationGenerator.AddTable(databaseTable);
		return await Migration.ExecuteNonQueryAsync(sql, token).ConfigureAwait(continueOnCapturedContext: true);
	}
}
