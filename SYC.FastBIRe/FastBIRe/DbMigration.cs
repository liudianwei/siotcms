using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using DatabaseSchemaReader;
using DatabaseSchemaReader.Compare;
using DatabaseSchemaReader.DataSchema;
using DatabaseSchemaReader.SqlGen;

namespace FastBIRe;

public class DbMigration : IDisposable
{
	private DatabaseReader? reader;

	private TableHelper? tableHelper;

	private DdlGeneratorFactory? ddlGeneratorFactory;

	private IMigrationGenerator? migrationGenerator;

	private MergeHelper? helper;

	public Action<string>? Logger { get; set; }

	public string Database { get; }

	public DatabaseReader Reader
	{
		get
		{
			DatabaseReader databaseReader = reader;
			if (databaseReader == null)
			{
				DatabaseReader databaseReader2 = new DatabaseReader(Connection)
				{
					Owner = Database
				};
				DatabaseReader databaseReader3 = databaseReader2;
				reader = databaseReader2;
				databaseReader = databaseReader3;
			}
			return databaseReader;
		}
	}

	public DbConnection Connection { get; }

	public TableHelper TableHelper => tableHelper ?? (tableHelper = new TableHelper(SqlType));

	public DdlGeneratorFactory DdlGeneratorFactory => ddlGeneratorFactory ?? (ddlGeneratorFactory = new DdlGeneratorFactory(SqlType));

	public IMigrationGenerator MigrationGenerator => migrationGenerator ?? (migrationGenerator = DdlGeneratorFactory.MigrationGenerator());

	public SqlType SqlType => Reader.SqlType.Value;

	public bool EnableDefaultCompare { get; set; }

	public int CommandTimeout { get; set; } = 600;

	public DbMigration(DbConnection connection)
		: this(connection, connection.Database)
	{
	}

	public DbMigration(DbConnection connection, string database)
	{
		Connection = connection;
		Database = database ?? throw new ArgumentNullException("database");
	}

	public async Task<int> ExecuteNonQueryAsync(IEnumerable<string> sqls, CancellationToken token = default(CancellationToken))
	{
		int num = 0;
		foreach (string sql in sqls)
		{
			token.ThrowIfCancellationRequested();
			int num2 = num;
			num = num2 + await ExecuteNonQueryAsync(sql, token);
		}
		return num;
	}

	public async Task<int> ExecuteNonQueryAsync(string sql, CancellationToken token = default(CancellationToken))
	{
		if (string.IsNullOrWhiteSpace(sql))
		{
			return 0;
		}
		Log("Executing sql \n{0}", sql);
		using DbCommand command = Connection.CreateCommand();
		command.CommandText = sql;
		command.CommandTimeout = CommandTimeout;
		return await command.ExecuteNonQueryAsync(token).ConfigureAwait(continueOnCapturedContext: false);
	}

	public void Dispose()
	{
		Reader.Dispose();
		Connection.Dispose();
		GC.SuppressFinalize(this);
	}

	protected void Log(string message, params object?[] args)
	{
		if (args == null)
		{
			Logger?.Invoke(message);
		}
		else
		{
			Logger?.Invoke(string.Format(message, args));
		}
	}

	public MergeHelper GetMergeHelper()
	{
		return helper ?? (helper = new MergeHelper(SqlType));
	}

	public SourceTableColumnBuilder GetColumnBuilder(string? sourceAlias = "a", string? destAlias = "b")
	{
		return new SourceTableColumnBuilder(GetMergeHelper(), sourceAlias, destAlias);
	}

