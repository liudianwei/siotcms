using System;
using System.Threading.Tasks;
using CMS.Project;
using CMS.Unit.HistoricArchive.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.HistoricArchive;

public class HistoricArchiveProjectService : AuthProjectService
{
	public const string HistoricArchiveServiceKey = "historicarchive";

	public override string Key => "historicarchive";

	public override string Description => "历史归档服务";

	public override int Priority => 250;

	public override async Task StartAsync(IServiceProvider serviceProvider)
	{
		await serviceProvider.GetRequiredService<HistoricArchiveBackgroundService>().StartAsync();
		await base.StartAsync(serviceProvider);
	}

	public override async Task StopAsync(IServiceProvider serviceProvider)
	{
		serviceProvider.GetRequiredService<HistoricArchiveBackgroundService>().Stop();
		await base.StopAsync(serviceProvider);
	}
}
