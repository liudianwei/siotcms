using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.Variable;
using CMS.Unit.Variable.Abstractions;

namespace Microsoft.Extensions.DependencyInjection;

public static class VariableServiceCollectionExtensions
{
	public static IServiceCollection AddVariableService(this IServiceCollection services)
	{
		services.AddScoped<IVariableConfigService, VariableConfigService>();
		services.AddScoped<IVariableQueryService, VariableQueryService>();
		services.AddScoped<IVariableReferenceWorker, ConfigVariableReferenceWorker>();
		services.AddSingleton<VariableConfigEvents>();
		return services;
	}
}
