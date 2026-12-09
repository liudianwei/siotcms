using CMS.Framework.DataPipline.Builder;
using CMS.Framework.DataPipline.DataPoolImpl;
using CMS.Framework.DataPipline.DataProcessingUnitImpl;
using CMS.Framework.DataPipline.DataSourceImpl;
using CMS.Framework.DataPipline.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Framework.DataPipline.Extensions;

public static class ServiceExtensions
{
	public static IServiceCollection AddDataPipline(this IServiceCollection services)
	{
		services.AddSingleton<DataPipelineBuilder>();
		services.AddSingleton<DataPipelineFactory>();
		services.AddSingleton<DataPipelineService>();
		services.AddSingleton<DataPipelineTopicService>();
		services.AddSingleton<DataPipelineEventHandler>();
		services.AddTransient<PubSubClient>();
		services.AddTransient<DemoDataSource>();
		services.AddTransient<SIOTListeningDataSource>();
		services.AddTransient<SIOTListeningLiteDataSource>();
		services.AddTransient<SIOTPollingDataSource>();
		services.AddTransient<CronJobDataSource>();
		services.AddTransient<OnceDataSource>();
		services.AddTransient<DemoUnit>();
		services.AddTransient<ChangeEdgeJudgmentUnit>();
		services.AddTransient<EnvironmentUnit>();
		services.AddTransient<FormulaCalculationUnit>();
		services.AddTransient<LogicalJudgmentUnit>();
		services.AddTransient<DemoDataPool>();
		services.AddTransient<EmptyDemoDataPool>();
		services.AddTransient<SIOTExtractionDataProcessingUnit>();
		services.AddTransient<SIOTWriteDataProcessingUnit>();
		services.AddTransient<JsonParseProcessingUnit>();
		services.AddTransient<XMLParseProcessingUnit>();
		services.AddTransient<RepeatedTaskProcessingUnit>();
		services.AddSingleton<CronJobDataSourceFactory>();
		services.AddSingleton<DynamicExpressResultLastValueShareCache>();
		return services;
	}

	public static IApplicationBuilder UseDataPipline(this IApplicationBuilder builder)
	{
		builder.ApplicationServices.GetRequiredService<DataPipelineService>();
		return builder;
	}
}
