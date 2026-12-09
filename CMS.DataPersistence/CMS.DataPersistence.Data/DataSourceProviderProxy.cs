using System.IO;
using Ao.Stock;

namespace CMS.DataPersistence.Data;

public class DataSourceProviderProxy : IDataSourceProvider, IStockIntangible
{
	public IStockIntangible StockIntangible { get; }

	public IDataRuntimeConfig Cfg { get; }

	public string Name => (StockIntangible as IEngineCodeProvider)?.EngineCode ?? string.Empty;

	public DataSourceProviderProxy(IStockIntangible stockIntangible, IDataRuntimeConfig cfg)
	{
		StockIntangible = stockIntangible;
		Cfg = cfg;
	}

	public string? GetFilePath(string db)
	{
		if (KnowsDbCode.IsSqlite(Name))
		{
			return Path.Combine(Cfg.SqliteFullPath, db);
		}
		return null;
	}

	public string CreateConnectionString(string database)
	{
		return Cfg.CreateConnectionString(database) ?? string.Empty;
	}

	public TReturn Get<TReturn, TContext>(TContext input)
	{
		return StockIntangible.Get<TReturn, TContext>(input);
	}

	public void Config<TInput, TContext>(ref TInput input, TContext context)
	{
		StockIntangible.Config(ref input, context);
	}
}
