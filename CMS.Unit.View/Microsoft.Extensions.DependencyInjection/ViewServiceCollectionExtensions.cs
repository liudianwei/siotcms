using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.View;
using CMS.Unit.View.Abstractions;

namespace Microsoft.Extensions.DependencyInjection;

public static class ViewServiceCollectionExtensions
{
	public static IServiceCollection AddViewService(this IServiceCollection services)
	{
		services.AddScoped<IViewInfoService, ViewInfoService>();
		services.AddScoped<IViewProjectResourceService, ViewProjectResourceService>();
		services.AddScoped<IViewPermissionService, ViewPermissionService>();
		services.AddScoped<IViewNodeService, ViewNodeService>();
		services.AddScoped<IVariableReferenceWorker, ViewVariableReferenceWorker>();
		return services;
	}
}
