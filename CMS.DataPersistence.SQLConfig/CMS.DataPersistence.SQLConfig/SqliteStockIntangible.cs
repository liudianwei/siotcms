using System.Data.Common;
using Ao.Stock.Mirror;
using Ao.Stock.Querying;
using CMS.DataPersistence.SQLConfig.Models;
using DatabaseSchemaReader.DataSchema;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SqlKata.Compilers;

namespace CMS.DataPersistence.SQLConfig;

public class SqliteStockIntangible : SQLStockIntangible
{
	public static readonly SqliteStockIntangible Default = new SqliteStockIntangible();

	public override string EngineCode => "sqlite";

	protected override void ConfigDbOptionBuilder<TContext>(TContext context, DbContextOptionsBuilder builder)
	{
		if (context is SqliteConfigDbContextModel sqliteConfigDbContextModel)
		{
			builder.UseSqlite(sqliteConfigDbContextModel.ConnectionString ?? string.Empty, sqliteConfigDbContextModel.OptionBuilder);
		}
		else if (context is ConfigDbContextModel configDbContextModel)
		{
			builder.UseSqlite(configDbContextModel.ConnectionString ?? string.Empty);
		}
	}

	protected override DbConnection CreateDbConnection(string connectionString)
	{
		return new SqliteConnection(connectionString);
	}

	protected override Compiler CreateCompiler()
	{
		return new SqliteCompiler();
	}

	protected override IMethodWrapper GetMethodWrapper()
	{
		return DefaultMethodWrapper.Sqlite;
	}

	protected override ISQLDatabaseCreateAdapter GetSQLDatabaseCreateAdapter()
	{
		return SQLDatabaseCreateAdapter.Sqlite;
	}

	protected override SqlType GetSqlType()
	{
		return SqlType.SQLite;
	}

	protected override IMethodTranslator<object> GetMethodTranslator()
	{
		return SqlMethodTranslatorHelpers<object>.Sqlite();
	}
}
