using CMS.Project.Abstractions;
using CMS.Unit.MultipleLanguage.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.MultipleLanguage;

public static class MultipleLanguageServiceCollectionExtensions
{
	public static IServiceCollection AddMultipleLanguageService(this IServiceCollection services)
	{
		services.AddScoped<ILanguageListService, LanguageListService>();
		services.AddScoped<IGroupService, GroupService>();
		services.AddScoped<IPageService, PageService>();
		services.AddScoped<IMultipleLanguageService, MultipleLanguageService>();
		services.AddScoped<ITranslationEngineService, TranslationEngineService>();
		services.AddScoped<IProjectRuntimeMigrator, MultipleLanguageRuntimeMigrator>();
		return services;
	}
}
