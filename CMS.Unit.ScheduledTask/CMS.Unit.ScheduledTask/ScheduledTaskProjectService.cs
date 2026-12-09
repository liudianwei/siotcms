using System;
using System.Threading.Tasks;
using CMS.Project;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Jobs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.ScheduledTask;

public class ScheduledTaskProjectService : AuthProjectService
{
	private readonly ILogger<ScheduledTaskProjectService> _logger;

	public override string Key => "Pedestal_ScheduledTask";

	public override string Description => "计划任务";

	public ScheduledTaskProjectService(ILogger<ScheduledTaskProjectService> logger)
	{
		_logger = logger;
	}

	public override async Task StartAsync(IServiceProvider serviceProvider)
	{
		try
		{
			await serviceProvider.GetRequiredService<IScheduledTaskPipelineService>().InitializeAsync();
			await serviceProvider.GetRequiredService<ScheduledJobService>().StartAsync();
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "启动计划任务服务时发生异常");
		}
		await base.StartAsync(serviceProvider);
	}

	public override async Task StopAsync(IServiceProvider serviceProvider)
	{
		try
		{
			await serviceProvider.GetRequiredService<IScheduledTaskPipelineService>().ClearAsync();
			await serviceProvider.GetRequiredService<ScheduledJobService>().StopAsync();
			await serviceProvider.GetRequiredService<IScheduledTaskService>().ExecuteQuitingTasksAsync();
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "停止计划任务服务时发生异常");
		}
		await base.StopAsync(serviceProvider);
	}
}
