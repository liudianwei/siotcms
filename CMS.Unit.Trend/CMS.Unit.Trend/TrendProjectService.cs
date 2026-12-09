using System;
using System.Threading.Tasks;
using CMS.Project;
using CMS.Unit.Trend.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.Trend;

public class TrendProjectService : AuthProjectService
{
	public const string DataServiceKey = "trend";

	public override string Key => "trend";

	public override int Priority => 300;

	public override string Description => "趋势曲线服务";

	public override async Task StartAsync(IServiceProvider serviceProvider)
	{
		await serviceProvider.GetRequiredService<ICurveBusinessLabelTableService>().StartDataPipelinesAsync();
		await base.StartAsync(serviceProvider);
	}

	public override async Task StopAsync(IServiceProvider serviceProvider)
	{
		await serviceProvider.GetRequiredService<ICurveBusinessLabelTableService>().StopDataPipelinesAsync();
		await base.StopAsync(serviceProvider);
	}
}
