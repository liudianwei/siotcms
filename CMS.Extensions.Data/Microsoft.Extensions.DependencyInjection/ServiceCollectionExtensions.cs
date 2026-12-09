using CMS.Extensions.Data;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddDataExtensions(this IServiceCollection services)
	{
		services.AddScoped<RuntimeDataSource>();
		return services;
	}
}
