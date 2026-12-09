using CMS.Unit.Base.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.Base;

public static class BaseServiceCollectionExtensions
{
	public static IServiceCollection AddBase<TDbContext>(this IServiceCollection services) where TDbContext : DbContext
	{
		services.AddScoped<IShiftRepository, ShiftRepository<TDbContext>>();
		services.AddScoped<IThisShiftResolver, ThisShiftResolver>();
		services.AddScoped<IShiftTemplateRepository, ShiftTemplateRepository<TDbContext>>();
		services.AddScoped<IShiftTemplateItemRepository, ShiftTemplateItemRepository<TDbContext>>();
		services.AddScoped<IShiftService, ShiftService>();
		services.AddScoped<IShiftTemplateService, ShiftTemplateService>();
		services.AddScoped<IShiftMultipleLanguageService, ShiftMultipleLanguageService>();
		return services;
	}
}
