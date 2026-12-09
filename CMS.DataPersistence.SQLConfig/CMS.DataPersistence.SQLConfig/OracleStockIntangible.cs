using System.Data.Common;
using Ao.Stock.Mirror;
using Ao.Stock.Querying;
using CMS.DataPersistence.SQLConfig.Models;
using DatabaseSchemaReader.DataSchema;
using Microsoft.EntityFrameworkCore;
using Oracle.ManagedDataAccess.Client;
using SqlKata.Compilers;

namespace CMS.DataPersistence.SQLConfig;

public class OracleStockIntangible : SQLStockIntangible
{
	public static readonly OracleStockIntangible Default = new OracleStockIntangible();

	public override string EngineCode => "oracle";

	protected override void ConfigDbOptionBuilder<TContext>(TContext context, DbContextOptionsBuilder builder)
	{
		if (context is OracleConfigDbContextModel oracleConfigDbContextModel)
		{
			builder.UseOracle(oracleConfigDbContextModel.ConnectionString ?? string.Empty, oracleConfigDbContextModel.OptionBuilder);
		}
		else if (context is ConfigDbContextModel configDbContextModel)
		{
			builder.UseOracle(configDbContextModel.ConnectionString ?? string.Empty);
		}
	}

	protected override DbConnection CreateDbConnection(string connectionString)
	{
		return new OracleConnection(connectionString);
	}

	protected override Compiler CreateCompiler()
	{
		return new OracleCompiler();
	}

	protected override IMethodWrapper GetMethodWrapper()
	{
		return DefaultMethodWrapper.Oracle;
	}

	protected override ISQLDatabaseCreateAdapter GetSQLDatabaseCreateAdapter()
	{
		return SQLDatabaseCreateAdapter.Oracle;
	}

	protected override SqlType GetSqlType()
	{
		return SqlType.Oracle;
	}

	protected override IMethodTranslator<object> GetMethodTranslator()
	{
		return SqlMethodTranslatorHelpers<object>.PostgrSql();
	}
}
