using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Environment;
using CMS.Framework.Authorization;
using CMS.Framework.Authorization.Enums;
using CMS.Project.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Core;

public class ProjectServiceAuthorizationValidator : IProjectServiceValidator
{
	private readonly AppEnvironment _appEnvironment;

	private readonly IAuthorizationInfoService _authorizationInfoService;

	private readonly ILogger _logger;

	public ProjectServiceAuthorizationValidator(AppEnvironment appEnvironment, IAuthorizationInfoService authorizationInfoService, ILogger<ProjectServiceAuthorizationValidator> logger)
	{
		_appEnvironment = appEnvironment;
		_authorizationInfoService = authorizationInfoService;
		_logger = logger;
	}

	public (bool Pass, string? Message) VerifyService(IServiceProvider serviceProvider, IProjectService service)
	{
		(bool, bool, TimeSpan, string) tuple = IsValidOrTriable(serviceProvider, service);
		if (tuple.Item1)
		{
			return (Pass: true, Message: tuple.Item4);
		}
		if (tuple.Item2)
		{
			_authorizationInfoService.PushToTrialEvent(service.Key, tuple.Item3);
			_logger.LogInformation($"[{service.Description}]未授权，试用{tuple.Item3.TotalHours}小时");
			return (Pass: true, Message: tuple.Item4);
		}
		string text = (string.IsNullOrWhiteSpace(tuple.Item4) ? "" : (":" + tuple.Item4));
		return (Pass: false, Message: "[" + service.Description + "]未授权" + text);
	}

	private (bool, bool, TimeSpan, string?) IsValidOrTriable(IServiceProvider serviceProvider, IProjectService projectService)
	{
		if (_authorizationInfoService.Status == AuthorizationStatus.Active)
		{
			if (!Enumerable.Contains(_authorizationInfoService.Services, projectService.Key))
			{
				if (_appEnvironment.RunMode != AppMode.Editor)
				{
					return (false, false, TimeSpan.Zero, null);
				}
				return (false, true, AuthorizationConsts.TrialPeriodOfEditor, null);
			}
			(bool, string) tuple = IsOverAuth(serviceProvider, projectService);
			if (tuple.Item1)
			{
				if (_appEnvironment.RunMode != AppMode.Editor)
				{
					return (false, false, TimeSpan.Zero, tuple.Item2);
				}
				return (false, true, AuthorizationConsts.TrialPeriodOfEditor, tuple.Item2);
			}
			return (true, false, TimeSpan.Zero, null);
		}
		if (!projectService.AuthRequired)
		{
			return (true, false, TimeSpan.Zero, null);
		}
		if (_appEnvironment.RunMode == AppMode.Editor)
		{
			return (false, true, AuthorizationConsts.TrialPeriodOfEditor, null);
		}
		if (_appEnvironment.RunMode == AppMode.Vision && projectService.AllowTrial)
		{
			return (false, true, AuthorizationConsts.TrialPeriodOfVision, null);
		}
		return (false, false, TimeSpan.Zero, null);
	}

	private (bool, string?) IsOverAuth(IServiceProvider serviceProvider, IProjectService projectService)
	{
		if (projectService.Key == "var")
		{
			IAuthorizationInfoService requiredService = serviceProvider.GetRequiredService<IAuthorizationInfoService>();
			int num = serviceProvider.GetRequiredService<IVarTagRepository>().AsQueryable().Count((VarTag x) => (int)x.Type == 1);
			if (requiredService.TagLimit.HasValue && (ulong?)num > requiredService.TagLimit)
			{
				_logger.LogWarning("外部变量点数已超授权数");
				return (true, "外部变量点数已超授权数");
			}
			IVarTunnelRepository requiredService2 = serviceProvider.GetRequiredService<IVarTunnelRepository>();
			List<VarTunnel> usedTunnels = (from x in requiredService2.AsQueryable()
				where (int)x.Type == 1
				select x).ToList();
			usedTunnels.ToList().ForEach((VarTunnel tunnel) =>
			{
				if (tunnel.ParentId.HasValue && tunnel.ParentId.Value > 0)
				{
					usedTunnels.Remove(tunnel);
				}
			});
			int count = usedTunnels.Count;
			if (requiredService.TunnelLimit.HasValue && (ulong?)count > requiredService.TunnelLimit)
			{
				_logger.LogWarning("通讯设备数已超授权数");
				return (true, "通讯设备数已超授权数");
			}
		}
		return (false, null);
	}
}
