using System;
using System.Threading.Tasks;
using CMS.Project;
using CMS.Project.Abstractions;
using CMS.Unit.MultipleLanguage.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.MultipleLanguage;

public class MultipleLanguageRuntimeMigrator : IProjectRuntimeMigrator
{
	public async Task UpgradeAsync(CMS.Project.Project project, IServiceProvider serviceProvider)
	{
		await serviceProvider.GetRequiredService<ILanguageListService>().InitializeLanguageListAsync();
	}
}
