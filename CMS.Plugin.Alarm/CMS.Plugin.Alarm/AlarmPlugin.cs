using System;
using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.Project.Abstractions;
using CMS.Unit.Alarm;
using Microsoft.Extensions.DependencyInjection;
using SYC.Plugin;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.Alarm;

[EnableApplicationPart]
public class AlarmPlugin : PluginEntry
{
	public override void Register(IRegisteContext context)
	{
		base.Register(context);
		context.Services.AddAlarmManagerService<ConfigDbContext>();
		context.Services.AddScoped<IProjectRuntimeMigrator, AlarmRuntimeMigrator>();
	}

	public override Task ReadyAsync(IReadyContext context)
	{
		context.Provider.UseAlarmManagerService();
		return base.ReadyAsync(context);
	}

	public override Task StopAsync(IServiceProvider provider)
	{
		return base.StopAsync(provider);
	}
}
