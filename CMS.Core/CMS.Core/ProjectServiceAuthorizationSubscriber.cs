using System.Collections.Generic;
using System.Linq;
using CMS.Framework.Authorization;
using CMS.Project.Abstractions;
using Microsoft.Extensions.Logging;

namespace CMS.Core;

public class ProjectServiceAuthorizationSubscriber : IAuthorizationSubscriber
{
	private readonly IProjectServiceRunner _projectServiceRunner;

	private readonly IAuthorizationInfoService _authorizationInfoService;

	private readonly ILogger _logger;

	public string SubscriberName => "后台服务";

	public ProjectServiceAuthorizationSubscriber(IProjectServiceRunner projectServiceRunner, ILogger<ProjectServiceAuthorizationSubscriber> logger, IAuthorizationInfoService authorizationInfoService)
	{
		_projectServiceRunner = projectServiceRunner;
		_logger = logger;
		_projectServiceRunner.ServiceStateChanged += OnServiceStateChanged;
		_authorizationInfoService = authorizationInfoService;
	}

	private void OnServiceStateChanged(string arg1, ProjectServiceState arg2)
	{
		if (arg2 == ProjectServiceState.Stopped)
		{
			_authorizationInfoService.RemoveTrialEvent(arg1);
		}
	}

	public void AuthorizeSucceed(IAuthorizationInfoService info)
	{
	}

	public void AuthorizeFailed(IAuthorizationInfoService info)
	{
		foreach (IProjectService item in _projectServiceRunner.Services.OrderBy((IProjectService x) => x.Priority))
		{
			if (item.State != ProjectServiceState.Stopped)
			{
				_projectServiceRunner.ReloadServiceAsync(item.Key).GetAwaiter().GetResult();
			}
		}
	}

	public void TrialExpired(IEnumerable<string> trialNames, IAuthorizationInfoService info)
	{
		IEnumerable<IProjectService> enumerable = _projectServiceRunner.Services.Where((IProjectService o) => trialNames.Contains(o.Key));
		if (!enumerable.Any())
		{
			return;
		}
		foreach (IProjectService item in enumerable)
		{
			_projectServiceRunner.StopServiceAsync(item.Key).GetAwaiter().GetResult();
			_logger.LogInformation("[" + item.Description + "]试用结束");
		}
	}
}
