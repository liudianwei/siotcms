using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Project.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SYC.Threading;

namespace CMS.Units.UserBehaviorAnalysis;

public class UserBehaviorAnalysisService
{
	private readonly ILogger<UserBehaviorAnalysisService> _logger;

	private readonly BackgroundThreadHelper _statisticThread;

	private readonly IProjectRunner _projectRunner;

	private readonly IServiceScopeFactory _serviceScopeFactory;

	public UserBehaviorAnalysisService(ILogger<UserBehaviorAnalysisService> logger, IProjectRunner projectRunner, IServiceScopeFactory serviceScopeFactory)
	{
		_logger = logger ?? throw new ArgumentNullException("logger");
		_projectRunner = projectRunner ?? throw new ArgumentNullException("projectRunner");
		_serviceScopeFactory = serviceScopeFactory ?? throw new ArgumentNullException("serviceScopeFactory");
		_statisticThread = new BackgroundThreadHelper(TimeSpan.FromMinutes(10.0), StatisticThreadFunc);
		_statisticThread.Start();
		_projectRunner.CurrentStateChanged += OnProjectChanged;
	}

	private void OnProjectChanged(ProjectState state)
	{
		_statisticThread.SetSleepEvent();
	}

	private void StatisticThreadFunc()
	{
		using IServiceScope serviceScope = _serviceScopeFactory.CreateScope();
		serviceScope.ServiceProvider.GetRequiredService<IEnumerable<IUserBehaviorAnalysisStatisticWork>>().ToList().ForEach((IUserBehaviorAnalysisStatisticWork worker) =>
		{
			try
			{
				worker.Run();
			}
			catch (Exception ex)
			{
				_logger.LogError("用户行为统计分析" + worker.GetType().Name + "执行发生异常", ex);
			}
		});
	}
}
