using System.Data.Common;
using Ao.Stock.Mirror;
using Ao.Stock.Querying;

namespace CMS.DataPersistence.Data;

public static class DataRuntimeConfigGetExtensions
{
	public static DbConnection GetDbConnection(this IDataRuntimeConfig config, string dbName)
	{
		string text = config.CreateConnectionString(dbName);
		return config.CurrentIntangible.Get<DbConnection, string>(text ?? string.Empty);
	}

	public static T Get<T>(this IDataRuntimeConfig config)
	{
		return config.CurrentIntangible.Get<T, int>(0);
	}

	public static IMethodWrapper GetMethodWrapper(this IDataRuntimeConfig config)
	{
		return config.CurrentIntangible.Get<IMethodWrapper, int>(0);
	}

	public static IMethodTranslator<object> GetMethodTranslator(this IDataRuntimeConfig config)
	{
		return config.CurrentIntangible.Get<IMethodTranslator<object>, int>(0);
	}

	public static DbConnection GetDbConnection(this IDataSourceProvider provider, string dbName)
	{
		string input = provider.CreateConnectionString(dbName);
		return provider.Get<DbConnection, string>(input);
	}

	public static IMethodWrapper GetMethodWrapper(this IDataSourceProvider provider)
	{
		return provider.Get<IMethodWrapper, int>(0);
	}

	public static ISQLDatabaseCreateAdapter GetDatabaseCreateAdapter(this IDataSourceProvider provider)
	{
		return provider.Get<ISQLDatabaseCreateAdapter, int>(0);
	}
}
