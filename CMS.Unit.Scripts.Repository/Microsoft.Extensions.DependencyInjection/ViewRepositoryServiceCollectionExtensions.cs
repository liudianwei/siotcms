using CMS.Unit.Scripts.Repository;
using CMS.Unit.Scripts.Repository.Abstractions;
using CMS.Unit.View.Repository;
using Microsoft.EntityFrameworkCore;

namespace Microsoft.Extensions.DependencyInjection;

public static class ViewRepositoryServiceCollectionExtensions
{
	public static IServiceCollection AddScriptsRepository<TDbContext>(this IServiceCollection services) where TDbContext : DbContext
	{
		services.AddScoped<IScriptsInfoRepository, ScriptsInfoRepository<TDbContext>>();
		services.AddScoped<IScriptsNodeRepository, ScriptsNodeRepository<TDbContext>>();
		services.AddScoped<IScriptsSettingsRepository, ScriptsSettingsRepository<TDbContext>>();
		services.AddScoped<IScriptsResourceRepository, ScriptsResourceRepository<TDbContext>>();
		return services;
	}
}
