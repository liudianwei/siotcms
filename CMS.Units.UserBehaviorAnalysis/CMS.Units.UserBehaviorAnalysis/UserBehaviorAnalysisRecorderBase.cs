using System;
using System.Diagnostics;
using CMS.Environment;
using CMS.Framework.Authorization;
using CMS.Framework.Authorization.Enums;
using CMS.Project.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions;

namespace CMS.Units.UserBehaviorAnalysis;

public abstract class UserBehaviorAnalysisRecorderBase
{
	private readonly string? _version;

	private readonly IProjectRunner _projectRunner;

	private readonly AppEnvironment _appEnvironment;

	private readonly IAuthorizationInfoService _authInfoService;

	public UserBehaviorAnalysisRecorderBase(IProjectRunner projectRunner, AppEnvironment appEnvironment, IAuthorizationInfoService authInfoService)
	{
		_version = FileVersionInfo.GetVersionInfo(Process.GetCurrentProcess().MainModule.FileName).FileVersion;
		_projectRunner = projectRunner ?? throw new ArgumentNullException("projectRunner");
		_appEnvironment = appEnvironment ?? throw new ArgumentNullException("appEnvironment");
		_authInfoService = authInfoService ?? throw new ArgumentNullException("authInfoService");
	}

	protected bool CheckAanFill(ref UserBehaviorAnalysisLog line)
	{
		if (line == null)
		{
			return false;
		}
		line.Common.ApplicationCode = _appEnvironment.RunMode.ToString();
		line.Common.ApplicationVersion = _version;
		line.Common.LogTime = DateTime.Now;
		line.Common.OS = System.Environment.OSVersion.VersionString;
		line.Common.SN = _appEnvironment.SN;
		line.Common.AuthState = ((_authInfoService.Status == AuthorizationStatus.Active) ? "已激活" : "未激活");
		line.Common.ProjectID = _projectRunner.Current?.Info.Id;
		return true;
	}
}
