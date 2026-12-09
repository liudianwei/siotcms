using CMS.Unit.Debugs.Abstractions.Services;
using CMS.Unit.Debugs.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.Debugs;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddCore(this IServiceCollection services)
	{
		services.AddSingleton<IDataDebugQueueService, DebugQueueService>();
		services.AddTransient<IDataDebugService, DataDebugService>();
		services.AddSingleton<IEventDebugQueueService, EventQueueService>();
		services.AddSingleton<IEventDebugService, EventDebugService>();
		services.AddAutoMapper(typeof(MappingProfile));
		return services;
	}
}
