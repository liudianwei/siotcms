using System.Data.Common;
using Ao.Stock.Mirror;
using Ao.Stock.Querying;
using CMS.DataPersistence.SQLConfig.Models;
using DatabaseSchemaReader.DataSchema;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SqlKata.Compilers;

namespace CMS.DataPersistence.SQLConfig;

public class NpgSqlStockIntangible : SQLStockIntangible
{
	public static readonly NpgSqlStockIntangible Default = new NpgSqlStockIntangible();

	public override string EngineCode => "postgresql";

	protected override void ConfigDbOptionBuilder<TContext>(TContext context, DbContextOptionsBuilder builder)
	{
		if (context is NpgsqlConfigDbContextModel npgsqlConfigDbContextModel)
		{
			builder.UseNpgsql(npgsqlConfigDbContextModel.ConnectionString ?? string.Empty, npgsqlConfigDbContextModel.OptionBuilder);
		}
		else if (context is ConfigDbContextModel configDbContextModel)
		{
			builder.UseNpgsql(configDbContextModel.ConnectionString ?? string.Empty);
		}
	}

	protected override DbConnection CreateDbConnection(string connectionString)
	{
		return new NpgsqlConnection(connectionString);
	}

	protected override Compiler CreateCompiler()
	{
		return new PostgresCompiler();
	}

	protected override IMethodWrapper GetMethodWrapper()
	{
		return DefaultMethodWrapper.PostgreSql;
	}

	protected override ISQLDatabaseCreateAdapter GetSQLDatabaseCreateAdapter()
	{
		return SQLDatabaseCreateAdapter.PostgreSql;
	}

	protected override SqlType GetSqlType()
	{
		return SqlType.PostgreSql;
	}

	protected override IMethodTranslator<object> GetMethodTranslator()
	{
		return SqlMethodTranslatorHelpers<object>.PostgrSql();
	}
}
