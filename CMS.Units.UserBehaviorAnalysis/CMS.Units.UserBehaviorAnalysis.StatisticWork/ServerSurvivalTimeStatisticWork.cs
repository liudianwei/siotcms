using System;
using CMS.Project.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions.Server;

namespace CMS.Units.UserBehaviorAnalysis.StatisticWork;

internal sealed class ServerSurvivalTimeStatisticWork : UserBehaviorAnalysisStatisticWorkBase, IDisposable
{
	private DateTime? _lastReportTime;

	public ServerSurvivalTimeStatisticWork(IUserBehaviorAnalysisRecorder recorder, IProjectRunner projectRunner)
		: base(recorder, projectRunner)
	{
	}

	public override void Run()
	{
		if (_lastReportTime.HasValue)
		{
			_recorder.WriteLog(new UserBehaviorAnalysisLog
			{
				Behavior = new Behavior
				{
					ModuleType = "Backend",
					DurationSpan = (DateTime.Now - _lastReportTime.Value).TotalSeconds
				}
			});
		}
		_lastReportTime = DateTime.Now;
	}

	public void Dispose()
	{
		Run();
	}
}
