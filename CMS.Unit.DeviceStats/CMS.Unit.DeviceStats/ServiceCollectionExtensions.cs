using CMS.Project.Abstractions;
using CMS.Unit.DeviceStats.Abstractions.Services;
using CMS.Unit.DeviceStats.Pipelines;
using CMS.Unit.DeviceStats.Processors;
using CMS.Unit.DeviceStats.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.DeviceStats;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddDeviceStatsServices(this IServiceCollection services)
	{
		services.AddScoped<IDeviceStatsSettingService, DeviceStatsSettingService>();
		services.AddScoped<IDeviceStateService, DeviceStateService>();
		services.AddScoped<IDeviceTypeService, DeviceTypeService>();
		services.AddScoped<IDeviceTypeItemService, DeviceTypeItemService>();
		services.AddScoped<IDeviceStatsInfoService, DeviceStatsInfoService>();
		services.AddScoped<IDataService, DataService>();
		services.AddScoped<IProjectService, DeviceStatsProjectService>();
		services.AddSingleton<IDeviceStatsPipelineService, DeviceStatsPipelineService>();
		services.AddSingleton<IDeviceStatsProcessor, DeviceStatsProcessor>();
		services.AddTransient<DeviceStatsDataPool>();
		services.AddTransient<IProjectRuntimeMigrator, DeviceStatsRuntimeMigrator>();
		services.AddTransient<IStateTypeService, StateTypeService>();
		services.AddTransient<IStateReasonService, StateReasonService>();
		services.AddSingleton<IStateReasonCache, StateReasonCache>();
		services.AddScoped<IDeviceStatsMultipleLanguageService, DeviceStatsMultipleLanguageService>();
		services.AddAutoMapper(typeof(AutoMapperProfile));
		return services;
	}
}
