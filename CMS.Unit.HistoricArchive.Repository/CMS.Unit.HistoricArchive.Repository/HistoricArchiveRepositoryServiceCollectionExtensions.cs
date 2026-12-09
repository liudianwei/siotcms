using CMS.Unit.HistoricArchive.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.HistoricArchive.Repository;

public static class HistoricArchiveRepositoryServiceCollectionExtensions
{
	public static IServiceCollection AddHistoricArchiveRepository<TDbContext>(this IServiceCollection services) where TDbContext : DbContext
	{
		services.AddScoped<IHistoricFolderRepository, HistoricFolderRepository<TDbContext>>();
		services.AddScoped<IHistoricGroupRepository, HistoricGroupRepository<TDbContext>>();
		services.AddScoped<IVarArchiveMappingRepository, VarArchiveMappingRepository<TDbContext>>();
		return services;
	}
}
