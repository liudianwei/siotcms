using CMS.Project.Abstractions;
using CMS.Unit.DataConfig;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.RuntimeValue.Abstractions;

namespace Microsoft.Extensions.DependencyInjection;

public static class DataConfigServiceCollectionExtensions
{
	public static IServiceCollection AddDataConfigService(this IServiceCollection services)
	{
		services.AddScoped<IDataConfigService, DataConfigService>();
		services.AddScoped<IFolderService, FolderService>();
		services.AddScoped<IFilingTableService, FilingTableService>();
		services.AddScoped<IAggregateTableService, AggregateTableService>();
		services.AddScoped<IDataTableRestorer, DataTableRestorer>();
		services.AddSingleton<IProjectService, DataProjectService>();
		services.AddScoped<IProjectRuntimeMigrator, DataProjectRuntimeMigrator>();
		services.AddSingleton<IFormulaValidator, FormulaValidator>();
		services.AddScoped<IVariableReferenceWorker, FilingTableVariableReferenceWorker>();
		services.AddScoped<IVariableReferenceWorker, AggregateTableVariableReferenceWorker>();
		return services;
	}
}
