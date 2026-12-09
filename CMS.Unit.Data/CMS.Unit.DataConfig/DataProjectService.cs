using System;
using System.Threading.Tasks;
using CMS.Project;
using CMS.Unit.DataConfig.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.DataConfig;

public class DataProjectService : AuthProjectService
{
	public const string DataServiceKey = "data";

	public override string Key => "data";

	public override string Description => "数据服务";

	public override int Priority => 900;

	public override async Task StartAsync(IServiceProvider serviceProvider)
	{
		IFilingTableService requiredService = serviceProvider.GetRequiredService<IFilingTableService>();
		IAggregateTableService aggregateTableService = serviceProvider.GetRequiredService<IAggregateTableService>();
		await requiredService.InitFilingTableDataPipelines();
		await aggregateTableService.InitAggregateTableDataPipelines();
		await base.StartAsync(serviceProvider);
	}

	public override async Task StopAsync(IServiceProvider serviceProvider)
	{
		IFilingTableService requiredService = serviceProvider.GetRequiredService<IFilingTableService>();
		IAggregateTableService aggregateTableService = serviceProvider.GetRequiredService<IAggregateTableService>();
		await requiredService.ReleaseFilingTableDataPipelines();
		await aggregateTableService.ReleaseAggregateTableDataPipelines();
		await base.StopAsync(serviceProvider);
	}
}
