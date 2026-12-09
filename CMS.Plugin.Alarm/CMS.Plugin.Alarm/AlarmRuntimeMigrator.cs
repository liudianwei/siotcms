using System;
using System.Threading.Tasks;
using CMS.Project;
using CMS.Project.Abstractions;
using CMS.Unit.Alarm.Abstractions.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Plugin.Alarm;

public class AlarmRuntimeMigrator : IProjectRuntimeMigrator
{
	public async Task UpgradeAsync(CMS.Project.Project project, IServiceProvider serviceProvider)
	{
		await serviceProvider.GetRequiredService<IAlarmMultipleLanguageService>().InitializeAsync();
	}
}