	public ISQLDatabaseCreateAdapter? GetSQLDatabaseCreateAdapter()
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return SQLDatabaseCreateAdapter.SqlServer;
		case SqlType.Oracle:
			return SQLDatabaseCreateAdapter.Oracle;
		case SqlType.MySql:
			return SQLDatabaseCreateAdapter.MySql;
		case SqlType.SQLite:
			return SQLDatabaseCreateAdapter.Sqlite;
		case SqlType.PostgreSql:
			return SQLDatabaseCreateAdapter.PostgreSql;
		default:
			return null;
		}
	}

	public virtual void CleanIdentityType(IEnumerable<DatabaseColumn> columns)
	{
		foreach (DatabaseColumn column in columns)
		{
			column.Precision = null;
			column.Scale = null;
		}
	}

	public virtual void PrepareTable(DatabaseTable table)
	{
	}

	public CompareWithModifyResult CompareWithModify(string tableId, Action<DatabaseTable> modify)
	{
		DatabaseTable databaseTable = Reader.Table(tableId);
		if (tableId == null)
		{
			return new CompareWithModifyResult
			{
				Type = CompareWithModifyResultTypes.NoSuchTable
			};
		}
		DatabaseTable databaseTable2 = Reader.Table(tableId);
		PrepareTable(databaseTable2);
		PrepareTable(databaseTable);
		CleanIdentityType(databaseTable.Columns);
		CleanIdentityType(databaseTable2.Columns);
		modify(databaseTable2);
		DatabaseSchema databaseSchema = CloneSchema();
		databaseSchema.AddTable(databaseTable);
		DatabaseSchema databaseSchema2 = CloneSchema();
		databaseSchema2.AddTable(databaseTable2);
		return new CompareWithModifyResult
		{
			Type = CompareWithModifyResultTypes.Succeed,
			Schemas = new CompareSchemas(databaseSchema, databaseSchema2)
			{
				EnableDefaultCompare = EnableDefaultCompare
			}
		};
	}

	public DatabaseSchema CloneSchema()
	{
		return new DatabaseSchema(Reader.DatabaseSchema.ConnectionString, SqlType);
	}

	public async Task<int> SyncIndexSingleAsync(SyncIndexOptions options, List<string>? outIndexNames = null, CancellationToken token = default(CancellationToken))
	{
		DatabaseTable databaseTable = Reader.Table(options.Table);
		if (databaseTable == null)
		{
			return 0;
		}
		if (options.Columns == null)
		{
			throw new ArgumentException("Column must not null");
		}
		List<string> list = new List<string>();
		List<DatabaseIndex> indexes = databaseTable.Indexes;
		Func<string, string> func = options.IndexNameCreator ?? ((Func<string, string>)((string s) => "IDX_" + options.Table + "_" + s));
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (string column in options.Columns)
		{
			string name = func(column);
			DatabaseIndex databaseIndex = indexes.FirstOrDefault((DatabaseIndex x) => x.Name == name);
			if (databaseIndex != null)
			{
				if (databaseIndex.Columns.Count == 1 && !(databaseIndex.Columns[0].Name != column))
				{
					outIndexNames?.Add(name);
					continue;
				}
				if (hashSet2.Add(name))
				{
					list.Add(TableHelper.DropIndex(name, options.Table));
				}
			}
			outIndexNames?.Add(name);
			list.Add(TableHelper.CreateIndex(name, options.Table, new string[1] { column }));
			hashSet.Add(name);
		}
		if (options.RemoveNotRef && hashSet.Count != 0)
		{
			databaseTable = Reader.Table(options.Table);
			foreach (string item in hashSet)
			{
				if ((options.RemoveFilter == null || options.RemoveFilter(item)) && hashSet2.Add(item) && !databaseTable.Indexes.Any((DatabaseIndex x) => x.Name == item))
				{
					list.Add(TableHelper.DropIndex(item, options.Table));
				}
			}
		}
		return await ExecuteNonQueryAsync(list, token);
	}

	public async Task<int> SyncIndexAsync(SyncIndexOptions options, CancellationToken token = default(CancellationToken))
	{
		DatabaseTable databaseTable = Reader.Table(options.Table);
		if (databaseTable == null)
		{
			return 0;
		}
		DatabaseIndex databaseIndex = databaseTable.Indexes.FirstOrDefault((DatabaseIndex x) => x.Name == options.IndexName);
		if (databaseIndex != null && !options.DuplicationNameReplace && options.Columns.Count() == databaseIndex.Columns.Count && options.Columns.SequenceEqual(databaseIndex.Columns.Select((DatabaseColumn x) => x.Name)) && options.IgnoreOnSequenceEqualName)
		{
			return 0;
		}
		if (databaseIndex != null)
		{
			string text = TableHelper.DropIndex(databaseIndex.Name, databaseIndex.TableName);
			Log("Run drop index {0} sql\n{1}", databaseIndex.Name, text);
			int num = await Connection.ExecuteNonQueryAsync(text, null, CommandTimeout, token);
			Log("Drop index result {0}", num);
		}
		string text2 = TableHelper.CreateIndex(options.IndexName, options.Table, options.Columns.Distinct().ToArray());
		Log("Run create index {0} sql\n{1}", options.IndexName, text2);
		int num2 = await Connection.ExecuteNonQueryAsync(text2, null, CommandTimeout, token);
		Log("Create index {0} result {1}", options.IndexName, num2);
		return num2;
	}

	public async Task EnsureDatabaseCreatedAsync(string database, CancellationToken token = default(CancellationToken))
	{
		ISQLDatabaseCreateAdapter adapter = GetSQLDatabaseCreateAdapter();
		if (adapter == null)
		{
			throw new NotSupportedException($"Not support {SqlType} to EnsureDatabaseCreatedAsync");
		}
		if (SqlType == SqlType.PostgreSql)
		{
			string text = "SELECT 1 FROM pg_database WHERE datname = '" + database + "'";
			Log("Check db sql \n{0}", text);
			bool flag = false;
			using (DbCommand command = Connection.CreateCommand(text))
			{
				command.CommandTimeout = CommandTimeout;
				using DbDataReader dbDataReader = await command.ExecuteReaderAsync(token);
				flag = dbDataReader.Read();
			}
			if (!flag)
			{
				string text2 = adapter.GenericCreateDatabaseSql(database);
				Log("Create db sql \n{0}", text2);
				int num = await Connection.ExecuteNonQueryAsync(text2, null, CommandTimeout, token);
				Log("Sync database result {0}", num);
			}
		}
		else
		{
			string text3 = adapter.GenericCreateDatabaseIfNotExistsSql(database);
			Log("Create if not exists with sql \n{0}", text3);
			int num2 = await Connection.ExecuteNonQueryAsync(text3, null, CommandTimeout, token);
			Log("Sync database result {0}", num2);
		}
	}
}
