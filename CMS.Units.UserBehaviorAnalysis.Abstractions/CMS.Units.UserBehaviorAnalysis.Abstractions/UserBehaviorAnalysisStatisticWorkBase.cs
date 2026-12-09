using System;
using CMS.Project.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions.Server;

namespace CMS.Units.UserBehaviorAnalysis.Abstractions;

public abstract class UserBehaviorAnalysisStatisticWorkBase : IUserBehaviorAnalysisStatisticWork
{
	protected readonly IUserBehaviorAnalysisRecorder _recorder;

	protected readonly IProjectRunner _projectRunner;

	public UserBehaviorAnalysisStatisticWorkBase(IUserBehaviorAnalysisRecorder recorder, IProjectRunner projectRunner)
	{
		_recorder = recorder ?? throw new ArgumentNullException("recorder");
		_projectRunner = projectRunner ?? throw new ArgumentNullException("projectRunner");
	}

	public abstract void Run();
}
