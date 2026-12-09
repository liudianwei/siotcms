using CMS.Unit.Data.Core.DataPoolImpl;
using CMS.Unit.Data.Core.DataProcessingUnitImpl;
using CMS.Unit.Data.Core.DataSourceImpl;
using CMS.Unit.Data.Core.Services;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceExtensions
{
	public static void AddDataManagerService(this IServiceCollection services)
	{
		services.AddSingleton<CacheUnitCacheManager>();
		services.AddTransient<MariaDbPollingDataSource>();
		services.AddTransient<MySQLPollingDataSource>();
		services.AddTransient<OraclePollingDataSource>();
		services.AddTransient<PostgresPollingDataSource>();
		services.AddTransient<SqlitePollingDataSource>();
		services.AddTransient<SqlServerPollingDataSource>();
		services.AddTransient<TableCompleteDataSource>();
		services.AddTransient<VariableAlarmListeningDataSource>();
		services.AddTransient<CacheUnit>();
		services.AddTransient<MultipleDataAggregationUnit>();
		services.AddTransient<SimpleDataAggregationUnit>();
		services.AddTransient<MariaDbDataPool>();
		services.AddTransient<MySQLDataPool>();
		services.AddTransient<PostgresDataPool>();
		services.AddTransient<SqliteDataPool>();
		services.AddTransient<SqlServerDataPool>();
	}
}
