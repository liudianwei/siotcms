using System.Collections.Generic;

namespace CMS.Framework.DataPipline.DataSourceImpl;

public class CronJobDataSourceFactory
{
	private readonly IDictionary<string, CronJobDataSource> _cache = new Dictionary<string, CronJobDataSource>();

	public void Add(CronJobDataSource dataSource)
	{
		_cache[dataSource.ID] = dataSource;
	}

	public CronJobDataSource Get(string id)
	{
		if (_cache.TryGetValue(id, out CronJobDataSource value))
		{
			return value;
		}
		throw new KeyNotFoundException("Cron job data source with ID " + id + " not found.");
	}

	public void Remove(string id)
	{
		_cache.Remove(id);
	}
}
