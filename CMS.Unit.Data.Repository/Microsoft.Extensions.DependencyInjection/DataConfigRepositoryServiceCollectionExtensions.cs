using CMS.Framework.DataPipline;
using CMS.Unit.DataConfig.Repository;
using CMS.Unit.DataConfig.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Microsoft.Extensions.DependencyInjection;

public static class DataConfigRepositoryServiceCollectionExtensions
{
	public static IServiceCollection AddDataConfigRepository<TDbContext>(this IServiceCollection services) where TDbContext : DbContext
	{
		services.AddScoped<IFolderRepository, FolderRepository<TDbContext>>();
		services.AddScoped<IFilingTableRepository, FilingTableRepository<TDbContext>>();
		services.AddScoped<IAggregateTableRepository, AggregateTableRepository<TDbContext>>();
		services.AddSingleton<ProcessingMethodDescriptionService>();
		return services;
	}
}
