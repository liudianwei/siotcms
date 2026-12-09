using System;
using CMS.Project.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions.Server;

namespace CMS.Units.UserBehaviorAnalysis.StatisticWork;

internal class ProjectSumStatisticWork : UserBehaviorAnalysisStatisticWorkBase
{
	private readonly Lazy<IProjectStorage> _projectStorage;

	public ProjectSumStatisticWork(Lazy<IProjectStorage> projectStorage, IUserBehaviorAnalysisRecorder recorder, IProjectRunner projectRunner)
		: base(recorder, projectRunner)
	{
		_projectStorage = projectStorage ?? throw new ArgumentNullException("projectStorage");
	}

	public override void Run()
	{
		int num = _projectStorage.Value.GetAllProjectAsync().GetAwaiter().GetResult()
			.Length;
		_recorder.WriteLog(new UserBehaviorAnalysisLog
		{
			Statistic = new Statistic
			{
				StatisticType = "ProjectSum",
				StatisticValue = num
			}
		});
	}
}
