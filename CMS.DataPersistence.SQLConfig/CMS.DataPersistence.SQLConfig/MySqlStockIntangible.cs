using System;
using System.Data.Common;
using Ao.Stock.Mirror;
using Ao.Stock.Querying;
using CMS.DataPersistence.SQLConfig.Models;
using DatabaseSchemaReader.DataSchema;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using SqlKata.Compilers;

namespace CMS.DataPersistence.SQLConfig;

public class MySqlStockIntangible : SQLStockIntangible
{
	public static readonly MySqlStockIntangible Default = new MySqlStockIntangible();

	private static readonly ServerVersion DefaultServerVersion = ServerVersion.Create(new Version(8, 0, 0), ServerType.MySql);

	public override string EngineCode => "mysql";

	protected virtual ServerVersion GetDefaultServerVersion()
	{
		return DefaultServerVersion;
	}

	protected override void ConfigDbOptionBuilder<TContext>(TContext context, DbContextOptionsBuilder builder)
	{
		if (context is MySqlConfigDbContextModel mySqlConfigDbContextModel)
		{
			ServerVersion serverVersion = mySqlConfigDbContextModel.ServerVersion ?? GetDefaultServerVersion();
			builder.UseMySql(mySqlConfigDbContextModel.ConnectionString ?? string.Empty, serverVersion, mySqlConfigDbContextModel.OptionBuilder);
		}
		else if (context is ConfigDbContextModel configDbContextModel)
		{
			builder.UseMySql(configDbContextModel.ConnectionString ?? string.Empty, DefaultServerVersion);
		}
	}

	protected override DbConnection CreateDbConnection(string connectionString)
	{
		return new MySqlConnection(connectionString);
	}

	protected override Compiler CreateCompiler()
	{
		return new MySqlCompiler();
	}

	protected override IMethodWrapper GetMethodWrapper()
	{
		return DefaultMethodWrapper.MySql;
	}

	protected override ISQLDatabaseCreateAdapter GetSQLDatabaseCreateAdapter()
	{
		return SQLDatabaseCreateAdapter.MySql;
	}

	protected override SqlType GetSqlType()
	{
		return SqlType.MySql;
	}

	protected override IMethodTranslator<object> GetMethodTranslator()
	{
		return SqlMethodTranslatorHelpers<object>.Mysql();
	}
}
