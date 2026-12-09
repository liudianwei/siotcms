using CMS.Extensions.Variable;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddVariableExtensions(this IServiceCollection services)
	{
		services.AddScoped<VariableService>();
		return services;
	}
}
