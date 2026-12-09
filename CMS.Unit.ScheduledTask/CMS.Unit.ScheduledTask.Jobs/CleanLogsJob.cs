using System;
using System.Linq;
using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.View.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;

namespace CMS.Unit.ScheduledTask.Jobs;

public class CleanLogsJob : IJob
{
	private const string LogRemainDays = "logRemainDays";

	private const int DefaultRemainDays = 7;

	private readonly IServiceScopeFactory _serviceScopeFactory;

	private readonly ILogger<CleanLogsJob> _logger;

	public CleanLogsJob(IServiceScopeFactory serviceScopeFactory, ILogger<CleanLogsJob> logger)
	{
		_serviceScopeFactory = serviceScopeFactory;
		_logger = logger;
	}

	public async Task Execute(IJobExecutionContext context)
	{
		using IServiceScope scope = _serviceScopeFactory.CreateScope();
		try
		{
			await ExecuteInner(scope);
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "执行清理计划任务日志的任务出现异常");
		}
	}

	private async Task ExecuteInner(IServiceScope scope)
	{
		int num = await GetRemainDays(scope);
		DateTime time = DateTime.Now.AddDays(-num);
		int num2 = await scope.ServiceProvider.GetRequiredService<IScheduledLogService>().DeleteBeforeTimeAsync(time);
		_logger.LogInformation("清理计划任务日志，删除了 {Count} 条记录", num2);
	}

	private async Task<int> GetRemainDays(IServiceScope scope)
	{
		ViewSettings viewSettings = await (from x in scope.ServiceProvider.GetRequiredService<ConfigDbContext>().Set<ViewSettings>()
			where x.Key == "logRemainDays"
			select x).FirstOrDefaultAsync();
		if (viewSettings != null && int.TryParse(viewSettings.Value, out var result))
		{
			return result;
		}
		return 7;
	}
}
