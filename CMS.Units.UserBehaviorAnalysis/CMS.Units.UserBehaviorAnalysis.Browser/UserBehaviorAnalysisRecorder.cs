using System;
using CMS.Environment;
using CMS.Framework.Authorization;
using CMS.Framework.DataPipline;
using CMS.Project.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions.Browser;
using Microsoft.Extensions.Logging;

namespace CMS.Units.UserBehaviorAnalysis.Browser;

public class UserBehaviorAnalysisRecorder : UserBehaviorAnalysisRecorderBase, IUserBehaviorAnalysisRecorder
{
	private readonly ILogger<UserBehaviorAnalysisRecorder> _logger;

	public UserBehaviorAnalysisRecorder(ILogger<UserBehaviorAnalysisRecorder> logger, IProjectRunner projectRunner, AppEnvironment appEnvironment, IAuthorizationInfoService authInfoService)
		: base(projectRunner, appEnvironment, authInfoService)
	{
		_logger = logger ?? throw new ArgumentNullException("logger");
	}

	public void WriteLog(UserBehaviorAnalysisLog line)
	{
		if (CheckAanFill(ref line))
		{
			line.Common.LogType = "Browser";
			_logger.LogWarning(line.ToJsonString());
		}
	}
}
