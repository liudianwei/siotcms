using CMS.Unit.View.Repository;
using CMS.Unit.View.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Microsoft.Extensions.DependencyInjection;

public static class ViewRepositoryServiceCollectionExtensions
{
	public static IServiceCollection AddViewRepository<TDbContext>(this IServiceCollection services) where TDbContext : DbContext
	{
		services.AddScoped<IViewInfoRepository, ViewInfoRepository<TDbContext>>();
		services.AddScoped<IViewNodeRepository, ViewNodeRepository<TDbContext>>();
		services.AddScoped<IViewSettingsRepository, ViewSettingsRepository<TDbContext>>();
		services.AddScoped<IViewResourceRepository, ViewResourceRepository<TDbContext>>();
		return services;
	}
}
