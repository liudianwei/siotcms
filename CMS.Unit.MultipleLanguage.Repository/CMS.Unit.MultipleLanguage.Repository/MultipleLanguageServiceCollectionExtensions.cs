using CMS.Unit.MultipleLanguage.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.MultipleLanguage.Repository;

public static class MultipleLanguageServiceCollectionExtensions
{
	public static IServiceCollection AddMultipleLanguageRepository<TDbContext>(this IServiceCollection services) where TDbContext : DbContext
	{
		services.AddScoped<ILanguageListRepository, LanguageListRepository<TDbContext>>();
		services.AddScoped<IGroupRepository, GroupRepository<TDbContext>>();
		services.AddScoped<IPageRepository, PageRepository<TDbContext>>();
		services.AddScoped<IOriginalRepository, OriginalRepository<TDbContext>>();
		services.AddScoped<ITranslationRepository, TranslationRepository<TDbContext>>();
		services.AddScoped<IMappingRepository, MappingRepository<TDbContext>>();
		services.AddScoped<ITranslationEngineRepository, TranslationEngineRepository<TDbContext>>();
		return services;
	}
}
