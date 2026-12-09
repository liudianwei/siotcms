using CMS.Unit.Scripts;
using CMS.Unit.Scripts.Abstractions;
using CMS.Unit.View;

namespace Microsoft.Extensions.DependencyInjection;

public static class ScriptsServiceCollectionExtensions
{
	public static IServiceCollection AddScriptsService(this IServiceCollection services)
	{
		services.AddScoped<IScriptsInfoService, ScriptsInfoService>();
		services.AddScoped<IScriptsProjectResourceService, ScriptsProjectResourceService>();
		services.AddScoped<IScriptsNodeService, ScriptsNodeService>();
		return services;
	}
}
