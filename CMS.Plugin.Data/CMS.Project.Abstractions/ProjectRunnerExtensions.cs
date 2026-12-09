using System;
using System.Threading.Tasks;
using CMS.Unit.DataConfig.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Project.Abstractions;

internal static class ProjectRunnerExtensions
{
	public static async Task ReloadDataPipelineServiceAsync(this IProjectServiceRunner runner, IServiceProvider serviceProvider)
	{
		IFilingTableService requiredService = serviceProvider.GetRequiredService<IFilingTableService>();
		IAggregateTableService requiredService2 = serviceProvider.GetRequiredService<IAggregateTableService>();
		requiredService.ClearFilingTableFieldsCache();
		requiredService2.ClearAggregateTableFieldsCache();
		await runner.ReloadServiceAsync("data");
	}
}
