using System.Data.Common;
using Ao.Stock.Mirror;
using Ao.Stock.Querying;
using CMS.DataPersistence.SQLConfig.Models;
using DatabaseSchemaReader.DataSchema;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SqlKata.Compilers;

namespace CMS.DataPersistence.SQLConfig;

public class SqlServerStockIntangible : SQLStockIntangible
{
	public static readonly SqlServerStockIntangible Default = new SqlServerStockIntangible();

	public override string EngineCode => "sqlserver";

	protected override void ConfigDbOptionBuilder<TContext>(TContext context, DbContextOptionsBuilder builder)
	{
		if (context is SqlServerConfigDbContextModel sqlServerConfigDbContextModel)
		{
			builder.UseSqlServer(sqlServerConfigDbContextModel.ConnectionString ?? string.Empty, sqlServerConfigDbContextModel.OptionBuilder);
		}
		else if (context is ConfigDbContextModel configDbContextModel)
		{
			builder.UseSqlServer(configDbContextModel.ConnectionString ?? string.Empty);
		}
	}

	protected override DbConnection CreateDbConnection(string connectionString)
	{
		return new SqlConnection(connectionString);
	}

	protected override Compiler CreateCompiler()
	{
		return new SqlServerCompiler();
	}

	protected override IMethodWrapper GetMethodWrapper()
	{
		return DefaultMethodWrapper.SqlServer;
	}

	protected override ISQLDatabaseCreateAdapter GetSQLDatabaseCreateAdapter()
	{
		return SQLDatabaseCreateAdapter.SqlServer;
	}

	protected override SqlType GetSqlType()
	{
		return SqlType.SqlServer;
	}

	protected override IMethodTranslator<object> GetMethodTranslator()
	{
		DefaultMethodTranslator<object> defaultMethodTranslator = SqlMethodTranslatorHelpers<object>.SqlServer();
		defaultMethodTranslator["now"] = "GETDATE( )";
		return defaultMethodTranslator;
	}
}
