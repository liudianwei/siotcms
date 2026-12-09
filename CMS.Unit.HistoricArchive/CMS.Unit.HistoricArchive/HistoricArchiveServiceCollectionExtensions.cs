using CMS.Project.Abstractions;
using CMS.Unit.HistoricArchive.Abstractions;
using CMS.Unit.HistoricArchive.Services;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.HistoricArchive;

public static class HistoricArchiveServiceCollectionExtensions
{
	public static IServiceCollection AddHistoricArchiveService(this IServiceCollection services)
	{
		services.AddScoped<IHistoricArchiveService, HistoricArchiveService>();
		services.AddScoped<HistoryDataService>();
		services.AddSingleton<HistoricArchiveBackgroundService>();
		services.AddScoped<IVariableReferenceWorker, HistoricArchiveVariableReferenceWorker>();
		services.AddScoped<IProjectRuntimeMigrator, HistoricArchiveRuntimeMigrator>();
		return services;
	}
}
