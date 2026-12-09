using System;
using System.Threading.Tasks;
using CMS.Project;
using CMS.Project.Abstractions;
using CMS.Unit.HistoricArchive.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.HistoricArchive;

public class HistoricArchiveRuntimeMigrator : IProjectRuntimeMigrator
{
	public async Task UpgradeAsync(CMS.Project.Project project, IServiceProvider serviceProvider)
	{
		await serviceProvider.GetRequiredService<IHistoricArchiveService>().MigrateSortsAsync();
	}
}
