using System;
using System.Threading.Tasks;
using CMS.Unit.Authority.Services.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;

namespace CMS.Unit.Authority.Jobs;

public class ClearLoginFailJob : IJob
{
	private readonly IServiceScopeFactory _serviceScopeFactory;

	private readonly ILogger<ClearLoginFailJob> _logger;

	public ClearLoginFailJob(IServiceScopeFactory serviceScopeFactory, ILogger<ClearLoginFailJob> logger)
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
			_logger.LogError(exception, "执行重置用户锁定状态的任务出现异常");
		}
	}

	private async Task ExecuteInner(IServiceScope scope)
	{
		int num = scope.ServiceProvider.GetRequiredService<ILoginFailCache>().ClearTimeout();
		if (num > 0)
		{
			_logger.LogInformation("清除了{0}个已超时的登录失败信息", num);
		}
	}
}
