using System.Data;
using System.Data.Common;
using System.Runtime.CompilerServices;
using Ao.Stock;
using Ao.Stock.Mirror;
using Ao.Stock.Querying;
using DatabaseSchemaReader.DataSchema;
using Microsoft.EntityFrameworkCore;
using SqlKata.Compilers;

namespace CMS.DataPersistence.SQLConfig;

public abstract class SQLStockIntangible : IStockIntangible, IEngineCodeProvider
{
	public abstract string EngineCode { get; }

	public virtual void Config<TInput, TContext>(ref TInput input, TContext context)
	{
		if (typeof(DbContextOptionsBuilder).IsAssignableFrom(typeof(TInput)))
		{
			DbContextOptionsBuilder builder = (DbContextOptionsBuilder)(object)input;
			ConfigDbOptionBuilder(context, builder);
		}
	}

	protected abstract void ConfigDbOptionBuilder<TContext>(TContext context, DbContextOptionsBuilder builder);

	protected abstract DbConnection CreateDbConnection(string connStr);

	protected abstract Compiler CreateCompiler();

	protected abstract IMethodWrapper GetMethodWrapper();

	protected abstract ISQLDatabaseCreateAdapter GetSQLDatabaseCreateAdapter();

	protected abstract IMethodTranslator<object> GetMethodTranslator();

	protected abstract SqlType GetSqlType();

	public virtual TReturn Get<TReturn, TContext>(TContext context)
	{
		if ((typeof(TReturn) == typeof(IDbConnection) || typeof(TReturn) == typeof(DbConnection)) && typeof(TContext) == typeof(string))
		{
			string connStr = Unsafe.As<TContext, string>(ref context);
			return (TReturn)(object)CreateDbConnection(connStr);
		}
		if (typeof(TReturn) == typeof(Compiler))
		{
			return (TReturn)(object)CreateCompiler();
		}
		if (typeof(TReturn) == typeof(IMethodWrapper))
		{
			return (TReturn)GetMethodWrapper();
		}
		if (typeof(TReturn) == typeof(ISQLDatabaseCreateAdapter))
		{
			return (TReturn)GetSQLDatabaseCreateAdapter();
		}
		if (typeof(TReturn) == typeof(IMethodTranslator<object>))
		{
			return (TReturn)GetMethodTranslator();
		}
		if (typeof(TReturn) == typeof(SqlType))
		{
			SqlType source = GetSqlType();
			return Unsafe.As<SqlType, TReturn>(ref source);
		}
		return default;
	}
}
