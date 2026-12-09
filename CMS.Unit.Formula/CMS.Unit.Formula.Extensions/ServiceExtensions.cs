using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.Formula.Abstractions.IServices;
using CMS.Unit.Formula.Managers;
using CMS.Unit.Formula.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.Formula.Extensions;

public static class ServiceExtensions
{
	public static void AddFormulaService(this IServiceCollection services)
	{
		services.AddScoped<IProjectFormulaSetService, ProjectFormulaSetService>();
		services.AddScoped<IRuntimeFormulaService, RuntimeFormulaService>();
		services.AddSingleton<IFormulaManagementService, FormulaManagementService>();
		services.AddTransient<IDataFormulaService, DataFormulaService>();
		services.AddSingleton<FormulaModuleLogManagerService>();
		services.AddScoped<CommonService>();
		services.AddTransient<CurrentFormulaListener>();
		services.AddSingleton<IDataMigrationProvider, IngredientFieldMigrationProvider>();
	}
}
