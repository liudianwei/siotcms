using System;
using System.Threading.Tasks;
using CMS.Project;
using CMS.Unit.DeviceStats.Abstractions.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.DeviceStats;

public class DeviceStatsProjectService : AuthProjectService
{
	private readonly ILogger<DeviceStatsProjectService> _logger;

	public override string Key => "Pedestal_DeviceStats";

	public override string Description => "设备运行统计";

	public DeviceStatsProjectService(ILogger<DeviceStatsProjectService> logger)
	{
		_logger = logger;
	}

	public override async Task StartAsync(IServiceProvider serviceProvider)
	{
		try
		{
			await serviceProvider.GetRequiredService<IDeviceStatsProcessor>().InitializeAsync();
			await serviceProvider.GetRequiredService<IDeviceStatsPipelineService>().InitializeAsync();
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "启动设备运行统计服务时发生异常");
		}
		await base.StartAsync(serviceProvider);
	}

	public override async Task StopAsync(IServiceProvider serviceProvider)
	{
		try
		{
			await serviceProvider.GetRequiredService<IDeviceStatsPipelineService>().ClearAsync();
			await serviceProvider.GetRequiredService<IDeviceStatsProcessor>().ProcessByStopAsync();
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "停止设备运行统计服务时发生异常");
		}
		await base.StopAsync(serviceProvider);
	}
}
